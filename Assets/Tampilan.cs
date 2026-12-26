using UnityEngine;

public partial class Permainan
{
    static readonly Color gading=new(.954f,.886f,.756f);
    static readonly Color emas=new(.78f,.79f,.72f);
    static readonly Color redup=new(.73f,.74f,.7f);
    readonly GUIStyle gaya=new();
    float lebar;

    void Tulis(float x,float y,float ukuran,string isi,Color warna,bool besar=false,bool tengah=false)
    {
        gaya.font=besar?judul:teks;
        gaya.fontSize=(int)ukuran;
        gaya.alignment=tengah?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft;
        gaya.normal.textColor=warna;
        GUI.Label(new Rect(x,y,tengah?lebar:1050,ukuran*1.5f),isi,gaya);
    }

    void Garis(float x,float y,float panjang,float tinggi,Color warna)
    {
        GUI.color=warna;
        GUI.DrawTexture(new Rect(x,y,panjang,tinggi),Texture2D.whiteTexture);
        GUI.color=Color.white;
    }

    bool Pilih(int y,string kata)
    {
        var bidang=new Rect(94,y,338,46);
        bool sentuh=bidang.Contains(Event.current.mousePosition);

        Tulis(sentuh?110:96,y+3,25,kata,sentuh?Color.white:gading);
        return GUI.Button(bidang,GUIContent.none,GUIStyle.none);
    }

    float Geser(int y,string label,float nilai,float bawah,float atas)
    {
        Tulis(96,y,22,label,gading);
        Tulis(434,y,21,Mathf.RoundToInt(nilai*100)+"%",emas);
        return GUI.HorizontalSlider(new Rect(96,44+y,380,28),nilai,bawah,atas);
    }

