# Pemeriksaan versi 0.2.0

Lingkungan acuan menggunakan Windows 11 x64, Unity 6000.7.1f1, AMD Radeon Vega 8 dan Direct3D 11 pada 1280 × 720. Mode uji berjalan di aplikasi Windows dengan argumen `-ujiRumah`.

## Cakupan

| Pemeriksaan | Syarat lulus |
| --- | --- |
| Impor proyek | Semua rujukan skrip dan GUID lolos pemeriksaan. Unity melaporkan RILIS BERHASIL. |
| Serambi | Arif mencapai telepon dan bisa masuk ke lemari. Interaksi di gerbang tanpa anak kunci ditolak. |
| Serangan | Penyahut ditempatkan di lorong terbuka dan harus mengejar sampai tahap serangan aktif. |
| Jalur benda | CharacterController menempuh jalur di rumah. Uji gagal jika posisi vertikal keluar dari lantai, rute terhalang atau salah satu interaksi tidak tersedia. |
| Peti | Kombinasi salah ditolak dan kombinasi benar menghasilkan kunci kuningan. |
| Akhir | Buka pintu setelah memotong kawat. Ulangi dengan membawa rekaman dan periksa status akhir yang berbeda. |
| Pengejaran | Jalankan rute dari serambi ke kamar, gudang dan kembali ke pintu sambil memperbarui gerak pemburu di setiap langkah. |
| Distribusi | Periksa integritas arsip dan bandingkan berkas aplikasi dengan keluaran Unity. |

Dua uji alur benda memisahkan perpindahan pemain dari pergerakan pemburu agar kesalahan tabrakan dan interaksi mudah ditemukan. Uji pelarian tambahan menjalankan keduanya bersamaan dengan interval simulasi 0,04 detik. Uji ini mencoba beberapa waktu keberangkatan bila diperlukan. Pemilihan angka dilakukan oleh skrip, bukan melalui klik fisik.

Pengujian ini tidak mengukur keseimbangan untuk pemain baru, performa minimum, kompatibilitas semua perangkat atau kenyamanan memakai tetikus. Lihat [daftar pekerjaan](../PEKERJAAN.md).

## Hasil pengujian Windows

Build selesai dan pemeriksaan struktur proyek melaporkan 200 berkas tanpa kesalahan referensi. Kedua akhir, pengalihan dengan botol, lemari, gudang terkunci, serangan, teka-teki dan interaksi pintu lulus. Pengujian menghasilkan 17 tangkapan layar.

| Jeda setelah mengambil kunci gudang | Hasil rute dengan pemburu aktif |
| --- | --- |
| 0 detik | Tidak lolos |
| 4 detik | Tidak lolos |
| 8 detik | Tidak lolos |
| 13 detik | Lolos |

Angka ini hanya berlaku untuk rute skrip yang sama dengan senter padam. Pemain bebas memilih jalur dan strategi lain. Keempat percobaan ini tidak mewakili tingkat keberhasilan pemain manusia.
