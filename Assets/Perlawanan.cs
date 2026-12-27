using UnityEngine;
using System.Collections.Generic;
using static Denah;

public partial class Permainan
{
    int pilihan, obat, nyawa, penumpang, kendaraan, panel;
    readonly int[] isi=new int[4], simpan=new int[4];
    int peluru { get=>isi[1]; set=>isi[1]=value; }
    int cadangan { get=>simpan[1]; set=>simpan[1]=value; }
    float isiUlang,hentak,kebal,tandaKena;
    bool pistol,senapan,kotak,sekring,listrik,siaran,bidik;
    Transform senjata;
    readonly Transform[] alat=new Transform[4];
    Light kilat;
    AudioClip letusan,isiSenjata;
    string penyebab;
    readonly List<Arwah> kawanan=new(),orang=new();
    readonly Vector2Int garasi=new(15,1);
    int Selamat=>orang.FindAll(o=>o.aman).Count;

    void Bersihkan()
    {
        kawanan.Clear();
        orang.Clear();
        efek.Stop();
        StopCoroutine(nameof(Ketukan));
        foreach(var benda in alat) if(benda) {benda.gameObject.SetActive(false);Destroy(benda.gameObject);}
    }

    void SiapkanPerlawanan()
    {
        pistol=senapan=kotak=sekring=listrik=siaran=bidik=false;
        pilihan=panel=obat=peluru=cadangan=0;
        nyawa=100;
        isi[2]=2;
        simpan[2]=6;
        isiUlang=hentak=kebal=tandaKena=0;
        penyebab="";
        kawanan.Add(rumah.penjaga);
        void Tambah(string jenis,string nama,int x,int z,float tinggi,float laju)
            =>kawanan.Add(new Arwah(rumah,jenis,nama,x,z,tinggi,laju));
        Tambah("Pasien","Pasien 17",0,13,1.96f,2.42f);
        Tambah("dog","Pelacak",16,5,.94f,3.81f);
        Tambah("doll","Boneka jaga",9,12,1.25f,3.32f);
        Tambah("Pasien","Perayap",11,9,2.07f,2.65f);
        Tambah("dog","Pelacak",5,14,.91f,3.74f);
        Tambah("hooded_figure","Penyahut",16,13,2.2f,2.85f);
        Tambah("doll","Boneka jaga",7,7,1.16f,3.12f);
        orang.Add(new Arwah(rumah,"Mira","Mira",15,15,1.69f,2.45f));
        orang.Add(new Arwah(rumah,"Hasan","Hasan",0,11,1.82f,2.33f));
        orang.Add(new Arwah(rumah,"Sari","Sari",14,7,1.58f,2.64f));
        orang.Add(new Arwah(rumah,"Dimas","Dimas",12,13,1.76f,2.51f));
        Tambah("Pasien","Pasien 46",22,6,1.87f,2.65f);
        Tambah("hooded_figure","Penjaga arsip",27,12,2,2.45f);
        Tambah("dog","Pelacak",32,4,1.06f,3.45f);
        Tambah("Pasien","Perayap",31,15,1.82f,2.88f);
        orang.Add(new Arwah(rumah,"Nala","Nala",34,0,1.65f,2.52f));
        orang.Add(new Arwah(rumah,"Bayu","Bayu",34,15,1.79f,2.46f));
        orang.Add(new Arwah(rumah,"Tari","Tari",0,25,1.61f,2.52f));
        orang.Add(new Arwah(rumah,"Bima","Bima",9,25,1.79f,2.56f));
        orang.Add(new Arwah(rumah,"Rini","Rini",24,19,1.66f,2.54f));
        orang.Add(new Arwah(rumah,"Joko","Joko",34,25,1.76f,2.49f));
        Tambah("Pasien","Pasien 52",0,19,1.95f,2.46f);
        Tambah("dog","Pelacak",12,23,.98f,3.46f);
        Tambah("hooded_figure","Penjaga utara",24,21,2,2.54f);
        Tambah("Pasien","Perayap",30,23,1.88f,2.59f);
        AturPatroli();
        if(tingkat==Tingkat.Mudah) obat=2;
        foreach(var o in orang)
        {
            o.badan.rotation=Quaternion.Euler(0,o.nama=="Sari"?0:180,0);
            var cahaya=o.badan.gameObject.AddComponent<Light>();
            cahaya.color=new Color(.35f,1,.69f);
            cahaya.range=2.9f;
            cahaya.intensity=2;
        }
        letusan=Resources.Load<AudioClip>("Letusan");
        isiSenjata=Resources.Load<AudioClip>("Isi");
        alat[1]=rumah.BuatPistol();
        alat[2]=rumah.Senapan(Vector3.zero,0);
        alat[3]=rumah.Model("fish_knife",Vector3.zero,0,.215f,.215f,.215f,false);
        for(int i=1;i<=3;i++)
        {
            alat[i].SetParent(transform,false);
            alat[i].gameObject.SetActive(false);
        }
        if(!kilat)
        {
            kilat=new GameObject("Nyala laras").AddComponent<Light>();
            kilat.transform.SetParent(transform,false);
            kilat.range=5.5f;
            kilat.color=new Color(1,.61f,.28f);
        }
        kilat.enabled=false;
        PilihAlat(3);
    }

