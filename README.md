# Pulang Sebelum Fajar

![Menu utama](Dokumentasi/Menu.png)

Ibu meninggalkan jam di rumah lama. Begitu kamu mengambilnya, terdengar langkah berat di belakangmu. Sorot patung itu dengan senter. Kalau langkahnya berhenti, mundurlah menuju pintu merah.

Horor orang pertama untuk satu pemain di Windows 64-bit. Versi 0.1.0 merupakan permainan pendek dengan tiga bab dan satu akhir. Permainan memakai bahasa Indonesia dan bisa dijalankan tanpa koneksi internet.

**[Unduh ZIP Windows](https://github.com/hairift/Horor-Game/releases/download/v0.1.0/Pulang-Sebelum-Fajar-Windows-x64.zip)** · [Galeri](Dokumentasi/Galeri.md) · [Panduan pengembangan](Dokumentasi/Pengembangan.md) · [Kredit](KREDIT.md)

## Cara bermain

1. Ekstrak seluruh isi ZIP. Jalankan **Pulang.exe** di sebelah folder Pulang_Data. Unity Editor tidak diperlukan.
2. Pilih **Mulai permainan**. Cari meja di bawah cahaya kuning. Dekati jam yang melayang lalu tekan **E**.
3. Penunggu mulai bergerak setelah kamu mengambil jam pertama di tiap bab. Dengarkan arah langkahnya. Sorot tubuhnya dari jarak dekat sampai ia diam. Dinding menghalangi sorot senter.
4. Setelah semua jam terkumpul, kembali ke pintu berlampu merah di tempat kamu mulai. Dekati pintu dan tekan **E**. Jika tertangkap, pilih **Coba lagi** untuk mengulang bab itu.

| Kendali | Fungsi |
| --- | --- |
| W A S D atau tombol panah | Bergerak |
| Tetikus | Melihat dan membidik senter |
| Shift kiri | Berlari. Lepaskan agar tenaga pulih |
| F | Menyalakan atau mematikan senter |
| E | Mengambil jam atau membuka pintu |
| Esc | Menjeda, melanjutkan atau kembali |
| Klik kiri | Memilih menu dan menggeser pengaturan |

Pengaturan mencakup volume, kecerahan, kepekaan tetikus dan layar penuh. Kemajuan tersimpan ketika memasuki bab baru. **Lanjutkan** memulai bab tertinggi yang pernah dibuka. **Dari awal** mempertahankan akses ke bab tersebut. Posisi dan jam yang sudah diambil dalam satu bab tidak disimpan.

## Tiga malam

| Bab | Misi | Petunjuk |
| --- | --- | --- |
| Ruang tunggu | Bawa pulang satu jam | Ambil salah satu lorong di samping dinding tengah. |
| Sayap biru | Temukan dua jam | Periksa kedua ujung rumah. Simpan tenaga untuk perjalanan pulang. |
| Kamar terakhir | Kumpulkan tiga jam | Ada jalur tengah yang menghubungkan dua sisi rumah. |

![Suasana rumah](Dokumentasi/Bab1.png)

**Peringatan konten** — Ruangan gelap, pengejaran, suara pecahan kaca mendadak dan cahaya berdenyut. Sesuaikan volume sebelum memakai penyuara telinga.

## Pengujian

Versi Windows diuji dengan rute otomatis dari awal sampai akhir setiap bab. Lihat [catatan pengujian](Dokumentasi/Pengujian.md) untuk cakupan dan batasnya.

## Jika ada masalah

- Bila program gagal menemukan UnityPlayer.dll, ekstrak ulang semua berkas ke satu folder. Hindari menjalankan aplikasi langsung dari ZIP.
- Bila gambar bermasalah, coba jalankan `Pulang.exe -force-d3d11 -screen-fullscreen 0 -screen-width 1280 -screen-height 720` melalui terminal di folder permainan.
- Untuk [melaporkan masalah](https://github.com/hairift/Horor-Game/issues), sertakan bab, langkah untuk mengulang masalah dan spesifikasi komputer. Periksa log di `%USERPROFILE%\AppData\LocalLow\Hairift\Pulang Sebelum Fajar\Player.log` sebelum membagikannya agar informasi pribadi tetap aman.

[Logo terang](Logo.png) · [Logo gelap](Dokumentasi/LogoGelap.png) · [Ikon PNG](Assets/Resources/Ikon.png) · [Ikon Windows](Dokumentasi/Pulang.ico) · [Rencana produksi](RENCANA.md)
