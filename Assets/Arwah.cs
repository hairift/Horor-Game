using UnityEngine;
using static Denah;

// Satu kerangka gerak untuk penghuni klinik, termasuk orang yang masih bisa ditolong.
public sealed class Arwah
{
    public readonly Transform badan;
    public readonly string nama, jenis;
    public readonly float tinggi, cepat;
    public readonly Vector2Int asal;
    public readonly AudioSource suara;
    public readonly Animation gerak;
    public int nyawa=100;
    public bool ikut, aman;
    public float lumpuh, jeda, ingatan;
    public Vector2Int tujuan;
    Vector3 langkah;
    string sekarang;
    float pulih, putaran;

    public Arwah(Rumah rumah,string jenis,string nama,int x,int z,float tinggi,float cepat)
    {
        this.jenis=jenis;
        this.nama=nama;
        this.tinggi=tinggi;
        this.cepat=cepat;
        asal=tujuan=new(x,z);
        badan=new GameObject(nama).transform;
        badan.SetParent(rumah.akar.transform);
        var sosok=Object.Instantiate(Resources.Load<GameObject>(jenis),badan);
        var bagian=sosok.GetComponentsInChildren<Renderer>();
        var batas=bagian[0].bounds;
        foreach(var kulit in bagian)
        {
            kulit.sharedMaterial=rumah.Bahan(jenis+"_atlas");
            if(kulit is SkinnedMeshRenderer jaring)
            {
                jaring.updateWhenOffscreen=true;
                // Batas impor memuat seluruh ayunan serangan. Ukur tubuh pada pose awal.
                var jala=new Mesh();
                jaring.BakeMesh(jala);
                jala.RecalculateBounds();
                batas=new Bounds(jaring.transform.TransformPoint(jala.bounds.center),Vector3.zero);
                foreach(var titik in jala.vertices) batas.Encapsulate(jaring.transform.TransformPoint(titik));
                Object.Destroy(jala);
            }
            batas.Encapsulate(kulit.bounds);
        }
        sosok.transform.position-=batas.center-Vector3.up*batas.extents.y;
        badan.localScale=Vector3.one*(tinggi/batas.size.y);
        gerak=sosok.GetComponent<Animation>()??sosok.AddComponent<Animation>();
        gerak.cullingType=AnimationCullingType.AlwaysAnimate;
        foreach(var klip in Resources.LoadAll<AnimationClip>(jenis))
        {
            if(klip.name.StartsWith("__")) continue;
            string k=klip.name.ToLowerInvariant();
            string aksi=k.Contains("attack")?"serang":k.Contains("walk")?"jalan":"diam";
            gerak.AddClip(klip,aksi);
            gerak[aksi].wrapMode=WrapMode.Loop;
            Debug.Log(jenis+" "+klip.name+" "+batas.size);
        }
        suara=badan.gameObject.AddComponent<AudioSource>();
        suara.spatialBlend=1;
        suara.minDistance=2;
        suara.maxDistance=16;
        suara.pitch=jenis=="doll"?1.45f:jenis=="hooded_figure"?.72f:1;
        suara.clip=Resources.Load<AudioClip>(jenis=="dog"?"Gertak":"Raung");
        Tempat(Pusat(asal));
        Aksi("diam");
    }

    public void Tempat(Vector3 posisi) { badan.position=langkah=posisi; }
    public void Aksi(string nama,float laju=1)
    {
        gerak[nama].speed=laju;
        if(sekarang==nama) return;
        sekarang=nama;
        gerak.CrossFade(nama,.11f);
    }

    public void Jatuh(float lama)
    {
        if(lumpuh>0) return;
        putaran=badan.eulerAngles.y;
        pulih=lumpuh=lama;
        jeda=0;
        suara.Stop();
        Aksi("diam");
    }

    public void Rebah(float detik)
    {
        lumpuh=Mathf.Max(0,lumpuh-detik);
        float jatuh=Mathf.SmoothStep(0,1,Mathf.Min(pulih-lumpuh,lumpuh)*2.8f);
        badan.position=new(badan.position.x,.23f*jatuh,badan.position.z);
        badan.rotation=Quaternion.Euler(-86*jatuh,putaran,0);
    }

    public void Jalan(Denah denah,Vector3 sasaran,float jarak,bool langsung=false)
    {
        var posisi=badan.position;
        sasaran.y=0;
        if(langsung) langkah=sasaran;
        else if(Vector3.Distance(posisi,langkah)<.06f)
        {
            var sel=Sel(posisi);
            langkah=sel==Sel(sasaran)?sasaran:Pusat(denah.Berikut(sel,Sel(sasaran)));
        }
        var arah=langkah-posisi;
        if(arah.sqrMagnitude<.001f){Aksi("diam");return;}
        badan.rotation=Quaternion.LookRotation(arah);
        badan.position=Vector3.MoveTowards(posisi,langkah,jarak);
        Aksi("jalan",jenis=="dog"?2:1.45f);
    }
}
