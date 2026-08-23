partial class Build
{
    readonly Dictionary<string, string> ProductFramework = new()
    {
        {"2019", "net47"},
        {"2020", "net47"},
        {"2021", "net48"},
        {"2022", "net48"},
        {"2023", "net48"},
        {"2024", "net48"},
        {"2025", "net8.0"},
        {"2026", "net8.0"},
        {"2027", "net10.0"},
    };

    const string Product = "Acad";
    [Parameter("AutoCAD content version to pack, matching a folder under NugetPack/Content (e.g. 2020.0.0)")]
    readonly string PackVersion = "2027.0.0";
    const string BuildConfiguration = "Release";
    const string ArtifactsFolder = "output";

    //Specify the path to the MSBuild.exe file here if you are not using VisualStudio
    const string CustomMsBuildPath = @"C:\Program Files\JetBrains\JetBrains Rider\tools\MSBuild\Current\Bin\MSBuild.exe";
}