$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
if (!(Select-String -Path bangun.log -Pattern 'RILIS BERHASIL' -Quiet)) { throw 'Build belum berhasil' }
if (!(Select-String -Path uji.log -Pattern 'UJI SELESAI' -Quiet) -or (Select-String -Path uji.log -Pattern 'Exception:' -Quiet)) { throw 'Pengujian belum selesai' }
$asal = Join-Path $PSScriptRoot 'Hasil/Knock'
$tujuan = Join-Path $PSScriptRoot ('Hasil/Paket-' + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $tujuan | Out-Null
foreach ($nama in 'TheLastKnock.exe','TheLastKnock_Data','MonoBleedingEdge','UnityCrashHandler64.exe','D3D12') {
    Copy-Item -LiteralPath (Join-Path $asal $nama) -Destination $tujuan -Recurse
}
Copy-Item "$asal/*.dll" -Destination $tujuan
Copy-Item LICENSE,KREDIT.md,Efek.txt,Judul.txt,Teks.txt,Logo.png -Destination $tujuan
Copy-Item Dokumentasi/TheLastKnock.ico,Dokumentasi/LogoGelap.png -Destination $tujuan
$panduan = (Get-Content README.md -Raw) -split '## Galeri lengkap'
$petunjuk = ($panduan[0] -split "\r?\n") | Where-Object { $_ -notmatch '^!|^\*\*\[|^\[Logo' }
$petunjuk | Set-Content (Join-Path $tujuan 'Mulai di sini.txt') -Encoding utf8
$arsip = Join-Path $PSScriptRoot 'Hasil/The-Last-Knock-Windows-x64.zip'
Compress-Archive -Path "$tujuan/*" -DestinationPath $arsip -Force
Get-FileHash -Algorithm SHA256 -Path $arsip | Format-List
