using UnityEngine;
using System.Collections.Generic;
using static Denah;

public partial class Permainan : MonoBehaviour
{
    enum Tahap { Kesulitan, Prolog, Tas, Peta, Garasi, Menu, Main, Jeda, Kalah, Sandi, Catatan, Arsip, Radio, Serang, Tamat, Atur, Kredit }
    bool tertipu, kartu, katup;
    AudioSource suasana;
    float amanAwal;
    string peringatan;
    float kecurigaan;
    int halaman;
    Tahap tahap, kembali;
    Rumah rumah;
    CharacterController tubuh;
    Camera mata;
    Light senter;
    AudioSource musik, efek;
    AudioClip kiri, kanan, ambil, pecah, besi;
    Font judul, teks;
    Material film;
    int langkah, lempar;
    bool kunci, pintuGudang, tang, buku, rekaman, kuningan, putus, sembunyi, telepon;
    float sisaPesan, jedaSerang, jedaLempar;
    string pesan, kode;
    float arah, tunduk, tenaga, waktu, jarakLangkah, bahaya, peka, terang, volume;
    bool aktif, uji;
    Vector2Int sasaran;
    string petunjuk;
    void Start()
    {
        uji=System.Array.Exists(System.Environment.GetCommandLineArgs(),a=>a=="-ujiRumah");
        Application.runInBackground=uji;
        if(!uji) Layar(PlayerPrefs.GetInt("layarPenuh",1)==1);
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
        suasana=gameObject.AddComponent<AudioSource>();
        suasana.clip=Resources.Load<AudioClip>("Kabut");
        suasana.loop=true;
        suasana.volume=0;
        suasana.Play();
        efek=gameObject.AddComponent<AudioSource>();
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
        if(kilat && nilai!=Tahap.Main) kilat.enabled=false;
        if(senjata) senjata.gameObject.SetActive(pilihan>0 && !sembunyi && nilai==Tahap.Main);
        Cursor.lockState=nilai==Tahap.Main && !uji?CursorLockMode.Locked:CursorLockMode.None;
        Cursor.visible=nilai!=Tahap.Main && !uji;
    }