    void Bicara(int indeks)
    {
        efek.PlayOneShot(Resources.Load<AudioClip>("Suara"+indeks));
    }

    void Tolong(int indeks)
    {
        var o=orang[indeks];
        o.ikut=aktif=true;
        Bicara(indeks<4?indeks:indeks+2);
        o.salam=1.35f;
        Pesan(o.nama+"   "+(indeks switch {
            0=>"“Mas, ini aku. Mira.”",
            1=>"“Kunci itu ada di peti. Tolong, bawa aku ke garasi.”",
            2=>"“Aku takut. Dia masih di balik pintu.”",
            4=>"“Kita ke garasi, ya? Tolong jagain aku.”",
            6=>"“Aku Tari. Kita keluar lewat mana?”",
            7=>"“Namaku Bima. Ayo, kita lewat sini.”",
            8=>"“Lampunya mati lagi. Arif, tunggu aku!”",
            9=>"“Aku dengar suara mesin. Itu mobil kita, kan?”",
            5=>"“Lewat sini, Rif. Aku tahu jalan ke garasi.”",
            _=>"“Kau dengar itu? Cepat, kita harus pergi.”"}));
    }

    void Rawat()
    {
        if(obat<1 || nyawa==100){Pesan(obat<1?"Tas kosong. Cari P3K di klinik.":"Nyawamu masih penuh.");return;}
        obat--;
        nyawa=Mathf.Min(100,nyawa+50);
        efek.PlayOneShot(ambil);
        Pesan("Luka sudah dibalut.");
    }

    void PilihAlat(int nomor)
    {
        if(nomor==1 && !pistol || nomor==2 && !senapan || pilihan==nomor) return;
        if(senjata) senjata.gameObject.SetActive(false);
        pilihan=nomor;
        senjata=alat[nomor];
        isiUlang=hentak=0;
        kilat.enabled=false;
        efek.PlayOneShot(isiSenjata,.42f);
    }

    void AmbilPistol()
    {
        pistol=true;
        peluru=4;
        cadangan+=tingkat==Tingkat.Mudah?8:tingkat==Tingkat.Sulit?2:4;
        PilihAlat(1);
        Pesan("Ayah menulis di gagang pistol. “Mereka cuma pingsan. Jangan tunggu mereka bangun.”");
    }

    int Kapasitas=>pilihan==1?4:2;
    void IsiUlang()
    {
        if(pilihan==3 || isiUlang>0 || isi[pilihan]==Kapasitas || simpan[pilihan]==0 || hentak>.1f) return;
        isiUlang=1.53f;
        efek.PlayOneShot(isiSenjata,.7f);
    }

