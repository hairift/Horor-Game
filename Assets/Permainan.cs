using UnityEngine;
using System.Collections.Generic;
using static Denah;

public partial class Permainan : MonoBehaviour
{
    enum Tahap { Menu, Main, Jeda, Kalah, Sandi, Catatan, Arsip, Radio, Serang, Tamat, Atur, Kredit }
    bool tertipu;
    int halaman;
    Tahap tahap, kembali;
    Rumah rumah;
    CharacterController tubuh;
    Camera mata;
    Light senter;
    AudioSource musik, efek, geram;
    AudioClip kiri, kanan, ambil, pecah, besi;
    Font judul, teks;
    Material film;
    int langkah, patroli, lempar;
    bool kunci, pintuGudang, tang, buku, rekaman, kuningan, putus, sembunyi, telepon;
    float sisaPesan, ingatan, tunggu, jedaSerang, jedaLempar;
    string pesan, kode;
    Vector2Int tujuan;
    Vector3 titikBerikut;
    readonly Vector2Int[] lintasan={new(6,3),new(4,1),new(0,1),new(0,5),new(6,5)};
    float arah, tunduk, tenaga, waktu, jarakLangkah, bunyi, bahaya, peka, terang, volume;
    bool aktif, uji;
    Vector2Int sasaran;
    string petunjuk;
    void Start()
    {
        uji=System.Array.Exists(System.Environment.GetCommandLineArgs(),a=>a=="-ujiRumah");
        Application.runInBackground=uji;
        QualitySettings.vSyncCount=0;
        QualitySettings.pixelLightCount=5;
        Application.targetFrameRate=60;
        RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight=new Color(.21f,.255f,.3f);
        RenderSettings.fog=true;
        RenderSettings.fogColor=new Color(.034f,.058f,.069f);
        RenderSettings.fogDensity=.079f;
        mata=gameObject.AddComponent<Camera>();
        mata.clearFlags=CameraClearFlags.SolidColor;
        mata.backgroundColor=RenderSettings.fogColor;
        mata.nearClipPlane=.045f;
        mata.farClipPlane=36;
        mata.fieldOfView=68;
        gameObject.AddComponent<AudioListener>();
        film=new Material(Resources.Load<Shader>("Film"));
        senter=new GameObject("Senter").AddComponent<Light>();
        senter.transform.SetParent(transform,false);
        senter.type=LightType.Spot;
        senter.spotAngle=62;
        senter.range=16;
        senter.intensity=1.65f;
        senter.shadows=LightShadows.Hard;
        senter.color=new Color(1,.94f,.79f);
        tubuh=new GameObject("Pemain").AddComponent<CharacterController>();
        tubuh.height=1.76f;
        tubuh.center=Vector3.up*.9f;
        tubuh.radius=.29f;
        tubuh.stepOffset=.15f;
        musik=gameObject.AddComponent<AudioSource>();
        musik.loop=true;
        musik.clip=Resources.Load<AudioClip>("Malam");
        musik.volume=.52f;
        musik.Play();
        efek=gameObject.AddComponent<AudioSource>();
        geram=new GameObject("Langkah Penyahut").AddComponent<AudioSource>();
        geram.spatialBlend=1;
        geram.minDistance=3;
        geram.pitch=.56f;
        kiri=Resources.Load<AudioClip>("Kiri");
        kanan=Resources.Load<AudioClip>("Kanan");
        ambil=Resources.Load<AudioClip>("Ambil");
        pecah=Resources.Load<AudioClip>("Pecah");
        besi=Resources.Load<AudioClip>("Besi");
        judul=Resources.Load<Font>("Judul");
        teks=Resources.Load<Font>("Teks");
        peka=PlayerPrefs.GetFloat("peka",2);
        terang=PlayerPrefs.GetFloat("terang",1.13f);
        volume=PlayerPrefs.GetFloat("volume",.75f);
        AudioListener.volume=volume;
        Menu();
        if(uji) StartCoroutine(Pemeriksaan());
    }

    void OnRenderImage(RenderTexture asal,RenderTexture tujuan)
    {
        film.SetFloat("_Bahaya",bahaya);
        film.SetFloat("_Terang",terang);
        film.SetFloat("_Menu",tahap==Tahap.Main?0:1);
        Graphics.Blit(asal,tujuan,film);
    }

