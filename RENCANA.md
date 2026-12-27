# Rancangan versi 0.6.0

## Ritme pengejaran

Ada 16 musuh. Setiap musuh berkeliling di antara pos wilayahnya, termasuk selama masa aman. Deteksi baru berlangsung setelah masa aman habis dan Arif memicu ancaman. Musuh kembali berpatroli setelah kehilangan jejak atau pulih dari pingsan.

| Tingkat | Aman di awal | Curiga | Kejar | Jeda | Luka Arif |
| --- | --- | --- | --- | --- | --- |
| Mudah | 35 detik | 3,8 detik | 6 detik | 13 detik | 20 |
| Normal | 22 detik | 2,6 detik | 8 detik | 9 detik | 25 atau 34 |
| Sulit | 12 detik | 1,65 detik | 10 detik | 6 detik | 42 |

Di tingkat Normal, Arif mendapat 22 detik di awal. Setelah itu, ancaman mulai aktif saat Arif menjawab telepon, mengambil kunci, menolong seseorang, menyerang atau masuk ke sisi timur. Bunyi lari mengundang penyelidikan dalam radius lima meter, sedangkan suara keras hingga dua belas meter. Suara memberi musuh lokasi terakhir, tanpa pelacakan terus-menerus.

Dalam tingkat Normal, musuh yang melihat target menaikkan kecurigaan selama 2,6 detik. Saat pandangan terputus sebelum terdeteksi, kecurigaan turun. Setelah pengejaran dimulai, musuh kehilangan jejak dalam 1,8 detik di balik penghalang. Batas pengejaran delapan detik, dilanjutkan jeda sembilan detik. Seusai pingsan ada tambahan enam detik untuk menjauh. Setiap musuh punya waktu reaksi sendiri.

| Peralatan | Pingsan | Penggunaan |
| --- | --- | --- |
| Pisau | 14 detik | Bertahan dari jarak dekat |
| Pistol | 24 detik | Membuka jalan dan menjaga penyintas |
| Senapan | 35 detik | Melumpuhkan beberapa musuh di depan |

## Navigasi

Denah 35 kali 26 memuat 490 petak terbuka berukuran 3,8 meter. Ada dua jalur masuk ke sayap timur dan empat jalur ke kompleks utara. Gerbang gudang memerlukan kunci. Pintu kamar isolasi dikendalikan oleh satu panel berkartu. Peta menampilkan jalur terpendek, berhenti di pintu terkunci dan memberi peringatan jika pemain memilih tujuan yang belum bisa dicapai.

Peta kecil mengikuti posisi Arif dengan utara di atas. Jarum arah berputar mengikuti kamera, sedangkan ikon manusia tetap tegak. Rute dihitung dari posisi saat ini saat berganti petak. Penanda lokasi terhapus saat dicapai. Penanda nama mengikuti penyintas sampai tiba atau gugur.

Di Mudah, pemandu mencari sasaran misi berikutnya ketika tidak ada penanda. Di Normal, tujuan tampil tetapi peta kecil dan petunjuk jalan memerlukan penanda. Di Sulit hanya denah lengkap yang menampilkan jalur.

## Evakuasi

Empat orang di area awal, dua di kamar isolasi dan empat di utara berjalan ke garasi setelah ditolong. Kapasitas kendaraan di luar Arif adalah satu, tiga dan sepuluh orang. Kaset Mira diperlukan untuk meminta bantuan udara. Panel hasil menampilkan jumlah orang selamat, gugur dan tertinggal.
