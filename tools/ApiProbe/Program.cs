using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Text.Json;

try
{
    if (args.Length != 4 || args[0] != "--game-directory" || args[2] != "--output")
        throw new ArgumentException("Usage: ApiProbe --game-directory <Game2 folder> --output <report.json>");

    var directory = Path.GetFullPath(args[1]);
    var candidates = new List<Candidate>();
    string[] names =
    [
        "InventoryComponent", "InventorySystemComponent", "ConveyorSystemComponent",
        "ResourceDistributorComponent", "ResourceContainerComponent",
        "ItemConverterComponent", "LcdPanelSurfaceState", "InventoryOccupancyLcdComponent",
        "ModWhitelistProvider", "ModCompilationDescriptor"
    ];

    foreach (var assembly in new[] { "Game2.Simulation.dll", "Game2.Client.dll" })
    {
        using var stream = File.OpenRead(Path.Combine(directory, assembly));
        using var pe = new PEReader(stream);
        var reader = pe.GetMetadataReader();
        foreach (var handle in reader.TypeDefinitions)
        {
            var type = reader.GetTypeDefinition(handle);
            var name = reader.GetString(type.Name);
            if (!names.Contains(name, StringComparer.Ordinal))
                continue;

            var visibility = type.Attributes & TypeAttributes.VisibilityMask;
            var methods = type.GetMethods()
                .Select(reader.GetMethodDefinition)
                .Where(method => (method.Attributes & MethodAttributes.MemberAccessMask) == MethodAttributes.Public)
                .Select(method => reader.GetString(method.Name))
                .Distinct(StringComparer.Ordinal)
                .Order(StringComparer.Ordinal)
                .ToArray();
            candidates.Add(new Candidate(assembly, reader.GetString(type.Namespace), name,
                visibility.ToString(), methods));
        }
    }

    if (candidates.Count == 0)
        throw new InvalidOperationException("No candidate components found. Check game version and directory.");

    var output = Path.GetFullPath(args[3]);
    Directory.CreateDirectory(Path.GetDirectoryName(output)!);
    var report = new
    {
        CapturedUtc = DateTimeOffset.UtcNow,
        Scope = "Metadata only; no game code executed. Public members do not prove mod whitelist access.",
        Candidates = candidates
    };
    File.WriteAllText(output, JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }));
    foreach (var candidate in candidates)
        Console.WriteLine($"{candidate.Name}: {candidate.Visibility}, {candidate.PublicMethods.Length} public method names");
    Console.WriteLine($"Report: {output}");
}
catch (Exception error) when (error is ArgumentException or IOException or UnauthorizedAccessException
    or BadImageFormatException or InvalidOperationException)
{
    Console.Error.WriteLine($"API probe failed: {error.Message}");
    Environment.ExitCode = 1;
}

internal sealed record Candidate(
    string Assembly, string Namespace, string Name, string Visibility, string[] PublicMethods);
