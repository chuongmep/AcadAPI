# AutoCAD API NuGet packages

Reference assemblies for AutoCAD .NET plugin development, AutoCAD 2019 to 2027, with one NuGet package per assembly.
You can build a plugin without installing AutoCAD or ObjectARX.

> Unofficial project, not affiliated with Autodesk. The assemblies belong to Autodesk and are not covered by the MIT
> license. See [THIRD-PARTY-NOTICES.md](https://github.com/chuongmep/AcadAPI/blob/master/THIRD-PARTY-NOTICES.md).

## Packages

| Package | Contents | Latest |
|---|---|---|
| [Chuongmep.Acad.Api.accoremgd](https://www.nuget.org/packages/Chuongmep.Acad.Api.accoremgd) | Application, documents, editor and command runtime | [![NuGet](https://img.shields.io/nuget/v/Chuongmep.Acad.Api.accoremgd)](https://www.nuget.org/packages/Chuongmep.Acad.Api.accoremgd) |
| [Chuongmep.Acad.Api.acdbmgd](https://www.nuget.org/packages/Chuongmep.Acad.Api.acdbmgd) | Drawing database, entities and geometry | [![NuGet](https://img.shields.io/nuget/v/Chuongmep.Acad.Api.acdbmgd)](https://www.nuget.org/packages/Chuongmep.Acad.Api.acdbmgd) |
| [Chuongmep.Acad.Api.acmgd](https://www.nuget.org/packages/Chuongmep.Acad.Api.acmgd) | AutoCAD desktop application and UI services | [![NuGet](https://img.shields.io/nuget/v/Chuongmep.Acad.Api.acmgd)](https://www.nuget.org/packages/Chuongmep.Acad.Api.acmgd) |
| [Chuongmep.Acad.Api.AcCui](https://www.nuget.org/packages/Chuongmep.Acad.Api.AcCui) | Customization (CUI/CUIx) API | [![NuGet](https://img.shields.io/nuget/v/Chuongmep.Acad.Api.AcCui)](https://www.nuget.org/packages/Chuongmep.Acad.Api.AcCui) |
| [Chuongmep.Acad.Api.AcWindows](https://www.nuget.org/packages/Chuongmep.Acad.Api.AcWindows) | AutoCAD windows, palettes and ribbon services (`RibbonServices`) | [![NuGet](https://img.shields.io/nuget/v/Chuongmep.Acad.Api.AcWindows)](https://www.nuget.org/packages/Chuongmep.Acad.Api.AcWindows) |
| [Chuongmep.Acad.Api.AdWindows](https://www.nuget.org/packages/Chuongmep.Acad.Api.AdWindows) | Autodesk ribbon UI components | [![NuGet](https://img.shields.io/nuget/v/Chuongmep.Acad.Api.AdWindows)](https://www.nuget.org/packages/Chuongmep.Acad.Api.AdWindows) |
| [Chuongmep.Acad.Api.Autodesk.AutoCAD.Interop](https://www.nuget.org/packages/Chuongmep.Acad.Api.Autodesk.AutoCAD.Interop) | COM interop, application | [![NuGet](https://img.shields.io/nuget/v/Chuongmep.Acad.Api.Autodesk.AutoCAD.Interop)](https://www.nuget.org/packages/Chuongmep.Acad.Api.Autodesk.AutoCAD.Interop) |
| [Chuongmep.Acad.Api.Autodesk.AutoCAD.Interop.Common](https://www.nuget.org/packages/Chuongmep.Acad.Api.Autodesk.AutoCAD.Interop.Common) | COM interop, database objects | [![NuGet](https://img.shields.io/nuget/v/Chuongmep.Acad.Api.Autodesk.AutoCAD.Interop.Common)](https://www.nuget.org/packages/Chuongmep.Acad.Api.Autodesk.AutoCAD.Interop.Common) |

## Usage

The major version of a package is the AutoCAD version:

```xml
<PropertyGroup>
  <AutoCADVersion>2026</AutoCADVersion>
</PropertyGroup>

<ItemGroup>
  <PackageReference Include="Chuongmep.Acad.Api.accoremgd" Version="$(AutoCADVersion).*" />
  <PackageReference Include="Chuongmep.Acad.Api.acdbmgd" Version="$(AutoCADVersion).*" />
  <PackageReference Include="Chuongmep.Acad.Api.acmgd" Version="$(AutoCADVersion).*" />
</ItemGroup>
```

The current packages contain compile-time references only, so the Autodesk assemblies are not copied to your output
folder. AutoCAD provides them at run time.

| AutoCAD | Package target framework |
|---|---|
| 2019, 2020 | `net47` |
| 2021 to 2024 | `net48` |
| 2025, 2026 | `net8.0` |
| 2027 | `net10.0` |

A minimal plugin is in [Sample](https://github.com/chuongmep/AcadAPI/tree/master/Sample).

## Build the packages

Requires the .NET 10 SDK. `PackVersion` is the name of a folder under `NugetPack/Content`. The packages are written to
`output`.

```shell
dotnet run --project Build/Build.csproj -- --PackVersion 2027.0.0
```

### Add or update a version

1. Create `NugetPack/Content/<version>` with the assemblies and the matching `LICENSE-Autodesk.txt`.
2. For a new AutoCAD release, map its target framework in `Build/Build.Properties.cs`.
3. Open a pull request. CI packs every version.

### Publish (maintainer)

Run the [Publish](https://github.com/chuongmep/AcadAPI/actions/workflows/publish.yml) workflow from `master` with a
folder name such as `2027.0.0`, or `all`. It uses
[Trusted Publishing](https://learn.microsoft.com/nuget/nuget-org/trusted-publishing), so no API key is needed. Versions
that are already on nuget.org are skipped.

## License

[MIT](https://github.com/chuongmep/AcadAPI/blob/master/License.md) for the code in this repository. The Autodesk
assemblies are under the
[Autodesk ObjectARX license](https://github.com/chuongmep/AcadAPI/blob/master/THIRD-PARTY-NOTICES.md).
