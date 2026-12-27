using UnityEngine;
using System.Collections.Generic;
using static Denah;

public partial class Permainan
{
    enum Tingkat { Mudah, Normal, Sulit }
    Tingkat tingkat=Tingkat.Normal;
    float WaktuCuriga=>tingkat==Tingkat.Mudah?3.8f:tingkat==Tingkat.Normal?2.6f:1.65f;
    float BatasKejar=>tingkat==Tingkat.Mudah?6:tingkat==Tingkat.Normal?8:10;
    Arwah ikuti;
    bool Manual=>pilihanPeta.HasValue || ikuti!=null;
    bool Dipandu=>tingkat==Tingkat.Mudah || tingkat==Tingkat.Normal && Manual;
    readonly List<Vector2Int> jalur=new();
    bool terhalang;
    string namaTujuan;

    void Tandai(Vector2Int lokasi,bool hapus)
    {
        ikuti=null;
        pilihanPeta=hapus?null:lokasi;
    }

    void Kesulitan()
    {
        Garis(0,0,lebar,720,new Color(.01f,.016f,.018f,.79f));
        Tulis(92,68,62,"Cara bermain",gading,true);
        Tulis(96,177,21,"Pilih bantuan perjalanan dan tingkat ancaman.",redup);
        string[] nama={"Mudah","Normal","Sulit"};
        string[] rincian={
            "Peta kecil, belokan otomatis, dua P3K dan waktu reaksi lebih lama.",
            "Klik tujuan di peta untuk mendapat arah. Ancaman standar.",
            "Rencanakan rute di peta. Musuh lebih cepat mengenali Arif."
        };
        for(int i=0;i<3;i++)
        {
            int y=247+i*105;
            var area=new Rect(92,y,lebar-184,88);
            bool sorot=area.Contains(Event.current.mousePosition);
            Garis(area.x,y,area.width,86,new Color(.67f,.71f,.69f,sorot?.21f:.07f));
            Tulis(117,y+15,34,nama[i],gading,true);
            Tulis(303,y+27,19,rincian[i],sorot?Color.white:redup);
            if(GUI.Button(area,GUIContent.none,GUIStyle.none))
            {
                tingkat=(Tingkat)i;
                Mulai();
                return;
            }
        }
        if(Pilih(601,"Kembali")) Ubah(Tahap.Menu);
    }

    string ArahMata()
    {
        return (Mathf.RoundToInt(Mathf.Repeat(arah,360)/45)%8) switch
        {
            0=>"Utara",1=>"Timur laut",2=>"Timur",3=>"Tenggara",4=>"Selatan",
            5=>"Barat daya",6=>"Barat",_=>"Barat laut"
        };
    }

    string Wilayah(Vector2Int sel)
    {
        if(sel.y>=16) return sel.x<12?"Asrama utara":sel.x<25?"Paviliun":"Aula utara";
        if(DiGudang(sel)) return "Gudang";
        return sel.x>=17?"Sayap timur":sel.x>=13 && sel.y<3?"Garasi":sel.x>=10?"Klinik":"Rumah lama";
    }

    string TujuanSingkat(char isi)=>isi switch
    {
        'F'=>"Angkat telepon",'L'=>"Ambil pistol",'K'=>"Kunci gudang",'B'=>"Baca buku Ibu",
        'G'=>"Buka gudang",'T'=>"Ambil tang",'C'=>"Buka peti",'P'=>"Potong kawat",
        'R'=>"Ambil kaset",'M'=>"Ambil sekring",'D'=>"Nyalakan listrik",'V'=>"Kirim rekaman lewat radio",
        'W'=>"Kartu akses",'Z'=>"Panel isolasi",'X'=>"Garasi",'S'=>"Senapan",'H'=>"P3K",
        _=>orang.Find(o=>rumah.denah.Isi(o.asal)==isi)?.nama??"Titik pilihan"
    };

    // Peta penuh, peta kecil dan petunjuk layar memakai urutan petak yang sama.
    void HitungRute()
    {
        var denah=rumah.denah;
        var asal=Sel(transform.position);
        char isi=TujuanPeta();
        var akhir=ikuti!=null?Sel(ikuti.badan.position):pilihanPeta??denah.Ruang.Find(s=>denah.Isi(s)==isi);
        namaTujuan=ikuti!=null?ikuti.nama:TujuanSingkat(denah.Isi(akhir));
        terhalang=false;
        jalur.Clear();
        jalur.Add(asal);
        while(asal!=akhir && jalur.Count<denah.Ruang.Count)
        {
            var lanjut=denah.Berikut(asal,akhir);
            if(!pintuGudang && lanjut==new Vector2Int(3,6) || !katup && denah.Isi(lanjut) is 'Q' or 'Y')
            {
                terhalang=true;
                break;
            }
            jalur.Add(lanjut);
            asal=lanjut;
        }
    }

