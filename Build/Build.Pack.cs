using Nuke.Common.Tools.DotNet;
using static Nuke.Common.Tools.DotNet.DotNetTasks;

partial class Build
{
    Target Pack => _ => _
        .TriggeredBy(Cleaning)
        .Executes(() =>
        {
            if (!Directory.Exists(ContentDirectory))
                throw new Exception($"No content folder for PackVersion '{PackVersion}'. Expected: {ContentDirectory}");

            if (!ProductFramework.TryGetValue(PackVersion[..4], out var productFramework))
                throw new Exception($"No target framework mapped for AutoCAD version '{PackVersion[..4]}'. Add it to {nameof(ProductFramework)}.");

            var libraries = ContentDirectory.GlobFiles("*.dll");
            if (libraries.Count == 0)
                throw new Exception($"No assemblies found in {ContentDirectory}.");

            var configurations = GetConfigurations(BuildConfiguration);
            configurations.ForEach(configuration =>
            {
                foreach (var library in libraries)
                    DotNetPack(settings => settings
                        .SetConfiguration(configuration)
                        .SetVersion(PackVersion)
                        .SetPackageId($"Chuongmep.{Product}.Api.{library.NameWithoutExtension}")
                        .SetProperty(nameof(PackVersion), PackVersion)
                        .SetProperty("LibraryName", library.NameWithoutExtension)
                        .SetProperty(nameof(ProductFramework), productFramework)
                        .SetOutputDirectory(ArtifactsDirectory));
            });
        });
}