    void OnGUI()
    {
        if(!teks) return;
        float skala=Mathf.Min(Screen.height/720f,Screen.width/1080f);
        lebar=Screen.width/skala;
        GUI.matrix=Matrix4x4.TRS(new Vector3(0,(Screen.height-720*skala)*.5f),Quaternion.identity,Vector3.one*skala);
        if(tahap==Tahap.Serang) return;
        if(tahap==Tahap.Main)
        {
            if(pistol && !sembunyi)
            {
                float x=lebar*.5f;
                var warna=tandaKena>0?new Color(1,.32f,.24f):gading;
                Garis(x-1.5f,358.5f,3,3,warna);
                if(bidik || tandaKena>0)
                {
                    Garis(x-12,359,6,2,warna);
                    Garis(x+6,359,6,2,warna);
                }
                Tulis(lebar-218,649,19,isiUlang>0?"Mengisi pistol":peluru==0 && cadangan>0?"R    Isi ulang":peluru+"   siap     "+cadangan+"   cadangan",gading);
            }
            if(sembunyi)
            {
                Garis(0,0,lebar,720,new Color(0,0,0,.52f));
                for(int i=0;i<720;i+=85) Garis(0,i,lebar,61,new Color(.035f,.028f,.023f,.98f));
            }
            if(tenaga<.98f) Garis((lebar-112)/2,694,112*tenaga,2,redup);
            if(petunjuk!="" && bahaya<.76f && !bidik) Ucapan(478,"E    "+petunjuk,22);
            if(sisaPesan>0) Ucapan(563,pesan,25);
            if(waktu<14 || pistol && sisaPesan>0) Ucapan(641,pistol?"Klik kiri   Tembak       Klik kanan   Bidik       R   Isi ulang       Tab   Catatan":"Tab   Catatan Arif       F   Senter       Shift   Lari       Q   Lempar botol       Esc   Jeda",17);
            return;
        }
        if(tahap==Tahap.Menu)
        {
            Tulis(90,102,76,"The Last",gading,true);
            Tulis(83,168,133,"Knock",gading,true);
            if(Pilih(395,"Masuk rumah")) Mulai();
            if(Pilih(445,"Pengaturan")) {kembali=tahap;Ubah(Tahap.Atur);}
            if(Pilih(495,"Kredit")) {kembali=tahap;Ubah(Tahap.Kredit);}
            if(Pilih(545,"Keluar")) Application.Quit();
            return;
        }
        Garis(0,0,lebar,720,new Color(0,0,0,.72f));
        string kepala=tahap switch {
            Tahap.Jeda=>"Jeda",Tahap.Sandi=>"Peti kuningan",Tahap.Catatan=>"Catatan Arif",
            Tahap.Kalah=>penyebab+" menemukanmu",Tahap.Atur=>"Pengaturan",Tahap.Arsip=>"Buku jaga Ayah",
            Tahap.Kredit=>"Kredit",Tahap.Radio=>"Saluran tujuh belas",_=>tertipu?"Suara pinjaman":siaran?"Pos tujuh belas":rekaman?"Satu ketukan":"Panggilan kedua"};
        Tulis(90,76,69,kepala,gading,true);
        switch(tahap)
        {
            case Tahap.Catatan:
                Tulis(96,196,26,Tugas(),Color.white);
                Tulis(96,251,20,"Pintu depan di selatan. Kamar Ibu di barat. Ruang baca di timur. Gudang di utara.",redup);
                int sisi=Mathf.RoundToInt(Mathf.Repeat(arah,360)/90)%4;
                Tulis(96,587,19,"Menghadap "+(sisi switch {0=>"utara",1=>"timur",2=>"selatan",_=>"barat"}),redup);
                Tulis(96,292,21,"Aku mengetuk tiga kali. Mira menjawab sekali. Sudah tujuh tahun dia hilang.",gading);
                if(buku)
                {
                    Tulis(96,340,22,"Tulisan Ibu di buku tua",redup);
                    Tulis(96,377,24,"“Sandi peti itu ketukanmu, balasan Mira, lalu lamanya kau menunggu.”",gading,true);
                }
                Tulis(96,441,20,"Bawaan     "+(kunci?"Kunci gudang    ":"")+(tang?"Tang    ":"")+(kuningan?"Kunci kuningan    ":"")+(rekaman?"Rekaman Mira    ":"")+"Botol kaca   "+lempar,gading);
                Tulis(96,478,19,(pistol?"Pistol   "+peluru+" siap, "+cadangan+" cadangan. Klik kiri menembak, klik kanan membidik, R mengisi.":"Pistol Ayah ada di lemari barat, di ujung kiri lorong telepon."),redup);
                Tulis(96,510,19,(luka>0?"Terluka. ":"")+(listrik?"Radio menyala. ":sekring?"Membawa sekring. ":"")+(siaran?"Rekaman sudah terkirim.":"Hindari cahaya Gema dan terjangan Pendobrak."),redup);
                Tulis(96,539,19,"WASD   Bergerak      E   Gunakan      Shift   Lari      F   Senter      Q   Lempar      Tab   Catatan",redup);
                if(Pilih(627,"Tutup catatan")) Ubah(Tahap.Main);
                if(GUI.Button(new Rect(457,622,326,53),GUIContent.none,GUIStyle.none)) Ubah(Tahap.Arsip);
                Tulis(469,629,24,"Baca buku jaga Ayah",gading);
                break;
            case Tahap.Radio:
                Tulis(96,204,22,"Arif mendekatkan pemutar kaset ke mikrofon. Suara Mira menghilang di tengah kalimat.",redup);
                Tulis(96,266,27,"Tok.     Tok.     Tok.",gading,true);
                Tulis(96,332,23,"“Mas, kalau itu kamu, ulangi persis yang baru kamu dengar.”",gading,true);
                Tulis(96,381,21,"Di balik desis radio, seorang anak berbisik, “Ingat cara kita dulu.”",redup);
                if(Pilih(463,"Balas tiga ketukan")) JawabRadio(true);
                if(Pilih(518,"Balas satu ketukan")) JawabRadio(false);
                if(Pilih(590,"Matikan radio")) Ubah(Tahap.Main);
                break;
            case Tahap.Arsip:
                if(halaman==1)
                {
                    Tulis(96,201,24,"18 Oktober     Pukul 02.17",gading,true);
                    Tulis(96,253,21,"Arif, ingat mainan kaleng yang kita sambung dengan benang dari kamarmu ke kamar Mira?",redup);
                    Tulis(96,296,21,"Tadi kulihat benang itu bergerak. Seseorang menariknya dari balik tembok.",redup);
                    Tulis(96,355,21,"Aku potong benangnya. Suaranya pindah ke telepon. Lalu ke radio.",redup);
                    Tulis(96,411,21,"Yang di dalam tembok itu cuma bisa mengulang. Jangan pernah meniru ketukannya.",gading);
                    Tulis(96,488,24,"Di tepi halaman, dengan tulisan Mira",gading,true);
                    Tulis(96,536,21,rekaman?"Ayah tidak pulang malam itu. Di kaset ini kusimpan suara terakhirnya.":"Kaset itu masih di utara gudang. Mas, dengarkan sampai habis.",redup);
                }
                else
                {
                Tulis(96,201,24,"17 Oktober     Pukul 22.15",gading,true);
                Tulis(96,245,21,"Mira sudah kuantar ke pos. Lima menit kemudian suaranya memanggilku dari gudang.",redup);
                Tulis(96,286,21,"Aku tak menjawab. Gagang pintu mulai bergerak sendiri.",redup);
                Tulis(96,347,24,"18 Oktober     Pukul 01.40",gading,true);
                Tulis(96,392,21,pistol?"Penyahut bangkit lagi setelah tujuh detik. Bunyi pistol membuat lantai di barat bergetar.":"Kusimpan pistol di lemari barat. Peluru cadangan ada di lorong menuju pos timur.",redup);
                Tulis(96,430,21,"Kalau Gema muncul, matikan senter. Kalau Pendobrak berhenti dan bersiap, minggir.",redup);
                Tulis(96,492,24,"Pesan untuk Arif",gading,true);
                Tulis(96,534,21,siaran?"Jangan buka pintu mobil. Tunggu petugas dari pos tujuh belas.":"Ambil sekring di barat laut. Nyalakan panel timur laut dan kirim kaset Mira lewat radio.",redup);
                }
                if(Pilih(593,halaman==0?"Halaman berikutnya":"Halaman sebelumnya")) halaman=1-halaman;
                if(Pilih(648,"Kembali")) Ubah(Tahap.Catatan);
                break;
            case Tahap.Sandi:
                Tulis(96,204,21,buku?"Ketukan Arif, balasan Mira, tahun yang berlalu.":"Di bawah peti terukir pesan. Periksa buku Ibu di ruang baca.",redup);
                Tulis(96,252,56,kode.PadRight(3,'·'),gading,true);
                for(int i=0;i<10;i++)
                {
                    int nilai=(i+1)%10;
                    var bidang=new Rect(96+(i%5)*86,363+74*(i/5),76,63);
                    bool sentuh=bidang.Contains(Event.current.mousePosition);
                    Garis(bidang.x,bidang.y,76,63,new Color(1,1,1,sentuh?.24f:.09f));
                    Tulis(bidang.x+28,bidang.y+8,29,nilai.ToString(),gading);
                    if(GUI.Button(bidang,GUIContent.none,GUIStyle.none) && kode.Length<3) kode+=nilai;
                }
                if(Pilih(516,"Hapus angka")) kode="";
                if(kode.Length==3 && Pilih(566,"Putar kunci")) CobaKode();
                if(Pilih(616,"Tinggalkan peti")) Ubah(Tahap.Main);
                break;
            case Tahap.Jeda:
                if(Pilih(263,"Lanjutkan")) Ubah(Tahap.Main);
                if(Pilih(315,"Mulai ulang")) Mulai();
                if(Pilih(368,"Pengaturan")) { kembali=tahap; Ubah(Tahap.Atur); }
                if(Pilih(420,"Menu utama")) Menu();
                break;


            case Tahap.Atur:
                volume=Geser(268,"Volume",volume,0,1);
                AudioListener.volume=volume;
                terang=Geser(354,"Kecerahan",terang,.7f,2);
                peka=Geser(440,"Kepekaan tetikus",peka,.5f,4);
                if(Pilih(526,Screen.fullScreen?"Mode jendela":"Layar penuh")) Screen.fullScreen=!Screen.fullScreen;
                if(Pilih(590,"Simpan dan kembali"))
                {
                    PlayerPrefs.SetFloat("peka",peka);
                    PlayerPrefs.SetFloat("volume",volume);
                    PlayerPrefs.SetFloat("terang",terang);
                    PlayerPrefs.Save();
                    Ubah(kembali);
                }
                break;
            case Tahap.Kredit:
                Tulis(96,275,23,"Permainan dan desain     Hairift",gading);
                Tulis(96,320,23,"Model dan material     Seniman Poly Haven",gading);
                Tulis(96,365,23,"Musik     Ghost Story, Kevin MacLeod",gading);
                Tulis(96,410,21,"Efek     Mito551, yadronoff, cmusounddesign, mypantsfelldown",gading);
                Tulis(96,458,19,"Lihat KREDIT.md untuk sumber dan lisensi lengkap.",redup);
                Tulis(96,500,19,"Makhluk     Goth Scarecrow dan Standout 7",redup);
                if(Pilih(555,"Kembali")) Ubah(kembali);
                break;
            default:
                string baris=tahap==Tahap.Kalah?"Putuskan pandangannya. Sembunyi di lemari saat ia masih jauh.":
                    tertipu?"Arif berlari ke pos. Mira menyambutnya dengan tiga ketukan di kaca.":
                    siaran?"Di bawah lampu pos, Mira mengetuk kaca tiga kali. Arif membalas sekali.":
                    rekaman?"Arif membiarkan telepon berdering. Ia mengetuk kaca mobil tiga kali.":"Di luar rumah, telepon Arif berdering lagi. Suara Mira berbisik.";
                Tulis(96,266,27,baris,gading,true);
                if(tahap==Tahap.Tamat)
                    Tulis(96,330,27,tertipu?"Arif ingin berteriak. Dari mulutnya hanya keluar tiga ketukan yang sama.":siaran?"Mereka berpelukan. Di radio, suara Ayah berbisik, “Sekarang ayah boleh pulang?”":rekaman?"Dari kursi belakang terdengar satu ketukan.":"“Mas, aku di gudang.” Tangan Arif kembali meraih gagang pintu.",gading,true);
                if(Pilih(450,tahap==Tahap.Kalah?"Coba lagi":"Main lagi")) Mulai();
                if(Pilih(505,"Menu utama")) Menu();
                break;
        }
    }

    void Ucapan(float y,string isi,int ukuran)
    {
        Tulis(1,y+2,ukuran,isi,Color.black,ukuran>=25,true);
        Tulis(0,y,ukuran,isi,gading,ukuran>=25,true);
    }
}
