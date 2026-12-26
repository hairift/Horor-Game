# Catatan pengujian 0.1.0

Lingkungan acuan menggunakan Windows 11 x64, Unity 6000.7.1f1, AMD Radeon Vega 8, Direct3D 11, dan jendela 1280 × 720. Pengujian dilakukan pada aplikasi Windows dengan opsi `-ujiRumah`.

| Pemeriksaan | Cara memeriksa |
| --- | --- |
| Struktur proyek | Pemeriksa Unity memindai berkas meta, GUID dan rujukan skrip. |
| Denah | Pencarian melebar dari tiap sel menuju pintu menolak ruangan terputus. |
| Cahaya | Setelah jam pertama diambil, sorot diarahkan ke Penunggu selama 50 langkah simulasi. Pergeseran di atas 10 cm menggagalkan uji. |
| Tertangkap | Senter dimatikan. Penunggu harus mendekat sampai tahap kalah aktif. |
| Rute tiga bab | Pengendali pemain bergerak melalui koordinat belokan. Uji gagal jika terhalang, tertangkap sebelum keluar, atau gagal memasuki tahap berikutnya. |
| Akhir cerita | Pintu ketiga harus menghasilkan tahap tamat. |
| Tampilan | Periksa 16 gambar, termasuk menu, pengaturan, kredit, jeda, kalah, tiga bab, interaksi, pintu, transisi dan tamat. |
| Distribusi | Periksa integritas ZIP dan bandingkan berkas aplikasi dengan keluaran Unity. |

Uji perjalanan memakai langkah simulasi 0,02 detik dan arah pandang terprogram. Hasilnya menunjukkan setidaknya satu rute yang bisa diselesaikan per bab. Uji ini tidak mengukur laju bingkai, kenyamanan kendali fisik, pengalaman pemain baru atau kompatibilitas lintas perangkat. Pengaturan suara, penyimpanan lintas sesi dan mode layar penuh masih memerlukan pemeriksaan manual.
