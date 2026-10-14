# Compiles every .fx in Shaders/ into Assets/Effects/ as .fxc, using the ShaderCompiler
# from LunaticMovset-tools (d3dcompiler_47.dll ships with Windows, no DirectX SDK needed).
$root = $PSScriptRoot
$compiler = Join-Path $root "..\LunaticMovset-tools\ShaderCompiler"
$effects = Join-Path $root "Assets\Effects"
New-Item -ItemType Directory -Force -Path $effects | Out-Null

Get-ChildItem (Join-Path $root "Shaders") -Filter *.fx | ForEach-Object {
    $out = Join-Path $effects ($_.BaseName + ".fxc")
    dotnet run --project $compiler -- $_.FullName $out
    if ($LASTEXITCODE -ne 0) { throw "Falha ao compilar $($_.Name)" }
}
