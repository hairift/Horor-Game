# Pengujian The Last Knock 0.3.0

Lingkungan acuan memakai Windows 11 x64, Unity 6000.7.1f1, AMD Radeon Vega 8 dan Direct3D 11 pada 1280 × 720. Mode uji berjalan dalam aplikasi Windows dengan argumen `-ujiRumah`. Pemeriksaan struktur proyek mencakup 244 berkas dan tidak menemukan kesalahan referensi.

## Pemeriksaan otomatis

| Skenario | Syarat lulus |
| --- | --- |
| Serambi dan lemari | Arif mencapai telepon, dapat mengalihkan musuh dengan botol dan masuk lemari. Gerbang gudang tetap terkunci tanpa anak kunci. |
| Jalur benda | CharacterController mencapai setiap belokan, tetap di lantai dan dapat memicu interaksi. |
| Gembok | Kombinasi salah ditolak. Kombinasi benar memberi kunci kuningan. |
| Pistol | Lemari memberi pistol. Dinding menghalangi tembakan. Empat tembakan mengosongkan pistol. Isi ulang memindahkan empat peluru dari cadangan. |
| Penyahut | Penyahut menangkap pemain dalam jarak dekat. Pada pengujian terpisah, satu tembakan menghentikannya dan waktu pingsan habis setelah tujuh detik. |
| Gema dan Pendobrak | Masing-masing tumbang setelah satu tembakan, berhenti bergerak, lalu bangun dan kembali menyerang. Dua serangan yang melukai Arif harus menghasilkan tahap kalah. |
| Radio | Temukan sekring dan kaset, nyalakan arus, balas radio dan periksa peluru tambahan di sayap timur. |
| Akhir | Ulangi jalur dengan dan tanpa rekaman, lalu dengan dua jawaban radio. Pastikan status akhir yang dihasilkan sesuai pilihan. |
| Pelarian | Jalankan rute dari serambi ke kamar, gudang dan kembali ke pintu depan dengan musuh aktif, tanpa mengambil pistol. |
| Arsip | Uji integritas ZIP dan bandingkan setiap berkas aplikasi dengan hasil build. |

Untuk mengisolasi kesalahan interaksi, empat rute cerita mempercepat perpindahan melalui pengendali pemain dan memperbarui musuh saat berinteraksi. Uji pelarian terpisah menjalankan semua pengejar yang sudah terbangun dengan interval simulasi 0,04 detik. Uji pertempuran menempatkan musuh pada jarak terkendali. Masukan dipanggil melalui kode, bukan klik fisik.

## Batas pengujian

Gambar di [galeri](Galeri.md) berasal dari aplikasi Windows. Keberhasilan satu rute tidak mengukur tingkat kesulitan untuk pemain baru. Kompatibilitas lintas perangkat, kenyamanan membidik dan keseimbangan jumlah peluru masih perlu diuji oleh pemain. Lihat [pekerjaan berikutnya](../PEKERJAAN.md).

## Hasil pada Windows

Build melaporkan RILIS BERHASIL. Seluruh pemeriksaan permainan di atas mencapai UJI SELESAI, termasuk dua serangan yang menyebabkan kekalahan untuk masing-masing musuh baru. Ada 26 tangkapan layar unik. Dalam simulasi pelarian tanpa pistol, tiga percobaan pertama dengan jeda 0, 4 dan 8 detik gagal. Percobaan keempat dengan jeda 13 detik berhasil. Jeda dihitung sejak pengambilan kunci gudang. Angka ini hanya berlaku untuk rute simulasi.

Dua model tambahan memakai animasi tulang yang dihitung saat permainan berjalan. Posisi tubuh yang terjatuh masih bisa beririsan dengan furnitur di lorong sempit.
