using UnityEngine;

public partial class Permainan
{
    static readonly Color gading=new(.954f,.886f,.756f);
    static readonly Color emas=new(.91f,.596f,.334f);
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
        if(sentuh) Garis(96,y+23,25,2,emas);
        Tulis(sentuh?137:96,y+3,25,kata,sentuh?emas:gading);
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
        if(tahap==Tahap.Main)
        {
            Garis(30,25,3,45,emas);
            Tulis(46,20,17,"BAB 0"+(bab+1)+"     /     "+nama[bab].ToUpperInvariant(),emas);
            Tulis(46,43,21,rumah.jam.Count==0?"Kembali ke pintu merah":"Temukan jam     "+(bab+1-rumah.jam.Count)+" / "+(bab+1),gading);
            Garis(lebar/2-2,358,4,4,gading);
            if(tenaga<.99f) Garis(38,632,tenaga*156,3,gading);
            if(petunjuk!="")
            {
                Garis(lebar/2-174,458,348,48,new Color(0,0,0,.73f));
                Tulis(0,466,21,petunjuk,gading,false,true);
            }
            if(waktu<7 && !aktif) Tulis(0,558,31,cerita[bab],gading,true,true);
            if(aktif && bahaya>.12f) Tulis(0,604,19,"Sorot Penunggu agar ia berhenti",emas,false,true);
            if(waktu<13) Tulis(0,669,17,"WASD   Bergerak        Shift   Lari        F   Senter        E   Interaksi        Esc   Jeda",redup,false,true);
            return;
        }
        if(tahap==Tahap.Menu)
        {
            Tulis(98,88,18,"S E B U A H   K I S A H   H O R O R",emas);
            Tulis(88,108,102,"Pulang",gading,true);
            Tulis(93,226,65,"Sebelum Fajar",gading,true);
            Garis(98,350,59,2,emas);
            if(Pilih(terbuka>0?388:435,terbuka>0?"Lanjutkan bab "+(terbuka+1):"Mulai permainan")) Mulai(terbuka);
            if(terbuka>0 && Pilih(435,"Dari awal")) Mulai(0);
            if(Pilih(482,"Pengaturan")) {kembali=tahap;Ubah(Tahap.Atur);}
            if(Pilih(529,"Kredit")) {kembali=tahap;Ubah(Tahap.Kredit);}
            if(Pilih(576,"Keluar")) Application.Quit();
            Tulis(96,661,15,"HAIRIFT      /      0.1.0",redup);
            return;
        }
        Garis(0,0,lebar,720,new Color(0,0,0,.45f));
        Tulis(96,98,18,"P U L A N G    /    S E B E L U M   F A J A R",emas);
        string kepala=tahap switch {
            Tahap.Jeda=>"Jeda", Tahap.Kalah=>"Terlambat", Tahap.Atur=>"Pengaturan",
            Tahap.Kredit=>"Kredit",Tahap.Tamat=>"Fajar",_=>"Bab "+(bab+2)+"    "+nama[Mathf.Min(2,bab+1)]};
        Tulis(90,138,72,kepala,gading,true);
        switch(tahap)
        {
            case Tahap.Jeda:
                if(Pilih(300,"Lanjutkan")) Ubah(Tahap.Main);
                if(Pilih(351,"Ulangi bab")) Mulai(bab);
                if(Pilih(402,"Pengaturan")) { kembali=tahap; Ubah(Tahap.Atur); }
                if(Pilih(453,"Menu utama")) Menu();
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
                if(Pilih(555,"Kembali")) Ubah(kembali);
                break;
            default:
                string pesan=tahap==Tahap.Kalah?"Arahkan senter ke tubuh Penunggu. Mundurlah perlahan.":
                    tahap==Tahap.Tamat?"Untuk pertama kalinya sejak Ibu pergi, jam di rumah berdetak lagi.":cerita[bab+1];
                Tulis(96,293,28,pesan,gading,true);
                if(tahap!=Tahap.Tamat && Pilih(427,tahap==Tahap.Kalah?"Coba lagi":"Masuk")) Mulai(tahap==Tahap.Kalah?bab:bab+1);
                if(Pilih(487,"Menu utama")) Menu();
                break;
        }
    }
}
