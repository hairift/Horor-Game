using UnityEngine;
using System.Collections.Generic;
using static Denah;

// Gema mengikuti cahaya. Pendobrak bergerak ke sumber suara, lalu menerjang.
public sealed class Arwah
{
    public readonly Transform badan;
    public readonly bool gema;
    public readonly string nama;
    public float pingsan;
    public bool Bangun => badan.gameObject.activeSelf && pingsan<=0;
    readonly Denah denah;
    readonly Transform sosok;
    readonly Material bahan;
    readonly Light cahaya;
    readonly AudioSource napas;
    readonly Dictionary<string,Transform> tulang=new();
    readonly Dictionary<Transform,Quaternion> semula=new();
    readonly Vector2Int[] rute;
    Vector2Int incaran;
    Vector3 langkah, arahTerjang;
    float fase, ingat, ancang, terjang, pulih, jedaSuara, serangan;
    int indeks;

    public Arwah(Rumah rumah,bool melayang,AudioClip suara)
    {
        gema=melayang;
        nama=gema?"Gema":"Pendobrak";
        denah=rumah.denah;
        rute=gema?new Vector2Int[]{new(9,3),new(6,1),new(6,5),new(9,5)}:
            new Vector2Int[]{new(0,5),new(0,1),new(4,1),new(4,5)};
        badan=new GameObject(nama).transform;
        badan.SetParent(rumah.akar.transform,false);
        sosok=new GameObject("Tubuh").transform;
        sosok.SetParent(badan,false);
        var model=Object.Instantiate(Resources.Load<GameObject>(nama),sosok);
        foreach(var pengatur in model.GetComponentsInChildren<Animator>()) pengatur.enabled=false;
        foreach(var bagian in model.GetComponentsInChildren<Transform>())
        {
            tulang[bagian.name]=bagian;
            semula[bagian]=bagian.localRotation;
        }
        var kulit=model.GetComponentInChildren<SkinnedMeshRenderer>();
        kulit.updateWhenOffscreen=true;
        bahan=new Material(Resources.Load<Shader>("Permukaan"));
        bahan.mainTexture=Resources.Load<Texture2D>("KulitArwah");
        bahan.color=gema?new Color(.23f,.35f,.42f):new Color(.37f,.34f,.33f);
        kulit.sharedMaterial=bahan;
        // Gunakan tinggi bahu di ruang dunia agar skala impor tulang tidak dihitung dua kali.
        var bahu=(tulang["upper_arm.L"].position+tulang["upper_arm.R"].position)*.5f;
        float tinggi=bahu.y-model.transform.position.y;
        sosok.localScale=Vector3.one*((gema?1.15f:1.38f)/tinggi);
        if(!gema && tulang.TryGetValue("spine.006",out var kepala)) kepala.localScale*=.7f;
        cahaya=badan.gameObject.AddComponent<Light>();
        cahaya.color=gema?new Color(.14f,.77f,1):new Color(.99f,.27f,.12f);
        cahaya.range=3.8f;
        napas=badan.gameObject.AddComponent<AudioSource>();
        napas.spatialBlend=1;
        napas.minDistance=2.5f;
        napas.maxDistance=19;
        napas.pitch=gema?.53f:.43f;
        napas.clip=suara;
        badan.gameObject.SetActive(false);
    }

    public void Hapus() => Object.Destroy(bahan);

    public void Muncul(Vector2Int sel)
    {
        badan.position=langkah=Pusat(sel);
        incaran=rute[0];
        badan.gameObject.SetActive(true);
        Pose(0,0);
    }

    public void Dengar(Vector2Int sel,float durasi)
    {
        if(gema || !Bangun) return;
        incaran=sel;
        ingat=durasi;
    }

    public void Lumpuh()
    {
        pingsan=gema?6:8;
        ingat=terjang=ancang=serangan=0;
        pulih=1;
        napas.Stop();
    }

    void Tekuk(string namaTulang,string ujung,Vector3 arah)
    {
        if(!tulang.TryGetValue(namaTulang,out var sendi) || !tulang.TryGetValue(ujung,out var anak)) return;
        sendi.localRotation=semula[sendi];
        sendi.rotation=Quaternion.FromToRotation(anak.position-sendi.position,badan.TransformDirection(arah))*sendi.rotation;
    }