    static string Belok(float selisih)
    {
        if(Mathf.Abs(selisih)>143) return "Putar balik";
        if(Mathf.Abs(selisih)<30) return "Lurus";
        return selisih>0?"Belok kanan":"Belok kiri";
    }

    string Instruksi()
    {
        if(jalur.Count<2)
        {
            if(terhalang) return "Pintu terkunci. Ikuti rute misi.";
            if(petunjuk!="") return "E    "+petunjuk;
            if(ikuti!=null && ikuti.ikut) return "Kawal sampai ke garasi";
            if(rumah.denah.Isi(jalur[0])=='P') return "Hadap selatan dan dekati pintu";
            return "Dekati "+namaTujuan;
        }
        var langkah=jalur[1]-jalur[0];
        float hadap=Mathf.Atan2(langkah.x,langkah.y)*Mathf.Rad2Deg;
        string putaran=Belok(Mathf.DeltaAngle(arah,hadap));
        if(putaran!="Lurus") return putaran;
        int i=1;
        while(i+1<jalur.Count && jalur[i+1]-jalur[i]==langkah) i++;
        int meter=Mathf.Max(1,Mathf.RoundToInt(Jarak(transform.position,Pusat(jalur[i]))));
        if(i+1==jalur.Count) return "Lurus "+meter+" m";
        var sesudah=jalur[i+1]-jalur[i];
        return "Lurus "+meter+" m, lalu "+(langkah.y*sesudah.x-langkah.x*sesudah.y>0?"kanan":"kiri");
    }

    void PenandaArif(float x,float y,float ukuran)
    {
        var lama=GUI.matrix;
        GUIUtility.RotateAroundPivot(arah,new Vector2(x,y));
        float jarak=ukuran*1.38f;
        Ikon("BidangPandang",x-jarak*.5f,y-jarak,jarak,Color.white);
        Ikon("Penunjuk",x-9,y-ukuran-6,18,Color.white);
        GUI.matrix=lama;
        float langkahKaki=Mathf.Sin(jarakLangkah*7)*1.5f;
        Ikon("ArifPeta",x-ukuran*.5f,y-ukuran*.5f+langkahKaki,ukuran,Color.white);
    }

    void Pemandu()
    {
        if(sembunyi || tingkat==Tingkat.Sulit) return;
        HitungRute();
        float tengah=lebar*.5f;
        Garis(tengah-192,15,384,72,new Color(.018f,.025f,.03f,.72f));
        Ucapan(19,(Manual?"Tujuan pilihan     ":"")+namaTujuan,18);
        Ucapan(44,Dipandu?Instruksi():"M    Tandai tujuan untuk panduan",22);
        if(!Dipandu || bidik) return;
        // Potongan denah mengikuti posisi Arif. Utara tetap berada di atas.
        const float ukuran=20;
        float x=24,y=85;
        GUI.BeginGroup(new Rect(x,y,166,166));
        Garis(0,0,166,166,new Color(.022f,.042f,.046f,.83f));
        float X(int a)=>83+(a-transform.position.x/Ukuran)*ukuran;
        float Y(int b)=>83-(b-transform.position.z/Ukuran)*ukuran;
        var denah=rumah.denah;
        var asal=jalur[0];
        for(int i=asal.x-5;i<=asal.x+5;i++)
        for(int j=asal.y-5;j<=asal.y+5;j++)
        {
            var petak=new Vector2Int(i,j);
            if(!denah.Terbuka(petak)) continue;
            Garis(X(i)-8,Y(j)-8,denah.Terbuka(petak+Vector2Int.right)?20:16,
                denah.Terbuka(petak+Vector2Int.down)?20:16,new Color(.36f,.45f,.44f));
        }
        for(int i=1;i<jalur.Count;i++)
        {
            var a=jalur[i-1];
            var b=jalur[i];
            Garis(Mathf.Min(X(a.x),X(b.x))-2,Mathf.Min(Y(a.y),Y(b.y))-2,
                4+Mathf.Abs(a.x-b.x)*ukuran,4+Mathf.Abs(a.y-b.y)*ukuran,new Color(1,.84f,.42f));
        }
        var akhir=jalur[^1];
        if(akhir!=asal) Ikon("PinLokasi",X(akhir.x)-10,Y(akhir.y)-20,20,Color.white);
        GUI.EndGroup();
        PenandaArif(x+83,y+83,23);
        Garis(x,y+166,166,25,new Color(.02f,.025f,.028f,.8f));
        Tulis(x+10,y+167,15,ArahMata(),gading);
        Tulis(x+138,y+167,15,"M",redup);
    }
}