    void Ubah(Tahap nilai)
    {
        tahap=nilai;
        if(senjata) senjata.gameObject.SetActive(pistol && !sembunyi && nilai==Tahap.Main);
        Cursor.lockState=nilai==Tahap.Main && !uji?CursorLockMode.Locked:CursorLockMode.None;
        Cursor.visible=nilai!=Tahap.Main && !uji;
    }

    void Menu()
    {
        Bersihkan();
        mata.fieldOfView=68;
        tubuh.enabled=false;
        rumah?.Hapus();
        rumah=new Rumah();
        var dasar=Pusat(rumah.denah.Pintu);
        rumah.penunggu.position=dasar+new Vector3(.54f,0,.67f);
        rumah.penunggu.rotation=Quaternion.Euler(0,204,0);
        rumah.merah.transform.position=dasar+new Vector3(.82f,1.74f,1.07f);
        transform.position=dasar+new Vector3(-.55f,1.37f,-1.23f);
        transform.rotation=Quaternion.Euler(4,-1,0);
        senter.enabled=false;
        bahaya=0;
        Ubah(Tahap.Menu);
    }

    void Mulai()
    {
        Bersihkan();
        mata.fieldOfView=68;
        StopCoroutine(nameof(Ketukan));
        tubuh.enabled=false;
        rumah.Hapus();
        rumah=new Rumah();
        SiapkanPerlawanan();
        tertipu=false;
        halaman=0;
        tubuh.transform.position=Pusat(rumah.denah.Pintu);
        tubuh.enabled=true;
        Physics.SyncTransforms();
        tenaga=1;
        waktu=arah=tunduk=bahaya=bunyi=jarakLangkah=ingatan=tunggu=jedaLempar=0;
        kunci=pintuGudang=tang=buku=rekaman=kuningan=putus=sembunyi=telepon=aktif=false;
        lempar=3;
        patroli=0;
        tujuan=lintasan[0];
        titikBerikut=rumah.penunggu.position;
        senter.enabled=true;
        petunjuk="";
        Ubah(Tahap.Main);
        Pandang();
        Pesan("Tujuh tahun nomor ini mati. Tadi malam Mira menelepon dari sini.");
        TempatkanCahaya();
    }

    void Pandang()
    {
        transform.SetPositionAndRotation(tubuh.transform.position+Vector3.up*(1.57f+.026f*Mathf.Sin(jarakLangkah*4)),Quaternion.Euler(tunduk,arah,0));
        // Kurangi pantulan berlebih ketika berhadapan dengan benda dekat.
        float jarak=Physics.Raycast(transform.position,transform.forward,out var kena,5)?kena.distance:5;
        senter.intensity=Mathf.Lerp(.48f,2.05f,Mathf.InverseLerp(1,5,jarak));
    }

