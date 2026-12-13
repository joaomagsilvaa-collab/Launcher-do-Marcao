$ErrorActionPreference='Stop'
$root=$PSScriptRoot
$d=Join-Path $root dist
$src=$root
$csc=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$app=Join-Path $d 'Launcher do Marcão.exe'
$setup=Join-Path $d 'Instalar-Launcher-do-Marcao-2.1.0.exe'
New-Item -Force -ItemType Directory $d,"$d\test" | Out-Null
$flags=@('/nologo','/target:winexe','/platform:x64','/optimize+','/codepage:65001',"/win32icon:$src\Marcão.ico",'/r:System.Drawing.dll','/r:System.Windows.Forms.dll','/r:System.Core.dll')
$zip="$d\sdl.zip"
if(!(Test-Path $zip)){Invoke-WebRequest 'https://github.com/libsdl-org/SDL/releases/download/release-3.4.22/SDL3-3.4.22-win32-x64.zip' -OutFile $zip -UseBasicParsing}
if((Get-FileHash $zip).Hash -ne '274A51D063F1E66DC4A529AF80E52E5F9DE382BE3F045B84F0560D76B277F417'){throw 'Pacote SDL incorreto'}
Expand-Archive -LiteralPath $zip -DestinationPath "$d\sdl" -Force
if((Get-FileHash "$d\sdl\SDL3.dll").Hash -ne '6CFFCF8ABEA2D0368AC7685E1E9BDF02A4F8D02BC33F623801F5898DE70C9AA1'){throw 'SDL3.dll incorreta'}
& $csc @flags "/resource:$d\sdl\SDL3.dll,SDL" "/resource:$d\sdl\LICENSE.txt,SDL_LICENSE" /r:System.Web.Extensions.dll "/out:$app" "$src\Marcão.cs" "$src\Menu.cs" "$src\Atualizacao.cs"
if($LASTEXITCODE -ne 0){throw 'Falha ao compilar o launcher.'}
& $csc @flags /r:Microsoft.CSharp.dll /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll "/resource:$app,App" "/resource:$src\Creditos.txt,Credits" "/resource:$root\README.md,Readme" "/out:$setup" "$src\Instalar.cs"
if($LASTEXITCODE -ne 0){throw 'Falha ao compilar o instalador.'}
$test=Start-Process -FilePath $app -ArgumentList ('--validar "'+"$d\test"+'"') -WindowStyle Hidden -PassThru -Wait
Get-Content "$d\test\teste.txt"
if($test.ExitCode -ne 0){throw 'Falha nos testes.'}
"$((Get-FileHash -LiteralPath $setup).Hash.ToLowerInvariant())  $(Split-Path -Leaf $setup)" | Set-Content "$d\SHA256SUMS.txt" -Encoding ascii


Copy-Item $app "$d\Launcher-Marcao.exe" -Force
"$((Get-FileHash -LiteralPath $app).Hash.ToLowerInvariant())  Launcher-Marcao.exe" | Add-Content "$d\SHA256SUMS.txt" -Encoding ascii