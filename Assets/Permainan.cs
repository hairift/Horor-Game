using UnityEngine;
using System.Collections.Generic;
using static Denah;

public partial class Permainan : MonoBehaviour
{
    enum Tahap { Menu, Main, Jeda, Kalah, Bab, Tamat, Atur, Kredit }
    Tahap tahap, kembali;
    Rumah rumah;
    CharacterController tubuh;
    Camera mata;
    Light senter;
    AudioSource musik, efek, geram;
    AudioClip kiri, kanan, ambil, pecah, besi;
    Font judul, teks;
    Material film;
    int bab, terbuka, langkah;
    float arah, tunduk, tenaga, waktu, jarakLangkah, bunyi, bahaya, peka, terang, volume;
    bool aktif, uji;
    Vector2Int sasaran;
    string petunjuk;
    readonly string[] nama={"Ruang tunggu","Sayap biru","Kamar terakhir"};
    readonly string[] cerita={
        "Ibu menitipkan jamnya di ujung lorong. Bawa pulang.",
        "Dua jam berdetak di balik dinding biru. Salah satunya milikku.",
        "Tiga jam lagi. Setelah itu, jangan jawab jika Ibu memanggil."};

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
        geram=new GameObject("Langkah batu").AddComponent<AudioSource>();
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
        terbuka=uji?0:Mathf.Clamp(PlayerPrefs.GetInt("bab"),0,2);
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
        Cursor.lockState=nilai==Tahap.Main && !uji?CursorLockMode.Locked:CursorLockMode.None;
        Cursor.visible=nilai!=Tahap.Main && !uji;
    }

    void Menu()
    {
        tubuh.enabled=false;
        rumah?.Hapus();
        rumah=new Rumah(0);
        var dasar=Pusat(rumah.denah.Pintu);
        rumah.penunggu.position=dasar+new Vector3(.8f,0,1.52f);
        rumah.merah.transform.position=dasar+new Vector3(.32f,1.64f,2.21f);
        transform.position=dasar+new Vector3(-.55f,1.39f,-1.22f);
        transform.rotation=Quaternion.Euler(4,-1,0);
        senter.enabled=false;
        bahaya=0;
        Ubah(Tahap.Menu);
    }

    void Mulai(int nomor)
    {
        bab=nomor;
        terbuka=Mathf.Max(terbuka,bab);
        if(!uji) { PlayerPrefs.SetInt("bab",terbuka); PlayerPrefs.Save(); }
        rumah.Hapus();
        rumah=new Rumah(bab);
        tubuh.enabled=false;
        tubuh.transform.position=Pusat(rumah.denah.Pintu);
        tubuh.enabled=true;
        tenaga=1;
        waktu=arah=tunduk=bahaya=bunyi=jarakLangkah=0;
        aktif=false;
        sasaran=Sel(rumah.penunggu.position);
        senter.enabled=true;
        petunjuk="";
        Ubah(Tahap.Main);
        Pandang();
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
        if(!uji && Input.GetKeyDown(KeyCode.Escape))
        {
            if(tahap==Tahap.Main) Ubah(Tahap.Jeda);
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
        arah+=Input.GetAxisRaw("Mouse X")*peka;
        tunduk=Mathf.Clamp(tunduk-Input.GetAxisRaw("Mouse Y")*peka,-79,79);
        if(Input.GetKeyDown(KeyCode.F)) senter.enabled=!senter.enabled;
        var arahJalan=new Vector3(Input.GetAxisRaw("Horizontal"),0,Input.GetAxisRaw("Vertical"));
        Gerak(Quaternion.Euler(0,arah,0)*arahJalan.normalized,Input.GetKey(KeyCode.LeftShift),Time.deltaTime);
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
            efek.PlayOneShot(langkah++%2==0?kiri:kanan,lari?.68f:.4f);
        }
        Pandang();
    }

    static float Jarak(Vector3 a,Vector3 b) { a.y=b.y=0; return Vector3.Distance(a,b); }

    void Perbarui(float detik,bool tekan)
    {
        waktu+=detik;
        petunjuk="";
        Vector2Int? dekat=null;
        foreach(var pasangan in rumah.jam)
        {
            var benda=pasangan.Value.transform;
            var lihat=transform.position-benda.position;
            benda.rotation=Quaternion.Euler(-18,Mathf.Atan2(lihat.x,lihat.z)*Mathf.Rad2Deg+18*Mathf.Sin(waktu*1.4f),0);
            benda.position=new Vector3(benda.position.x,1.15f+.055f*Mathf.Sin(waktu*3),benda.position.z);
            if(Jarak(transform.position,benda.position)<1.95f) dekat=pasangan.Key;
        }
        if(dekat.HasValue)
        {
            petunjuk="E    Ambil jam";
            if(tekan)
            {
                Destroy(rumah.jam[dekat.Value]);
                rumah.jam.Remove(dekat.Value);
                efek.PlayOneShot(ambil);
                petunjuk="";
                aktif=true;
            }
        }
        else if(Jarak(transform.position,rumah.keluar)<1.45f)
        {
            petunjuk=rumah.jam.Count==0?"E    Buka pintu":"Masih ada jam yang tertinggal";
            if(tekan && rumah.jam.Count==0)
            {
                efek.PlayOneShot(besi);
                Ubah(bab==2?Tahap.Tamat:Tahap.Bab);
                return;
            }
        }
        if(aktif) Kejar(detik);
        TempatkanCahaya();
    }

    void TempatkanCahaya()
    {
        geram.transform.position=rumah.penunggu.position+Vector3.up;
        rumah.merah.transform.position=geram.transform.position+Vector3.up*.7f+rumah.penunggu.forward*.72f;
        rumah.merah.intensity=1.9f+.42f*Mathf.Sin(waktu*5);
    }

    void Kejar(float detik)
    {
        var hantu=rumah.penunggu;
        var selisih=hantu.position+Vector3.up*1.41f-transform.position;
        float jauh=selisih.magnitude;
        bool jelas=!Physics.Linecast(transform.position,hantu.position+Vector3.up*1.41f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore);
        bool diam=senter.enabled && jelas && jauh<10 && Vector3.Dot(transform.forward,selisih.normalized)>.91f;
        bahaya=Mathf.Clamp01(1-jauh/6);
        if(jauh<1.06f && jelas)
        {
            efek.PlayOneShot(pecah,.82f);
            Ubah(Tahap.Kalah);
            return;
        }
        var asal=Sel(hantu.position);
        var tujuan=Sel(tubuh.transform.position);
        if(asal==tujuan || (jelas && jauh<3.2f))
            sasaran=asal;
        else if(sasaran==asal || !rumah.denah.Terbuka(sasaran) || (sasaran-asal).sqrMagnitude>1)
            sasaran=rumah.denah.Berikut(asal,tujuan);
        Vector3 titik=sasaran==asal?tubuh.transform.position:Pusat(sasaran);
        titik.y=0;
        var gerak=titik-hantu.position;
        if(gerak.sqrMagnitude>.001f) hantu.rotation=Quaternion.LookRotation(gerak);
        if(diam) return;
        hantu.position=Vector3.MoveTowards(hantu.position,titik,detik*(1.52f+bab*.38f));
        bunyi-=detik;
        if(bunyi<=0) {geram.PlayOneShot(besi);bunyi=.68f-bab*.1f;}
    }
}
