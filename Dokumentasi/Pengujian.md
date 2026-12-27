# Pengujian versi 0.6.0

Aplikasi Windows x64 diuji dengan Direct3D 11 di Radeon Vega 8. Sesi terakhir menyelesaikan 161 pemeriksaan dan menyimpan 32 gambar berukuran 1280 × 720. Pemeriksaan dijalankan di aplikasi dengan argumen `-ujiRumah`. Lihat [panduan pengembangan](Pengembangan.md) dan [galeri](Galeri.md).

## Navigasi

- Peta menunjukkan telepon terlebih dahulu, lalu pistol setelah panggilan. Arah ke pistol berubah antara belok kiri, belok kanan dan putar balik ketika kamera diputar.
- Saat Arif mengambil jalan yang salah, pemeriksaan memastikan jalur baru dimulai di petak saat ini dan tetap berakhir di tujuan pilihan. Penanda bisa dihapus dan penanda lokasi selesai otomatis saat tiba.
- Peta berhenti sebelum pintu isolasi yang masih terkunci. Rute ke radio muncul setelah panel listrik diaktifkan.
- Pilihan Mudah memberi dua kotak P3K dan panduan otomatis. Normal memberi panduan saat penanda dipasang. Sulit meniadakan panduan sambil berjalan dan mempersingkat waktu deteksi.

## Patroli dan evakuasi

- Keenam belas musuh harus berpindah lebih dari satu meter di awal simulasi. Dalam pengujian lanjutan dengan deteksi dimatikan, setiap musuh harus berganti pos dalam waktu paling lama 45 detik simulasi.
- Pengujian memeriksa ketersediaan animasi, deteksi tertunda, pengejaran dan kehilangan jejak.
- Arif mengikuti jalur fisik untuk mengambil peralatan, mencoba sandi dan pilihan radio, membuka isolasi dan menemui sepuluh penyintas. Ketiga kapasitas kendaraan diperiksa.
- Pengujian mengukur durasi pingsan akibat pistol dan pisau serta konsumsi peluru senapan. Luka, P3K, gugurnya penyintas, kekalahan, mulai ulang dan mode layar penuh juga diperiksa.

## Batas pengujian

Pengujian menggunakan langkah waktu buatan. Musuh dilumpuhkan saat menguji perjalanan penyintas ke garasi. Serangan diuji terpisah. Pilihan tingkat dan penanda diatur melalui kode pengujian. Hasil ini belum mewakili permainan manusia dari awal sampai akhir pada setiap tingkat atau semua spesifikasi laptop.
