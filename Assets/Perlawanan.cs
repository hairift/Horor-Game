using UnityEngine;
using static Denah;

public partial class Permainan
{
    const int Kapasitas=4;
    int peluru, cadangan, luka;
    float isiUlang, hentak, lumpuh, kebal, tandaKena;
    bool pistol, kotak, sekring, listrik, siaran, bidik;
    Transform senjata;
    Light kilat;
    AudioClip letusan, isiSenjata;
    Arwah gema, pendobrak;
    string penyebab;

    void Bersihkan()
    {
        gema?.Hapus();
        pendobrak?.Hapus();
        gema=pendobrak=null;
        if(senjata) {senjata.gameObject.SetActive(false);Destroy(senjata.gameObject);}
    }

    void SiapkanPerlawanan()
    {
        pistol=kotak=sekring=listrik=siaran=bidik=false;
        peluru=cadangan=luka=0;
        isiUlang=hentak=lumpuh=kebal=tandaKena=0;
        penyebab="";
        gema=new Arwah(rumah,true,ambil);
        pendobrak=new Arwah(rumah,false,kiri);
        letusan=Resources.Load<AudioClip>("Letusan");
        isiSenjata=Resources.Load<AudioClip>("Isi");
        senjata=rumah.BuatPistol();
        senjata.SetParent(transform,false);
        kilat=senjata.gameObject.AddComponent<Light>();
        kilat.range=5.5f;
        kilat.color=new Color(1,.61f,.28f);
        kilat.enabled=false;
        senjata.gameObject.SetActive(false);
    }

    void AmbilPistol()
    {
        pistol=true;
        peluru=Kapasitas;
        cadangan+=4;
        efek.PlayOneShot(isiSenjata,.56f);
        Pesan("Ayah menulis di gagang pistol. “Mereka cuma pingsan. Jangan tunggu mereka bangun.”");
    }

    void IsiUlang()
    {
        if(!pistol || isiUlang>0 || peluru==Kapasitas || cadangan==0 || hentak>.1f) return;
        isiUlang=1.53f;
        efek.PlayOneShot(isiSenjata,.7f);
    }

    // Uji irisan sinar kamera dengan tubuh. Jarak dibatasi oleh penghalang terdekat.
    void Tembak()
    {
        if(!pistol || isiUlang>0 || hentak>0 || sembunyi || tahap!=Tahap.Main) return;
        if(peluru==0)
        {
            efek.PlayOneShot(ambil,.43f);
            Pesan(cadangan>0?"Tekan R untuk mengisi pistol.":"Peluru habis. Cari perlindungan.");
            return;
        }
        peluru--;
        hentak=.36f;
        efek.PlayOneShot(letusan,.78f);
        var sinar=new Ray(transform.position,transform.forward);
        float batas=Physics.Raycast(sinar,out var tabrak,24)?tabrak.distance:24;
        Transform sasaran=null;
        void Periksa(Transform calon,float tinggi,float lebar)
        {
            var kotakTubuh=new Bounds(calon.position+Vector3.up*1.11f,new Vector3(lebar,tinggi,lebar));
            if(kotakTubuh.IntersectRay(sinar,out float jarak) && jarak<batas)
            {
                batas=jarak;
                sasaran=calon;
            }
        }
        if(lumpuh<=0) Periksa(rumah.penunggu,2.12f,.97f);
        if(gema.Bangun) Periksa(gema.badan,1.73f,1.02f);
        if(pendobrak.Bangun) Periksa(pendobrak.badan,2.12f,1.1f);
        aktif=true;
        Pancing(Sel(transform.position),8);
        if(!sasaran) return;
        tandaKena=.21f;
        if(sasaran==rumah.penunggu)
        {
            lumpuh=7;
            rumah.Animasi("Hit");
            geram.Stop();
        }
        else if(sasaran==gema.badan) gema.Lumpuh();
        else pendobrak.Lumpuh();
    }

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
                int jumlah=Mathf.Min(Kapasitas-peluru,cadangan);
                peluru+=jumlah;
                cadangan-=jumlah;
            }
        }
        senjata.gameObject.SetActive(pistol && !sembunyi && tahap==Tahap.Main);
        if(!pistol) return;
        kilat.enabled=hentak>.28f && isiUlang<=0;
        kilat.intensity=5;
        float turun=isiUlang>0?Mathf.Sin(isiUlang/1.53f*Mathf.PI):0;
        float mundur=Mathf.Pow(hentak/.36f,4);
        float goyang=.004f*Mathf.Sin(waktu*2)+.006f*Mathf.Sin(jarakLangkah*4);
        bool angkat=bidik && !sembunyi && isiUlang<=0;
        mata.fieldOfView=Mathf.MoveTowards(mata.fieldOfView,angkat?53:68,detik*110);
        var posisi=angkat?new Vector3(0,-.062f,.325f):new Vector3(.158f,-.129f,.32f);
        posisi.y+=goyang-turun*.14f;
        posisi.z-=mundur*.046f;
        senjata.localPosition=posisi;
        senjata.localRotation=Quaternion.Euler(-mundur*14+turun*25,angkat?0:-7,-turun*34);
    }

    void Ancaman(float detik)
    {
        if(lumpuh>0)
        {
            lumpuh-=detik;
            bahaya=0;
            float jatuh=Mathf.SmoothStep(0,1,Mathf.Min(7-lumpuh,lumpuh)*2);
            var posisi=rumah.penunggu.position;
            posisi.y=.31f*jatuh;
            rumah.penunggu.position=posisi;
            rumah.penunggu.rotation=Quaternion.Euler(-86*jatuh,rumah.penunggu.eulerAngles.y,0);
            if(lumpuh<=0)
            {
                rumah.Animasi("Idle");
                titikBerikut=rumah.penunggu.position;
                efek.PlayOneShot(besi,.42f);
            }
        }
        else Kejar(detik);
        if(tahap!=Tahap.Main) return;
        void Dekat(Arwah makhluk)
        {
            bool serang=makhluk.Bergerak(detik,transform.position,senter.enabled,sembunyi);
            if(makhluk.Bangun && !sembunyi) bahaya=Mathf.Max(bahaya,Mathf.Clamp01(1-Jarak(transform.position,makhluk.badan.position)/7));
            if(!serang || kebal>0 || tahap!=Tahap.Main) return;
            efek.PlayOneShot(pecah,.58f);
            luka++;
            kebal=2.1f;
            tenaga=Mathf.Max(.38f,tenaga);
            if(luka>=2)
            {
                penyebab=makhluk.nama;
                transform.LookAt(makhluk.badan.position+Vector3.up*1.43f);
                jedaSerang=.86f;
                Ubah(Tahap.Serang);
            }
            else Pesan(makhluk.nama+" melukaiku. Satu serangan lagi dan aku tak akan sampai ke pintu.");
        }
        Dekat(gema);
        Dekat(pendobrak);
        if(kebal>0) bahaya=Mathf.Max(bahaya,kebal*.46f);
    }
}
