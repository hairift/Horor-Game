using UnityEngine;
using static Denah;

public partial class Permainan
{
    readonly System.Collections.Generic.Dictionary<string,Texture2D> gambar=new();
    Texture2D Gambar(string nama)
    {
        if(!gambar.TryGetValue(nama,out var hasil)) gambar[nama]=hasil=Resources.Load<Texture2D>(nama);
        return hasil;
    }

    void Ikon(string nama,float x,float y,float besar,Color warna)
    {
        GUI.color=warna;
        GUI.DrawTexture(new Rect(x,y,besar,besar),Gambar(nama));
        GUI.color=Color.white;
    }

    void Status()
    {
        Ikon("Nyawa",34,34,29,new Color(.88f,.24f,.23f));
        Tulis(73,30,24,nyawa.ToString(),gading);
        Ikon("Obat",134,36,23,gading);
        Tulis(164,35,17,obat.ToString(),gading);
        Ikon("Alat"+pilihan,lebar-206,17,58,gading);
        if(pilihan!=3)
        {
            Ikon("Peluru",lebar-137,33,27,gading);
            Tulis(lebar-100,22,30,isi[pilihan].ToString(),gading);
            Tulis(lebar-66,35,18,simpan[pilihan].ToString(),redup);
            if(isiUlang>0 || isi[pilihan]==0) Tulis(lebar-165,74,16,isiUlang>0?"Mengisi":simpan[pilihan]>0?"R   Isi ulang":"Kosong",gading);
            if(kilat.enabled)
            {
                var titik=mata.WorldToViewportPoint(kilat.transform.position);
                float x=titik.x*lebar,y=(1-titik.y)*720;
                Ikon("Sembur",x-77,y-77,154,new Color(1,.57f,.15f,.76f));
                Ikon("Sembur",x-48,y-48,96,Color.white);
            }
        }
        foreach(var o in orang)
        {
            if(o.aman || o.nyawa<=0 || Jarak(transform.position,o.badan.position)>7) continue;
            var atas=o.badan.position+Vector3.up*(o.tinggi+.23f);
            var layar=mata.WorldToViewportPoint(atas);
            if(layar.z<1.2f || Physics.Linecast(transform.position,atas)) continue;
            float kiri=layar.x*lebar-26, baris=(1-layar.y)*720;
            Tulis(kiri+1,baris+1,17,o.nama,Color.black);
            Tulis(kiri,baris,17,o.nama,new Color(.68f,1,.86f));
            if(o.ikut) Garis(kiri,baris+26,.52f*o.nyawa,3,new Color(.43f,.86f,.67f));
        }
        if(kebal>1.37f) Garis(0,0,lebar,720,new Color(.55f,.01f,0,(kebal-1.37f)*.78f));
    }

    void Komik()
    {
        bool awal=tahap==Tahap.Prolog;
        Garis(0,0,lebar,720,Color.black);
        float luas=Mathf.Min(1090,lebar);
        float kiri=(lebar-luas)*.5f;
        GUI.DrawTexture(new Rect(kiri,0,luas,502),Gambar(awal?"Prolog":"Epilog"),ScaleMode.ScaleAndCrop);
        for(int i=0;i<3;i++) if(i!=panel) Garis(kiri+i*luas/3,0,luas/3,502,new Color(0,0,0,.68f));
        string[] narasi=awal?new[]{
            "Tujuh tahun setelah Mira hilang, telepon pos ambulans berdering.",
            "Rumah kami ternyata pintu masuk ke klinik Ayah.",
            "Sepuluh orang masih bernapas di dalam. Aku tak punya waktu menunggu bantuan."
        }:new[]{
            "Saat fajar, aku meninggalkan klinik dengan "+(kendaraan==0?"motor.":kendaraan==1?"mobil.":"helikopter."),
            siaran?"Pos tujuh belas menyiarkan rekaman Mira. Keluarga pasien akhirnya tahu.":"Petugas menutup jalan ke klinik. Berkas percobaan Ayah tak pernah sampai ke pos.",
            penumpang==orang.Count?"Mira mengetuk kaca sekali. Kali ini aku bisa memeluk adikku.":"Aku membacakan nama yang belum kembali. Petugas mencatatnya satu per satu."
        };
        string[] rincian=awal?new[]{
            "“Mas Arif, jemput kami. Kalau ada yang menjawab tiga ketukanmu, itu bukan aku.”",
            "Percobaan genetik mengubah para pasien. Sesuatu di lorong meniru suara mereka.",
            "Cari pistol di lemari barat. Kawal mereka sampai ke garasi. Jangan biarkan mereka lari sendirian."
        }:new[]{
            "Selamat   "+penumpang+" dari 10       Gugur   "+orang.FindAll(o=>o.nyawa==0).Count+"       Tertinggal   "+(orang.Count-penumpang-orang.FindAll(o=>o.nyawa==0).Count),
            siaran?"Tim penyelidik menyita arsip klinik sebelum sempat dibakar.":"Di laporan terakhir, mereka menyebutnya kebakaran biasa.",
            penumpang==orang.Count?"Untuk pertama kalinya dalam tujuh tahun, telepon itu diam.":"Dari rumah kosong itu, telepon pos kembali berdering."
        };
        Ucapan(524,narasi[panel],28);
        Ucapan(577,rincian[panel],20);
        Ucapan(649,!awal && panel==2?"Spasi    Menu utama":"Spasi    Lanjut",17);
        if(GUI.Button(new Rect(0,0,lebar,720),GUIContent.none,GUIStyle.none)) Lanjut();
    }

