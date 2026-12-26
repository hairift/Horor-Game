# Pengembangan

Gunakan Unity Editor 6000.7.1f1 dengan dukungan Windows x64 Mono. Buka direktori proyek melalui Unity Hub. Biarkan impor selesai, buka Assets/Rumah.unity lalu tekan Play. Ruang dan antarmuka dibentuk saat dijalankan sehingga adegan di editor hanya berisi pengendali utama.

## Struktur

| Berkas | Tanggung jawab |
| --- | --- |
| Assets/Permainan.cs | Masukan, posisi kamera, suara, pergantian tahap, kemajuan dan pengejaran |
| Assets/Denah.cs | Peta berbasis sel 3,8 meter, pemeriksaan keterhubungan dan pencarian jalur melebar |
| Assets/Rumah.cs | Pemasangan dinding, dekorasi FBX, bahan, lampu, pemicu dan batas tabrakan |
| Assets/Tampilan.cs | Menu, pengaturan, informasi selama bermain dan akhir |
| Assets/Pemeriksaan.cs | Pemeriksaan aplikasi dan pengambilan gambar |
| Assets/Resources | Aset, huruf, audio dan shader |
| Assets/Editor/Terbit.cs | Pembuatan ulang adegan, ikon dan aplikasi Windows |

Gunakan Built-in Render Pipeline dan Input Manager bawaan. Proyek memakai shader permukaan yang ditandai usang oleh Unity 6.7. Periksa dukungannya sebelum berpindah versi. Nama metode bawaan Unity, properti API dan nama asli berkas aset dipertahankan agar rujukan tetap berfungsi.

## Membangun versi lokal

Simpan perubahan dan tutup editor. Di PowerShell dari akar proyek jalankan perintah ini.

```powershell
$editor = 'C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Unity.exe'
& $editor -batchmode -nographics -quit -projectPath . -buildTarget Win64 -executeMethod Terbit.Bangun -logFile bangun.log | Out-Null
Select-String -Path bangun.log -Pattern 'RILIS BERHASIL','error CS','BuildFailedException'
```

Perintah **Rumah → Bangun Windows** juga tersedia di editor. Proses membentuk ulang Assets/Rumah.unity, jadi simpan eksperimen manual di adegan lain. Hasil berada di Hasil/Pulang. Saat mengemas, sertakan folder data, pustaka pendamping, kredit, lisensi dan petunjuk. Pisahkan gambar uji dari aplikasi.

## Pemeriksaan

Dari akar proyek, gunakan perintah berikut pada salinan lokal yang bisa ditulisi. Gambar PNG akan disimpan di sebelah aplikasi.

```powershell
& .\Hasil\Pulang\Pulang.exe -ujiRumah -force-d3d11 -screen-fullscreen 0 -screen-width 1280 -screen-height 720 -logFile "$pwd\uji.log" | Out-Null
Select-String -Path uji.log -Pattern 'UJI SELESAI','Exception','Error'
```

Mode uji melewati masukan fisik dan tidak menyimpan kemajuan. Biarkan jendela tampil agar Direct3D menggambar layar. Skrip menggerakkan CharacterController melalui belokan dan mendekati setiap jam sambil menjalankan pengejaran. Ia memeriksa tangkapan, pengaruh sorot senter dan keberhasilan keluar dari tiap bab. Setelah memeriksa gambar dan log, jalankan `.\Bungkus.ps1` untuk menyiapkan ZIP di Hasil.

Periksa pula secara manual respons tetikus, suara spasial, penyimpanan setelah keluar, pergantian layar penuh, gerak di setiap sudut dan keterbacaan di perangkat sasaran. Saat menambah bab, sesuaikan tabel nama dan cerita, jumlah jam, rute pengujian serta batas nomor bab. Pastikan titik awal selalu terhubung ke semua jam.
