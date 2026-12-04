# .NET 8 offline build

This folder builds and tests Pdfwright on the .NET 8 SDK with no network access.
The main build at the repo root still pins the .NET 11 SDK; this path only exists
for machines that have .NET 8 alone.

- `global.json` pins SDK 8.
- `Directory.Build.rsp` builds net8.0 only with C# 12, and turns the render tests
  (PDFtoImage/PDFium) off.
- `NuGet.config` restores only from `feed/`, a local feed with the packages the
  solution needs, trimmed to net8.0 and linux-x64.
- `Pdfwright.sln` holds the library, tests, tools and the sample. Benchmarks are left out.

Run from this folder:

    cd eng/net8
    dotnet restore Pdfwright.sln
    dotnet build Pdfwright.sln -c Release --no-restore
    dotnet ../../tests/Pdfwright.Tests/bin/Release/net8.0/Pdfwright.Tests.dll

The tests use xunit v3 on Microsoft.Testing.Platform v2, so run the test dll
directly rather than through `dotnet test`. Tests that need qpdf or veraPDF are
skipped when the tool isn't on the PATH.