    void Tas()
    {
        Tulis(92,54,66,"Tas Arif",gading,true);
        for(int i=1;i<=3;i++)
        {
            float x=95+(i-1)*287;
            bool ada=i==3 || (i==1?pistol:senapan);
            var kotak=new Rect(x,171,264,170);
            Garis(x,171,264,170,new Color(.71f,.8f,.75f,pilihan==i?.2f:.06f));
            Ikon("Alat"+i,x+21,176,86,ada?gading:Color.gray);
            Tulis(x+18,262,21,i+"    "+(i==1?"Pistol Ayah":i==2?"Laras ganda":"Pisau"),gading);
            Tulis(x+18,301,17,!ada?"Belum ditemukan":i==3?"Jarak dekat":isi[i]+" siap     "+simpan[i]+" cadangan",redup);
            if(ada && GUI.Button(kotak,GUIContent.none,GUIStyle.none)) { PilihAlat(i);Ubah(Tahap.Main); }
        }
        if(Pilih(369,"H    Gunakan P3K     "+obat)) {Rawat();Ubah(Tahap.Main);}
        Tulis(96,442,21,"Botol   "+lempar+"      "+(kunci?"Kunci gudang     ":"")+(tang?"Tang     ":"")+(kuningan?"Kunci kuningan     ":"")+(rekaman?"Kaset     ":"")+(sekring&&!listrik?"Sekring":""),gading);
        Tulis(96,505,19,"Klik kiri   Serang      Klik kanan   Bidik      R   Isi ulang      Q   Lempar botol",redup);
        Tulis(96,555,20,Tugas(),gading);
    }

    Vector2Int? pilihanPeta;

    char TujuanPeta()
    {
        if(telepon && !pistol && !kunci) return 'L';
        if(!kunci) return telepon?'K':'F';
        if(!buku && !kuningan) return 'B';
        if(!pintuGudang) return 'G';
        if(!tang) return 'T';
        if(!kuningan) return 'C';
        if(!putus) return 'P';
        if(!orang.Exists(o=>o.ikut)) return 'J';
        if(!rekaman) return 'R';
        if(!sekring) return 'M';
        if(!listrik) return 'D';
        if(!siaran) return 'V';
        if(!kartu) return 'W';
        if(!katup) return 'Z';
        foreach(var o in orang) if(!o.ikut) return rumah.denah.Isi(o.asal);
        return 'X';
    }

