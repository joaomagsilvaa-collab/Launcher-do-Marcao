$ErrorActionPreference='Stop'
$root=$PSScriptRoot
$d=Join-Path $root dist
$src=$root
$csc=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$app=Join-Path $d 'Launcher do Marcão.exe'
$setup=Join-Path $d 'Instalar-Launcher-do-Marcao-2.0.0.exe'
New-Item -Force -ItemType Directory $d,"$d\test" | Out-Null
$flags=@('/nologo','/target:winexe','/platform:x64','/optimize+','/codepage:65001',"/win32icon:$src\Marcão.ico",'/r:System.Drawing.dll','/r:System.Windows.Forms.dll','/r:System.Core.dll')
& $csc @flags "/out:$app" "$src\Marcão.cs"
if($LASTEXITCODE -ne 0){throw 'Falha ao compilar o launcher.'}
& $csc @flags /r:Microsoft.CSharp.dll /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll "/resource:$app,App" "/resource:$src\Creditos.txt,Credits" "/resource:$root\README.md,Readme" "/out:$setup" "$src\Instalar.cs"
if($LASTEXITCODE -ne 0){throw 'Falha ao compilar o instalador.'}
$test=Start-Process -FilePath $app -ArgumentList ('--validar "'+"$d\test"+'"') -WindowStyle Hidden -PassThru -Wait
Get-Content "$d\test\teste.txt"
if($test.ExitCode -ne 0){throw 'Falha nos testes.'}
"$((Get-FileHash -LiteralPath $setup).Hash.ToLowerInvariant())  $(Split-Path -Leaf $setup)" | Set-Content "$d\SHA256SUMS.txt" -Encoding ascii