    void Tembak()
    {
        if(isiUlang>0 || hentak>0 || sembunyi || tahap!=Tahap.Main) return;
        bool tusuk=pilihan==3;
        if(!tusuk && isi[pilihan]==0)
        {
            efek.PlayOneShot(ambil,.43f);
            Pesan(simpan[pilihan]>0?"Tekan R untuk mengisi senjata.":"Tekan 3 untuk mengambil pisau.");
            return;
        }
        if(!tusuk) isi[pilihan]--;
        hentak=pilihan==2?.78f:.36f;
        efek.PlayOneShot(tusuk?besi:letusan,tusuk?.44f:.86f);
        aktif=true;
        if(!tusuk) Pancing(Sel(transform.position),8);
        // Setiap butir berhenti di tubuh atau tembok pertama.
        for(int i=0;i<(pilihan==2?11:1);i++)
        {
            var arahPeluru=Quaternion.Euler(i==0?0:Mathf.Sin(i*2.4f)*5,i==0?0:Mathf.Cos(i*2.4f)*10,0)*Vector3.forward;
            var sinar=new Ray(transform.position,transform.TransformDirection(arahPeluru));
            float batas=tusuk?1.83f:pilihan==2?10:24;
            if(Physics.Raycast(sinar,out var tabrak,batas)) batas=tabrak.distance;
            Arwah sasaran=null;
            foreach(var m in kawanan)
            {
                if(m.lumpuh>0) continue;
                var kotakTubuh=new Bounds(m.badan.position+Vector3.up*m.tinggi*.5f,new Vector3(.86f,m.tinggi,.86f));
                if(kotakTubuh.IntersectRay(sinar,out float jarak) && jarak<batas)
                {
                    batas=jarak;
                    sasaran=m;
                }
            }
            if(sasaran==null) continue;
            tandaKena=.21f;
            sasaran.Jatuh(tusuk?14:pilihan==2?35:24);
        }
    }

    float SisaHentak=>hentak/(pilihan==2?.78f:.36f);
    void AturSenjata(float detik)
    {
        kebal-=detik;
        hentak=Mathf.Max(0,hentak-detik);
        tandaKena-=detik;
        if(isiUlang>0)
        {
            isiUlang-=detik;
            if(isiUlang<=0)
            {
                int jumlah=Mathf.Min(Kapasitas-isi[pilihan],simpan[pilihan]);
                isi[pilihan]+=jumlah;
                simpan[pilihan]-=jumlah;
            }
        }
        senjata.gameObject.SetActive(!sembunyi && tahap==Tahap.Main);
        kilat.enabled=pilihan!=3 && SisaHentak>.8f;
        kilat.intensity=5;
        float turun=isiUlang>0?Mathf.Sin(isiUlang/1.53f*Mathf.PI):0;
        float mundur=Mathf.Pow(SisaHentak,4);
        float goyang=.004f*Mathf.Sin(waktu*2)+.006f*Mathf.Sin(jarakLangkah*4);
        bool angkat=bidik && !sembunyi && isiUlang<=0 && pilihan!=3;
        mata.fieldOfView=Mathf.MoveTowards(mata.fieldOfView,angkat?53:68,detik*110);
        var posisi=angkat?new Vector3(0,-.062f,.325f):new Vector3(.158f,-.129f,.32f);
        posisi.y+=goyang-turun*.14f;
        posisi.z-=mundur*.046f;
        senjata.localPosition=posisi;
        senjata.localRotation=Quaternion.Euler(-mundur*14+turun*25,angkat?0:-7,-turun*34);
        if(pilihan==3)
        {
            senjata.localPosition+=new Vector3(.056f,-.048f,.048f)+new Vector3(-.14f,.08f,.18f)*Mathf.Sin(SisaHentak*Mathf.PI);
            senjata.localRotation=Quaternion.Euler(0,-28,45-65*SisaHentak);
        }
        kilat.transform.localPosition=posisi+Vector3.forward*(pilihan==1?.13f:.54f);
    }
}