    void Peta()
    {
        GUI.DrawTexture(new Rect(0,0,lebar,720),Gambar("CetakBiru"));
        float kiri=(lebar-1010)/2;
        var denah=rumah.denah;
        var asal=Sel(transform.position);
        HitungRute();
        var akhir=jalur[^1];
        var tinta=new Color(.08f,.13f,.14f);
        var hijau=new Color(.49f,.95f,.73f);
        var kuning=new Color(1,.83f,.43f);
        const int langkah=17;
        float X(int x)=>kiri+langkah*x;
        float Y(int y)=>128+(denah.Tinggi-y-1)*langkah;
        Tulis(kiri,23,38,"Denah evakuasi",gading,true);
        Tulis(kiri+324,37,18,Wilayah(asal)+"     Menghadap "+ArahMata(),gading);
        Tulis(kiri,68,17,Tugas(),Color.white);
        foreach(var sel in denah.Ruang)
        {
            float x=X(sel.x),y=Y(sel.y);
            var warna=sel.y>=16?new Color(.63f,.58f,.69f):DiGudang(sel)?new Color(.67f,.53f,.47f):sel.x>=17?new Color(.59f,.64f,.53f):sel.x>=10?new Color(.43f,.68f,.7f):new Color(.78f,.74f,.64f);
            Garis(x,y,denah.Terbuka(sel+Vector2Int.right)?17:15,denah.Terbuka(sel+Vector2Int.down)?17:15,warna);
            if(Event.current.type==EventType.MouseDown && new Rect(x,y,17,17).Contains(Event.current.mousePosition))
            {
                Tandai(sel,Event.current.button==1);
                Event.current.Use();
            }
        }
        for(int i=1;i<jalur.Count;i++)
        {
            var a=jalur[i-1];
            var b=jalur[i];
            Garis(Mathf.Min(X(a.x),X(b.x))+6,Mathf.Min(Y(a.y),Y(b.y))+6,
                4+langkah*Mathf.Abs(b.x-a.x),4+langkah*Mathf.Abs(b.y-a.y),kuning);
        }
        foreach(var sel in denah.Ruang)
        {
            char isi=denah.Isi(sel);
            string tanda=isi switch {
                '1' or '2' or '3' or '4' or 'N' or 'J' or 'I' or 'U' or 'Y' or 'Q'=>orang.Exists(o=>o.asal==sel && !o.ikut)?"?":"",
                'H'=>rumah.sasaran[sel].gameObject.activeSelf?"+":"",
                'X'=>"X",'L' when !pistol=>"1",'S' when !senapan=>"2",_=>""};
            float x=X(sel.x),y=Y(sel.y);
            if(sel==akhir) tanda="";
            if(tanda!="") Tulis(x+4,y-2,14,tanda,tinta);
        }
        foreach(var o in orang) if(o.ikut && !o.aman && o.nyawa>0)
            Garis(X(Sel(o.badan.position).x)+4,Y(Sel(o.badan.position).y)+4,11,11,hijau);
        if(akhir!=asal) Ikon("PinLokasi",X(akhir.x)-4,Y(akhir.y)-16,24,Color.white);
        PenandaArif(kiri+8+transform.position.x*langkah/Ukuran,
            Y(0)+8-transform.position.z*langkah/Ukuran,24);
        float kanan=kiri+656;
        Tulis(kanan,100,25,"Penyintas",gading,true);
        for(int i=0;i<orang.Count;i++)
        {
            var o=orang[i];
            float y=151+i*35;
            var bidang=new Rect(kanan-8,y-4,297,33);
            if(ikuti==o || bidang.Contains(Event.current.mousePosition))
                Garis(bidang.x,bidang.y,297,32,new Color(1,1,1,.12f));
            Tulis(kanan,y,16,o.nama,gading);
            Tulis(kanan+104,y,16,o.aman?"Di garasi":o.nyawa==0?"Gugur":o.ikut?"Dikawal   "+o.nyawa:"Cari di peta",o.ikut?hijau:redup);
            if(o.nyawa>0 && GUI.Button(bidang,GUIContent.none,GUIStyle.none))
            {
                ikuti=o.aman?null:o;
                pilihanPeta=o.aman?garasi:null;
            }
        }
        Tulis(kanan,510,18,(Manual?"Pilihan    ":"Misi    ")+namaTujuan,kuning);
        Tulis(kiri,591,16,"Merah   Arif       ?   Penyintas       +   Obat       X   Garasi       1   Pistol       2   Senapan",gading);
        Tulis(kiri,616,16,terhalang?"Rute berhenti di pintu terkunci. Ikuti misi pembuka.":"Klik nama atau lorong untuk menandai tujuan. Klik kanan di jalur untuk menghapus tanda.",kuning);
        if(GUI.Button(new Rect(kanan,544,260,46),GUIContent.none,GUIStyle.none))
        {
            pilihanPeta=null;
            ikuti=null;
        }
        Tulis(kanan,551,20,"Tampilkan rute misi",gading);
    }

    void Evakuasi()
    {
        Garis(0,0,lebar,720,Color.black);
        float x=(lebar-990)/2;
        Tulis(x,24,48,"Garasi",gading,true);
        Tulis(x+276,51,21,!Siap?"Kawal setidaknya satu penyintas sampai ke garasi.":Selamat+" orang siap berangkat. Yang belum tiba akan tertinggal.",redup);
        GUI.DrawTexture(new Rect(x,117,990,388),Gambar("Garasi"),ScaleMode.ScaleAndCrop);
        for(int i=0;i<3;i++)
        {
            float kiri=x+i*330;
            var kotak=new Rect(kiri,117,330,475);
            bool bisa=Siap && (i<2 || siaran);
            if(!bisa || !kotak.Contains(Event.current.mousePosition)) Garis(kiri,117,330,388,new Color(0,0,0,bisa?.24f:.65f));
            Tulis(kiri+25,515,26,i==0?"Motor":i==1?"Mobil":"Helikopter",gading,true);
            Tulis(kiri+25,558,18,!Siap?"Menunggu penyintas":!bisa?"Kirim rekaman melalui radio":"Arif dan "+(i==0?1:i==1?3:orang.Count)+" penyintas",redup);
            if(bisa && GUI.Button(kotak,GUIContent.none,GUIStyle.none)) Berangkat(i);
        }
        if(Pilih(624,"Kembali mencari")) Ubah(Tahap.Main);
    }
}