    void Update()
    {
        if(tahap==Tahap.Serang)
        {
            jedaSerang-=Time.deltaTime;
            if(jedaSerang<=0) Ubah(Tahap.Kalah);
            return;
        }
        if(!uji && (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Tab) && tahap==Tahap.Catatan))
        {
            if(tahap==Tahap.Arsip) Ubah(Tahap.Catatan);
            else if(tahap==Tahap.Sandi || tahap==Tahap.Catatan || tahap==Tahap.Radio) Ubah(Tahap.Main);
            else if(tahap==Tahap.Main) Ubah(Tahap.Jeda);
            else if(tahap==Tahap.Jeda) Ubah(Tahap.Main);
            else if(tahap==Tahap.Atur || tahap==Tahap.Kredit) Ubah(kembali);
            return;
        }
        if(tahap==Tahap.Menu)
        {
            transform.rotation=Quaternion.Euler(4+.48f*Mathf.Sin(Time.time*.41f),-1+1.45f*Mathf.Sin(Time.time*.23f),0);
            rumah.merah.intensity=2.2f+.55f*Mathf.Sin(Time.time*2.2f);
        }
        if(tahap!=Tahap.Main || uji) return;
        if(Input.GetKeyDown(KeyCode.Tab)) { Ubah(Tahap.Catatan); return; }
        if(sembunyi) { Perbarui(Time.deltaTime,Input.GetKeyDown(KeyCode.E)); return; }
        if(Input.GetKeyDown(KeyCode.Q)) Lempar();
        arah+=Input.GetAxisRaw("Mouse X")*peka;
        tunduk=Mathf.Clamp(tunduk-Input.GetAxisRaw("Mouse Y")*peka,-79,79);
        if(Input.GetKeyDown(KeyCode.F)) senter.enabled=!senter.enabled;
        var arahJalan=new Vector3(Input.GetAxisRaw("Horizontal"),0,Input.GetAxisRaw("Vertical"));
        Gerak(Quaternion.Euler(0,arah,0)*arahJalan.normalized,Input.GetKey(KeyCode.LeftShift),Time.deltaTime);
        bidik=Input.GetMouseButton(1);
        if(Input.GetKeyDown(KeyCode.R)) IsiUlang();
        if(Input.GetMouseButtonDown(0)) Tembak();
        Perbarui(Time.deltaTime,Input.GetKeyDown(KeyCode.E));
    }

    void Gerak(Vector3 vektor,bool cepat,float detik)
    {
        bool lari=cepat && tenaga>0 && vektor.sqrMagnitude>.1f;
        tenaga=Mathf.Clamp01(tenaga+detik*(lari?-.235f:cepat?0:.16f));
        var lama=tubuh.transform.position;
        tubuh.Move((vektor*(lari?4.65f:2.72f)-Vector3.up*3)*detik);
        jarakLangkah+=Vector3.Distance(lama,tubuh.transform.position);
        if(jarakLangkah>.8f)
        {
            jarakLangkah-=.8f;
            if(lari && Jarak(transform.position,rumah.penunggu.position)<12) Pancing(Sel(transform.position),3);
            else if(lari && Jarak(transform.position,pendobrak.badan.position)<14) pendobrak.Dengar(Sel(transform.position),4);
            efek.PlayOneShot(langkah++%2==0?kiri:kanan,lari?.68f:.4f);
        }
        Pandang();
    }

    static float Jarak(Vector3 a,Vector3 b) { a.y=b.y=0; return Vector3.Distance(a,b); }

    void Pesan(string isi)
    {
        pesan=isi;
        sisaPesan=6;
    }

    System.Collections.IEnumerator Ketukan()
    {
        for(int i=0;i<6;i++)
        {
            efek.PlayOneShot(besi,.7f);
            yield return new WaitForSeconds(i==2?1.14f:.31f);
        }
    }

    string Tugas()
    {
        if(!kunci) return telepon?"Cari kunci di kamar Ibu di barat.":"Periksa telepon di depan serambi.";
        if(!buku && !kuningan) return "Cari petunjuk peti di ruang baca sebelah timur.";
        if(!pintuGudang) return "Buka gudang di utara rumah.";
        if(!tang) return "Cari tang di sisi barat gudang.";
        if(!kuningan) return "Buka peti di sisi timur gudang.";
        if(rekaman && !siaran && !putus)
            return !sekring?"Cari sekring di kotak alat barat laut, atau kembali ke pintu depan.":
                !listrik?"Pasang sekring di ujung timur laut, atau langsung pulang.":"Kirim rekaman di radio sayap timur, atau langsung pulang.";
        return putus?"Buka pintu depan.":"Potong kawat di pintu depan. Kembali ke selatan.";
    }

    void Perbarui(float detik,bool tekan)
    {
        waktu+=detik;
        sisaPesan-=detik;
        jedaLempar-=detik;
        petunjuk="";
        var sel=Sel(tubuh.transform.position);
        char isi=rumah.denah.Isi(sel);
        if(sembunyi)
        {
            petunjuk="Keluar dari lemari";
            if(tekan){sembunyi=false;senter.enabled=true;}
        }
        else
        {
            petunjuk=isi switch {
                'L' when !pistol=>"Ambil pistol dari lemari Ayah",
                'M' when !sekring=>"Periksa kotak alat",
                'D' when !listrik=>"Periksa panel listrik",
                'V' when !siaran=>"Gunakan radio darurat",
                'A' when !kotak=>"Ambil empat peluru",
                'P'=>putus?"Gunakan kunci pintu depan":"Periksa kawat pintu",
                'F'=>"Angkat telepon",'K' when !kunci=>"Ambil kunci gudang",
                'B'=>"Baca buku Ibu",'G' when !pintuGudang=>"Buka gudang",
                'T' when !tang=>"Ambil tang",'C' when !kuningan=>"Periksa peti",
                'R' when !rekaman=>"Ambil rekaman Mira",'k'=>"Bersembunyi di lemari",_=>""};
            if(isi=='P' && Jarak(transform.position,rumah.keluar)>1.58f) petunjuk="";
            if(isi=='G' && Jarak(transform.position,rumah.gerbang.position)>2.1f) petunjuk="";
            if(rumah.sasaran.TryGetValue(sel,out var sasaranBenda) && Jarak(transform.position,sasaranBenda.position)>2.12f) petunjuk="";
            if(tekan && petunjuk!="")
            {
                Interaksi(isi,sel);
                petunjuk="";
            }
        }
        AturSenjata(detik);
        if(aktif && tahap==Tahap.Main) Ancaman(detik);
        TempatkanCahaya();
    }

    void Interaksi(char isi,Vector2Int sel)
    {
        efek.PlayOneShot(ambil,.65f);
        switch(isi)
        {
            case 'L':
                AmbilPistol();
                break;
            case 'M':
                sekring=true;
                Pesan("Sekring dan catatan Ayah. “Panel di ujung timur laut menghidupkan radio pos jaga.”");
                break;
            case 'A':
                kotak=true;
                cadangan+=4;
                rumah.sasaran[sel].gameObject.SetActive(false);
                Pesan("Empat peluru cadangan. Kotak ini berstempel pos jaga Ayah.");
                break;
            case 'D':
                if(!sekring) Pesan("Sekringnya hilang. Dulu Ayah menyimpan yang cadangan di kotak alat barat laut.");
                else
                {
                    listrik=true;
                    Pancing(sel,5);
                    Pesan("Lampu radio di selatan menyala. Terdengar panggilan dari pos jaga.");
                }
                break;
            case 'V':
                if(!listrik) Pesan("Tak ada arus. Periksa panel di utara ruangan ini.");
                else if(!rekaman) Pesan("Petugas   “Ini pos tujuh belas. Kirim suara peneleponnya supaya bisa kami lacak.”");
                else
                {
                    Ubah(Tahap.Radio);
                    efek.PlayOneShot(besi);
                }
                break;
            case 'P':
                if(!putus && !tang) Pesan("Kawat melilit gagang pintu. Aku butuh tang dari gudang.");
                else if(!putus)
                {
                    putus=true;
                    rumah.kawat.SetActive(false);
                    efek.PlayOneShot(pecah,.5f);
                    Pancing(sel,10);
                    Pesan("Kawat putus. Sekarang kuncinya.");
                }
                else if(!kuningan) Pesan("Masih terkunci. Kunci kuningan disimpan di peti gudang.");
                else { Ubah(Tahap.Tamat); efek.PlayOneShot(besi); }
                break;
            case 'F':
                telepon=aktif=true;
                Pesan("Mira   “Mas, ambil pistol di lemari barat. Kunci gudang ada di kamar Ibu.”");
                break;
            case 'K':
                kunci=aktif=true;
                rumah.sasaran[sel].gameObject.SetActive(false);
                StartCoroutine(nameof(Ketukan));
                Pesan("Tiga ketukan dibalas tiga. Mira selalu menjawab sekali.");
                break;
            case 'B':
                buku=true;
                Ubah(Tahap.Catatan);
                break;
            case 'G':
                if(!kunci) Pesan("Terkunci. Ada tulisan kecil di kusen. Kunci cadangan di kamar Ibu.");
                else
                {
                    pintuGudang=true;
                    gema.Muncul(new Vector2Int(9,1));
                    rumah.gerbang.gameObject.SetActive(false);
                    Pancing(sel,4);
                    Pesan("Ada cahaya biru di sayap timur. Gema mengikuti senter. Matikan dengan F.");
                }
                break;
            case 'T':
                tang=true;
                rumah.sasaran[sel].gameObject.SetActive(false);
                Pesan("Tang ini cukup kuat untuk memutus kawat di pintu depan.");
                break;
            case 'R':
                rekaman=true;
                rumah.sasaran[sel].gameObject.SetActive(false);
                Pesan("Mira   “Mas, aku sudah di luar waktu itu. Kirim kaset ini ke pos jaga.”");
                break;
            case 'C':
                kode="";
                Ubah(Tahap.Sandi);
                break;
            case 'k':
                if(bahaya>.45f) Pesan("Terlalu dekat. Aku harus memutus pandangannya dulu.");
                else {sembunyi=true;senter.enabled=false;ingatan=0;tujuan=lintasan[patroli];}
                break;
        }
    }

    void JawabRadio(bool tiru)
    {
        siaran=true;
        tertipu=tiru;
        Pancing(Sel(transform.position),9);
        Ubah(Tahap.Main);
        Pesan(tiru?"Mira   “Aku dengar tiga. Kita bisa pulang sekarang, Mas.”":
            "Petugas   “Arif, adikmu ada di sini. Jangan masuk mobil. Keluar lewat pintu depan!”");
    }

    void CobaKode()
    {
        kuningan=kode=="317";
        Ubah(Tahap.Main);
        if(kuningan) pendobrak.Muncul(new Vector2Int(0,5));
        Pancing(Sel(transform.position),7);
        efek.PlayOneShot(kuningan?ambil:pecah,.55f);
        Pesan(kuningan?"Kunci depan ada di tanganku. Pendobrak mendengar gembok. Hindari terjangannya.":"Gembok berderak keras. Ia mendengarnya.");
    }

    void TempatkanCahaya()
    {
        geram.transform.position=rumah.penunggu.position+Vector3.up;
        rumah.merah.transform.position=geram.transform.position+Vector3.up*.7f-rumah.penunggu.forward*.54f;
        rumah.merah.intensity=lumpuh>0?.1f:1.62f+.42f*Mathf.Sin(waktu*5);
    }

    void Lempar()
    {
        if(lempar==0 || jedaLempar>0) return;
        Vector3 arahLempar=Quaternion.Euler(0,arah,0)*Vector3.forward;
        float jauh=Physics.Raycast(transform.position,arahLempar,out var kena,14)?kena.distance-.34f:14;
        var sel=Sel(transform.position+arahLempar*jauh);
        if(!rumah.denah.Terbuka(sel) || jauh<3) {Pesan("Bidik lorong yang lebih panjang.");return;}
        lempar--;
        jedaLempar=2;
        AudioSource.PlayClipAtPoint(pecah,Pusat(sel)+Vector3.up,1);
        Pancing(sel,7);
        Pesan("Botol pecah. Sisa botol "+lempar+".");
    }

    void Pancing(Vector2Int sel,float lama)
    {
        if(!aktif) return;
        pendobrak.Dengar(sel,lama);
        tujuan=sel;
        ingatan=lama;
        tunggu=0;
    }

    void Kejar(float detik)
    {
        var hantu=rumah.penunggu;
        var jarak=Jarak(hantu.position,transform.position);
        var pemain=Sel(transform.position);
        var asal=Sel(hantu.position);
        bool terlihat=!sembunyi && jarak<(senter.enabled?12:5) &&
            !Physics.Linecast(transform.position,hantu.position+Vector3.up*1.35f);
        bahaya=sembunyi?0:Mathf.Clamp01(1-jarak/8);
        if(terlihat && jarak<1.12f)
        {
            penyebab="Penyahut";
            efek.PlayOneShot(pecah,.63f);
            rumah.Animasi("ChargeAttack");
            transform.LookAt(hantu.position+Vector3.up*1.66f);
            jedaSerang=.86f;
            Ubah(Tahap.Serang);
            return;
        }
        ingatan-=detik;
        if(terlihat) Pancing(pemain,4);
        if(ingatan<=0) tujuan=lintasan[patroli];
        if(!pintuGudang && tujuan.y>5) tujuan=rumah.gudang;
        if(asal==tujuan && !terlihat && Jarak(hantu.position,Pusat(tujuan))<.32f)
        {
            rumah.Animasi("Idle");
            tunggu+=detik;
            if(tunggu>1.2f){tunggu=ingatan=0;patroli=(patroli+1)%lintasan.Length;}
            return;
        }
        if(terlihat && jarak<3.6f) titikBerikut=tubuh.transform.position;
        else if(Jarak(hantu.position,titikBerikut)<.12f || (Sel(titikBerikut)==asal && Jarak(titikBerikut,Pusat(asal))>.01f))
            titikBerikut=Pusat(rumah.denah.Berikut(asal,tujuan));
        titikBerikut.y=0;
        var gerak=titikBerikut-hantu.position;
        if(gerak.sqrMagnitude>.001f) hantu.rotation=Quaternion.LookRotation(gerak);
        bool lari=ingatan>0;
        rumah.Animasi(lari?"Run":"Walk");
        hantu.position=Vector3.MoveTowards(hantu.position,titikBerikut,detik*(lari?3.32f:1.42f));
        bunyi-=detik;
        if(bunyi<=0) {geram.PlayOneShot(besi);bunyi=lari?.33f:.69f;}
    }
}