    void Pose(float detik,float laju)
    {
        fase+=detik*(gema?2.3f:Mathf.Max(2,laju*3.6f));
        float ayun=Mathf.Sin(fase);
        float rebah=Mathf.Clamp01(Mathf.Min((gema?6:8)-pingsan,pingsan)*2.7f);
        float raih=Mathf.Clamp01(serangan*4+terjang*4);
        sosok.localPosition=Vector3.up*((gema?.38f+ayun*.11f:0)*(1-rebah)+.27f*rebah);
        sosok.localRotation=Quaternion.Euler(-83*rebah+13*raih+6,0,ayun*4);
        cahaya.intensity=pingsan>0?.15f:ancang>0?5:1.3f+.28f*ayun;
        bahan.SetColor("_Nyala",gema?new Color(.04f,.11f,.14f)*(1-rebah):Color.black);
        foreach(int tanda in keduaSisi)
        {
            string sisi=tanda>0?".R":".L";
            float langkahKaki=ayun*tanda*Mathf.Clamp01(laju);
            Tekuk("upper_arm"+sisi,"forearm"+sisi,new Vector3(tanda*.32f,-.64f+raih*.65f,.42f+raih-.18f*langkahKaki));
            Tekuk("forearm"+sisi,"hand"+sisi,new Vector3(.13f*tanda,-.18f+raih*.23f,1));
            if(!gema)
            {
                Tekuk("thigh"+sisi,"shin"+sisi,new Vector3(.07f*tanda,-1,.55f*langkahKaki));
                Tekuk("shin"+sisi,"foot"+sisi,new Vector3(0,-1,.26f*langkahKaki-.15f));
            }
        }
    }
    static readonly int[] keduaSisi={-1,1};

    // Nilai benar berarti serangan berhasil mengenai Arif.
    public bool Bergerak(float detik,Vector3 pemain,bool terang,bool tersembunyi)
    {
        if(!badan.gameObject.activeSelf) return false;
        if(pingsan>0)
        {
            pingsan=Mathf.Max(0,pingsan-detik);
            Pose(detik,0);
            return false;
        }
        var selisih=pemain-badan.position;
        selisih.y=0;
        float jarak=selisih.magnitude;
        bool terlihat=!tersembunyi && jarak<(gema?(terang?17:2.1f):6) &&
            !Physics.Linecast(pemain,badan.position+Vector3.up*1.3f);
        ingat-=detik;
        pulih-=detik;
        serangan-=detik;
        jedaSuara-=detik;
        if(terlihat)
        {
            incaran=Sel(pemain);
            ingat=gema?1.7f:4;
        }
        if(ingat<=0)
        {
            if(Vector3.Distance(badan.position,Pusat(rute[indeks]))<.23f) indeks=(indeks+1)%rute.Length;
            incaran=rute[indeks];
        }
        bool kena=false;
        float laju=ingat>0?(gema?3.05f:2.38f):1.14f;
        if(!gema && terlihat && jarak<5.8f && pulih<=0 && ancang<=0 && terjang<=0)
        {
            ancang=.69f;
            arahTerjang=selisih.normalized;
            if(arahTerjang.sqrMagnitude>.01f) badan.rotation=Quaternion.LookRotation(arahTerjang);
            napas.Play();
        }
        if(ancang>0)
        {
            ancang-=detik;
            laju=0;
            if(ancang<=0) {terjang=.72f;pulih=3.1f;}
        }
        else if(terjang>0)
        {
            terjang-=detik;
            laju=7.6f;
            var asal=badan.position+Vector3.up;
            if(Physics.SphereCast(asal,.23f,arahTerjang,out var tabrak,laju*detik+.15f) &&
                !tabrak.collider.GetComponent<CharacterController>()) terjang=laju=0;
            else badan.position+=arahTerjang*laju*detik;
            langkah=badan.position;
        }
        else
        {
            if(Vector3.Distance(badan.position,langkah)<.11f)
                langkah=Pusat(denah.Berikut(Sel(badan.position),incaran));
            if(terlihat && jarak<3.5f) langkah=new Vector3(pemain.x,0,pemain.z);
            var maju=langkah-badan.position;
            if(maju.sqrMagnitude>.001f) badan.rotation=Quaternion.LookRotation(maju);
            if(!terlihat || jarak>1.05f) badan.position=Vector3.MoveTowards(badan.position,langkah,laju*detik);
        }
        if(terlihat && jarak<1.24f && ancang<=0 && serangan<=0)
        {
            serangan=1.1f;
            pulih=2.7f;
            terjang=0;
            kena=true;
        }
        if(jedaSuara<=0 && jarak<13)
        {
            napas.Play();
            jedaSuara=gema?2.45f:.77f;
        }
        Pose(detik,laju);
        return kena;
    }
}
