using Nuke.Common.Git;
using Nuke.Common.ProjectModel;

partial class Build : NukeBuild
{
    readonly AbsolutePath ContentDirectory = RootDirectory / "NugetPack" / "Content" / PackVersion;
    readonly AbsolutePath ArtifactsDirectory = RootDirectory / ArtifactsFolder;
    [Solution] readonly Solution Solution;
    [GitRepository] readonly GitRepository GitRepository;

    public static int Main() => Execute<Build>(x => x.Cleaning);

    List<string> GetConfigurations(params string[] startPatterns)
    {
        // Read configurations from solution file
        var solutionContent = File.ReadAllText(Solution.Path);
        var configPattern = @"GlobalSection\(SolutionConfigurationPlatforms\) = preSolution\s+(.*?)\s+EndGlobalSection";
        var match = System.Text.RegularExpressions.Regex.Match(solutionContent, configPattern, System.Text.RegularExpressions.RegexOptions.Singleline);
        
        if (!match.Success)
            throw new Exception("Could not find solution configurations in .sln file");

        var configurations = match.Groups[1].Value
            .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(line => line.Trim().Split('=')[0].Trim())
            .Where(s => startPatterns.Any(s.StartsWith))
            .Select(s =>
            {
                var platformIndex = s.LastIndexOf('|');
                return platformIndex > 0 ? s.Remove(platformIndex) : s;
            })
            .Distinct()
            .ToList();
            
        if (configurations.Count == 0) 
            throw new Exception($"Can't find configurations in the solution by patterns: {string.Join(" | ", startPatterns)}.");
        
        return configurations;
    }
}