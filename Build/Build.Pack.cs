using Nuke.Common.Tools.DotNet;
using static Nuke.Common.Tools.DotNet.DotNetTasks;

partial class Build
{
    Target Pack => _ => _
        .TriggeredBy(Cleaning)
        .Executes(() =>
        {
            var configurations = GetConfigurations(BuildConfiguration);
            configurations.ForEach(configuration =>
            {
                foreach (var library in ContentDirectory.GlobFiles("*.dll"))
                    DotNetPack(settings => settings
                        .SetConfiguration(configuration)
                        .SetVersion(PackVersion)
                        .SetPackageId($"Chuongmep.{Product}.Api.{library.NameWithoutExtension}")
                        .SetProperty(nameof(PackVersion), PackVersion)
                        .SetProperty("LibraryName", library.NameWithoutExtension)
                        .SetProperty(nameof(ProductFramework), ProductFramework[PackVersion[..4]])
                        .SetOutputDirectory(ArtifactsDirectory)
                        .SetVerbosity(DotNetVerbosity.Minimal));
            });
        });
}