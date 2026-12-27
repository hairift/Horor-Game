# Pengembangan The Last Knock

Gunakan Unity Editor 6000.7.1f1 dengan dukungan Windows x64 Mono. Buka direktori proyek melalui Unity Hub. Tunggu sampai impor selesai, buka Assets/Rumah.unity lalu tekan Play. Bangunan dibuat saat permainan berjalan. Adegan tersimpan hanya memuat pengendali utama.

## Struktur

| Berkas | Tanggung jawab |
| --- | --- |
| Assets/Permainan.cs | Kendali Arif, aturan interaksi, inventaris, pemburu dan suara |
| Assets/Arwah.cs | Pemuatan model, gerak, suara dan pingsan |
| Assets/Perlawanan.cs | Tas, senjata, garis tembak, obat dan dialog |
| Assets/Penyelamatan.cs | Sasaran musuh, pengawalan, serangan dan keberangkatan |
| Assets/Pemandu.cs | Tingkat kesulitan, rute, peta kecil dan arah belokan |
| Assets/Antarmuka.cs | Peta, tas, komik, pilihan kendaraan dan indikator |
| Assets/Denah.cs | Sel, koneksi dan pencarian jalur melebar |
| Assets/Rumah.cs | Dinding, furnitur, benda, animasi dan cahaya |
| Assets/Tampilan.cs | Menu, catatan, interaksi dan gembok |
| Assets/Pemeriksaan.cs | Pemeriksaan aplikasi dan pengambilan gambar |
| Assets/Editor/ImporPemburu.cs | Konfigurasi impor animasi FBX |
| Assets/Editor/Terbit.cs | Adegan, ikon dan aplikasi Windows |

Gunakan Built-in Render Pipeline dan Input Manager bawaan. Shader permukaan ditandai usang oleh Unity 6.7. Periksa dukungannya sebelum berpindah versi. Nama API Unity dan aset asli dipertahankan. Simpan percobaan manual pada adegan lain karena proses pembuatan aplikasi memperbarui Rumah.unity.

## Perintah PowerShell

Tutup editor lalu jalankan dari akar proyek.

```powershell
$editor = 'C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Unity.exe'
& $editor -batchmode -nographics -quit -projectPath . -buildTarget Win64 -executeMethod Terbit.Bangun -logFile bangun.log | Out-Null
Select-String bangun.log -Pattern 'RILIS BERHASIL','error CS','BuildFailedException'
& .\Hasil\Knock\TheLastKnock.exe -ujiRumah -force-d3d11 -screen-fullscreen 0 -screen-width 1280 -screen-height 720 -logFile "$pwd\uji.log" | Out-Null
Select-String uji.log -Pattern 'UJI SELESAI','Exception','Error'
```

Biarkan jendela tampil agar Direct3D menggambar layar. Periksa hasil PNG di sebelah aplikasi, salin gambar terpilih ke Dokumentasi, lalu jalankan `.\Bungkus.ps1`. Versi yang siap diunggah berada di Hasil.