    void Menu()
    {
        if(kilat) kilat.enabled=false;
        Bersihkan();
        mata.fieldOfView=68;
        tubuh.enabled=false;
        rumah?.Hapus();
        rumah=new Rumah(true);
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
        tertipu=kartu=katup=false;
        pilihanPeta=null;
        amanAwal=tingkat==Tingkat.Mudah?35:tingkat==Tingkat.Sulit?12:22;
        ikuti=null;
        kecurigaan=0;
        peringatan="";
        halaman=0;
        tubuh.transform.position=Pusat(rumah.denah.Pintu);
        tubuh.enabled=true;
        Physics.SyncTransforms();
        tenaga=1;
        waktu=arah=tunduk=bahaya=jarakLangkah=jedaLempar=0;
        kunci=pintuGudang=tang=buku=rekaman=kuningan=putus=sembunyi=telepon=aktif=false;
        lempar=3;
        senter.enabled=true;
        petunjuk="";
        Ubah(Tahap.Prolog);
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

    void Layar(bool penuh)
    {
        Screen.SetResolution(penuh?Display.main.systemWidth:1280,penuh?Display.main.systemHeight:720,
            penuh?FullScreenMode.FullScreenWindow:FullScreenMode.Windowed);
        PlayerPrefs.SetInt("layarPenuh",penuh?1:0);
    }

    void Update()
    {
        if(!uji && Input.GetKeyDown(KeyCode.F11)) Layar(!Screen.fullScreen);
        float campuran=tahap==Tahap.Main && (Sel(transform.position).x>=10 || bahaya>.28f)?1:0;
        suasana.volume=Mathf.MoveTowards(suasana.volume,campuran*.55f,Time.deltaTime*.28f);
        musik.volume=Mathf.MoveTowards(musik.volume,.52f-campuran*.39f,Time.deltaTime*.22f);
        if(!uji && (tahap==Tahap.Prolog || tahap==Tahap.Tamat) && Input.GetKeyDown(KeyCode.Space)) { Lanjut(); return; }
        if(!uji && (tahap==Tahap.Tas || tahap==Tahap.Peta || tahap==Tahap.Garasi))
        {
            if(Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.M) || Input.GetKeyDown(KeyCode.B)) Ubah(Tahap.Main);
            return;
        }
        if(tahap==Tahap.Serang)
        {
            if(uji) return;
            jedaSerang-=Time.deltaTime;
            mata.fieldOfView=42+12*Mathf.Clamp01(jedaSerang);
            if(jedaSerang<=0) Ubah(Tahap.Kalah);
            return;
        }
        if(!uji && (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Tab) && tahap==Tahap.Catatan))
        {
            if(tahap==Tahap.Kesulitan) Ubah(Tahap.Menu);
            else if(tahap==Tahap.Arsip) Ubah(Tahap.Catatan);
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
        if(Input.GetKeyDown(KeyCode.M)) { Ubah(Tahap.Peta);return; }
        if(Input.GetKeyDown(KeyCode.B)) { Ubah(Tahap.Tas);return; }
        if(Input.GetKeyDown(KeyCode.H)) Rawat();
        for(int i=1;i<=3;i++) if(Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha0+i))) PilihAlat(i);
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
            if(lari) Pancing(Sel(transform.position),2);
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
        if(telepon && !pistol && !kunci) return "Ambil pistol di lemari paling barat.";
        if(!kunci) return telepon?"Cari kunci di kamar Ibu di barat.":"Periksa telepon di depan serambi.";
        if(!buku && !kuningan) return "Cari petunjuk peti di ruang baca sebelah timur.";
        if(!pintuGudang) return "Buka gudang di utara rumah.";
        if(!tang) return "Cari tang di sisi barat gudang.";
        if(!kuningan) return "Buka peti di sisi timur gudang.";
        if(!putus) return "Kembali ke serambi. Potong kawat pintu halaman dengan tang.";
        if(!orang.Exists(o=>o.ikut)) return "Cari tanda tanya di peta. Kawal penyintas menuju garasi.";
        if(!rekaman) return "Ambil kaset dari gudang untuk meminta bantuan udara.";
        if(!sekring) return "Cari sekring di barat laut rumah untuk mengaktifkan radio.";
        if(!listrik) return "Pasang sekring di panel timur rumah.";
        if(!siaran) return "Kirim kaset ke pos lewat radio di sisi timur rumah.";
        if(!kartu) return "Ambil kartu akses di arsip utara sayap timur.";
        if(!katup) return "Pakai kartu di panel isolasi untuk membuka kamar Nala dan Bayu.";
        if(orang.Exists(o=>!o.ikut)) return "Cari tanda tanya di peta. Temui para penyintas atau pergi ke garasi.";
        return "Lindungi penyintas sampai tiba di garasi. Pilih kendaraan di sana.";
    }

    void Perbarui(float detik,bool tekan)
    {
        waktu+=detik;
        amanAwal=Mathf.Max(0,amanAwal-detik);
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
                'W' when !kartu=>"Ambil kartu akses isolasi",
                'Z' when !katup=>"Periksa panel isolasi",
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
            if(isi=='H' && rumah.sasaran[sel].gameObject.activeSelf) petunjuk="Ambil kotak P3K";
            if(isi=='S' && !senapan) petunjuk="Ambil senapan laras ganda";
            if(isi=='X') petunjuk="Atur evakuasi di garasi";
            var korban=orang.Find(o=>!o.ikut && o.asal==sel);
            if(korban!=null) petunjuk="Tolong "+korban.nama;
            if(isi=='P' && (Jarak(transform.position,rumah.keluar)>2.08f || transform.forward.z>0)) petunjuk="";
            if(isi=='G' && Jarak(transform.position,rumah.gerbang.position)>2.1f) petunjuk="";
            if(rumah.sasaran.TryGetValue(sel,out var sasaranBenda) && Jarak(transform.position,sasaranBenda.position)>2.12f) petunjuk="";
            if(tekan && petunjuk!="")
            {
                Interaksi(isi,sel);
                petunjuk="";
            }
        }
        AturSenjata(detik);
        if(sel.x>=10) aktif=true;
        if(tahap==Tahap.Main) Ancaman(detik);
        if(pilihanPeta==sel) pilihanPeta=null;
        if(ikuti!=null && (ikuti.aman || ikuti.nyawa==0)) ikuti=null;
        TempatkanCahaya();
    }

    void Interaksi(char isi,Vector2Int sel)
    {
        efek.PlayOneShot(ambil,.65f);
        switch(isi)
        {
            case 'H':
                obat++;
                rumah.sasaran[sel].gameObject.SetActive(false);
                Pesan("P3K masuk tas. Tekan H untuk memulihkan 50 nyawa.");
                break;
            case 'S':
                senapan=true;
                rumah.sasaran[sel].gameObject.SetActive(false);
                PilihAlat(2);
                Pesan("Dua laras. Sekali tembak bisa menjatuhkan beberapa mutan di depanku.");
                break;
            case 'X':
                if(!putus || !kuningan) Pesan("Buka jalur halaman di serambi dengan tang dan kunci kuningan.");
                else Ubah(Tahap.Garasi);
                break;
            case 'W':
                kartu=true;
                rumah.sasaran[sel].gameObject.SetActive(false);
                Pesan("Daftar isolasi. Nala di kamar selatan, Bayu di utara. Cari panel pengunci.");
                break;
            case 'Z':
                if(!kartu) Pesan("Panel perlu kartu dari arsip utara sayap timur.");
                else
                {
                    katup=true;
                    foreach(var pintu in rumah.isolasi) pintu.gameObject.SetActive(false);
                    Pesan("Kedua kamar terbuka. Periksa ujung utara dan selatan sayap timur.");
                }
                break;
            case 'Y': case 'Q':
                if(!katup){Pesan("Buka pengunci di panel isolasi.");break;}
                Tolong(orang.FindIndex(o=>o.asal==sel));
                break;
            case '1':case '2':case '3':case '4':
            case 'N':case 'J':case 'I':case 'U':
                Tolong(orang.FindIndex(o=>o.asal==sel));
                break;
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
                else Pesan("Halaman terbuka. Bawa penyintas ke garasi tenggara. Tekan M untuk peta.");
                break;
            case 'F':
                telepon=aktif=true;
                Bicara(4);
                Pesan("Mira   “Mas, ambil pistol di lemari barat.”");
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

                    rumah.gerbang.gameObject.SetActive(false);
                    Pancing(sel,4);
                    Pesan("Ada orang di gudang belakang. Cari senapan di sayap timurnya.");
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
                Pesan("Mira   “Mas, pasiennya berubah. Kaset ini buktinya. Kirim ke pos tujuh belas.”");
                break;
            case 'C':
                kode="";
                Ubah(Tahap.Sandi);
                break;
            case 'k':
                if(bahaya>.45f) Pesan("Terlalu dekat. Aku harus memutus pandangannya dulu.");
                else {sembunyi=true;senter.enabled=false;rumah.penjaga.ingatan=0;}
                break;
        }
    }

    void JawabRadio(bool tiru)
    {
        siaran=!tiru;
        tertipu=tiru;
        Pancing(Sel(transform.position),9);
        Ubah(Tahap.Main);
        Pesan(tiru?"Suara tiruan memanggil kawanan. Coba lagi dengan satu ketukan.":
            "Petugas   “Bukti diterima. Helikopter menuju atap garasi.”");
    }

    void CobaKode()
    {
        kuningan=kode=="317";
        Ubah(Tahap.Main);

        Pancing(Sel(transform.position),7);
        efek.PlayOneShot(kuningan?ambil:pecah,.55f);
        Pesan(kuningan?"Kunci depan ada di tanganku. Potong kawat pintu halaman di serambi.":"Gembok berderak keras. Ia mendengarnya.");
    }

    void TempatkanCahaya()
    {
        rumah.merah.transform.position=rumah.penunggu.position+Vector3.up*1.7f-rumah.penunggu.forward*.54f;
        rumah.merah.intensity=rumah.penjaga.lumpuh>0?.1f:1.62f+.42f*Mathf.Sin(waktu*5);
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
        foreach(var musuh in kawanan)
        {
            if(musuh.tenang>0 || musuh.lumpuh>0 || musuh.memburu || amanAwal>0) continue;
            if(Jarak(musuh.badan.position,Pusat(sel))>(lama<=2?5:12)) continue;
            musuh.tujuan=sel;
            musuh.ingatan=Mathf.Min(lama,3.6f);
        }
    }
}
