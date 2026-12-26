using System.Collections.Generic;
using UnityEngine;
using static Denah;

public sealed class Rumah
{
    public readonly GameObject akar = new("Bangunan");
    public readonly Denah denah;
    public readonly Dictionary<Vector2Int,GameObject> jam = new();
    public readonly Transform penunggu;
    public readonly Vector3 keluar;
    public readonly Light merah;
    readonly Dictionary<string,Material> bahan = new();
    readonly int bab;
    const string Kayu="oak_wood_planks";
    const string Patung="gothic_statue";
    static readonly Color hangat = new(1,.54f,.23f);
    static readonly Color dingin = new(.35f,.68f,.88f);
    public Rumah(int tingkat)
    {
        bab=tingkat;
        denah=new Denah(bab);
        keluar=Pusat(denah.Pintu)+Vector3.back*1.65f;
        foreach(var sel in denah.Ruang) BangunRuang(sel);
        Model("large_castle_door",keluar,180,3.13f,2.75f,.44f,false);
        Lampu(keluar+new Vector3(0,2.4f,.82f),new Color(1,.035f,.012f),3.6f,4);
        penunggu=Model(Patung,Pusat(denah.Ruang[^1]),180,2.55f,1.85f,1.55f,false);
        merah=Lampu(penunggu.position, new Color(1,.085f,.025f),4,3);
    }

    Material Bahan(string nama)
    {
        if(bahan.TryGetValue(nama,out var hasil)) return hasil;
        hasil=new Material(Resources.Load<Shader>("Permukaan"));
        hasil.mainTexture=Resources.Load<Texture2D>(nama);
        var relief=Resources.Load<Texture2D>(nama+"_n");
        if(relief) hasil.SetTexture("_Benturan",relief);
        if(nama==Kayu) hasil.color=new Color(.39f,.28f,.21f);
        if(nama=="vintage_pocket_watch")
        {
            hasil.color=new Color(.36f,.31f,.23f);
            hasil.SetColor("_Nyala",new Color(.14f,.06f,.01f));
        }
        bahan.Add(nama,hasil);
        return hasil;
    }

    public void Hapus()
    {
        akar.SetActive(false);
        Object.Destroy(akar);
        foreach(var nilai in bahan.Values) Object.Destroy(nilai);
    }

    void Balok(Vector3 letak,Vector3 ukuran,float putar,string nama,bool lantai=false)
    {
        var benda=GameObject.CreatePrimitive(PrimitiveType.Cube);
        benda.name=nama;
        benda.transform.SetParent(akar.transform);
        benda.transform.SetPositionAndRotation(letak,Quaternion.Euler(0,putar,0));
        benda.transform.localScale=ukuran;
        var gambar=benda.GetComponent<Renderer>();
        gambar.sharedMaterial=Bahan(nama);
        var ubah=new MaterialPropertyBlock();
        ubah.SetVector("_MainTex_ST",new Vector4(ukuran.x/2.7f,(lantai?ukuran.z:ukuran.y)/2.7f,0,0));
        gambar.SetPropertyBlock(ubah);
    }

    // Poros tiap FBX berbeda. Ukur batas gabungan sebelum menyelaraskan kaki.
    Transform Model(string nama,Vector3 dasar,float sudut,float tinggi,float lebar,float dalamnya,bool padat=true)
    {
        var induk=new GameObject(nama).transform;
        induk.SetParent(akar.transform);
        var benda=Object.Instantiate(Resources.Load<GameObject>(nama),induk).transform;
        var gambar=benda.GetComponentsInChildren<Renderer>();
        var batas=gambar[0].bounds;
        foreach(var bagian in gambar)
        {
            batas.Encapsulate(bagian.bounds);
            var semua=bagian.sharedMaterials;
            for(int i=0;i<semua.Length;i++) semua[i]=Bahan(nama);
            bagian.sharedMaterials=semua;
        }
        var ukuran=batas.size;
        benda.position-=batas.center-Vector3.up*ukuran.y*.5f;
        float skala=Mathf.Min(tinggi/ukuran.y,lebar/ukuran.x,dalamnya/ukuran.z);
        induk.localScale=Vector3.one*skala;
        if(nama=="large_castle_door" || nama==Patung)
            induk.localScale=new Vector3(Mathf.Min(skala*2,lebar/ukuran.x),tinggi/ukuran.y,Mathf.Min(dalamnya/ukuran.z,tinggi/ukuran.y));
        if(padat)
        {
            var kotak=induk.gameObject.AddComponent<BoxCollider>();
            kotak.size=ukuran;
            kotak.center=Vector3.up*ukuran.y*.5f;
        }
        induk.SetPositionAndRotation(dasar,Quaternion.Euler(0,sudut,0));
        return induk;
    }

    Light Lampu(Vector3 letak,Color warna,float jangkauan,float tenaga)
    {
        var lampu=new GameObject("Cahaya").AddComponent<Light>();
        lampu.transform.SetParent(akar.transform);
        lampu.transform.position=letak;
        lampu.type=LightType.Point;
        lampu.range=jangkauan;
        lampu.color=warna;
        lampu.intensity=tenaga;
        return lampu;
    }

    void BangunRuang(Vector2Int sel)
    {
        Vector3 pusat=Pusat(sel);
        char isi=denah.Isi(sel);
        Balok(pusat-Vector3.up*.1f,new(Ukuran,.2f,Ukuran),0,"herringbone_parquet",true);
        Balok(pusat+Vector3.up*3.55f,new(Ukuran,.2f,Ukuran),0,"ceiling_interior",true);
        bool terisi=false;
        for(int i=0;i<4;i++)
        {
            var arah=Arah[i];
            var depan=new Vector3(arah.x,0,arah.y);
            var sisi=Vector3.Cross(Vector3.up,depan);
            var tepi=pusat+depan*1.9f;
            int sudut=90*i;
            if(denah.Terbuka(sel+arah))
            {
                if(i>1) continue;
                Balok(tepi+Vector3.up*3.21f,new(3.8f,.49f,.24f),sudut,Kayu);
                foreach(int tanda in new[]{-1,1})
                {
                    var p=tepi+sisi*(1.67f*tanda);
                    Balok(p+Vector3.up*1.5f,new(.46f,3,.32f),sudut,Kayu);
                    Balok(p+Vector3.up*2.87f,new(.65f,.21f,.49f),sudut,Kayu);
                    Balok(p+Vector3.up*.28f,new(.54f,.56f,.4f),sudut,Kayu);
                }
                continue;
            }
            string dinding=bab==0?"decrepit_wallpaper":bab==1?"blue_plaster_weathered":"red_plaster_weathered";
            Balok(tepi+Vector3.up*1.72f,new(3.81f,3.46f,.12f),sudut,dinding);
            Balok(tepi+Vector3.up*.52f,new(3.8f,1.04f,.17f),sudut,Kayu);
            foreach(float y in new[]{.09f,1.04f,3.35f})
                Balok(tepi+Vector3.up*y,new(3.8f,.12f,.25f),sudut,Kayu);
            for(int k=-2;k<=2;k++) Balok(tepi+Vector3.up*.54f+sisi*(k*.73f),new(.042f,.92f,.209f),sudut,Kayu);
            if(isi=='P' && i==2) continue;
            var letak=tepi-depan*.61f;
            if(!terisi && isi!='J')
            {
                string nama=isi switch {
                    'a'=>"ArmChair_01",'b'=>"GothicBed_01",'s'=>"wooden_bookshelf_worn",
                    'r'=>"Rockingchair_01",'t'=>"wheelchair_01",'k'=>"GothicCabinet_01",
                    'P'=>"vintage_grandfather_clock_01",_=>"GothicCommode_01"};
                var perabot=Model(nama,letak,sudut+180,2.65f,2.53f,1.06f);
                if(nama=="GothicCommode_01")
                {
                    float atas=perabot.GetComponent<BoxCollider>().bounds.max.y;
                    Model("vintage_oil_lamp",letak+sisi*.55f+Vector3.up*atas,180+sudut,.53f,.32f,.32f,false);
                    Model("Television_01",letak-sisi*.27f+Vector3.up*atas,180+sudut,.59f,.76f,.55f,false);
                }
                terisi=true;
            }
            else if((sel.x+i+sel.y)%3==0)
                Model("antique_ceramic_vase_01",letak+sisi*.87f,sudut,.92f,.55f,.55f);
        }
        if(isi=='J')
        {
            var letak=pusat;
            foreach(var arah in Arah)
                if(!denah.Terbuka(sel+arah)) {letak+=Pusat(arah)*.28f;break;}
            Model("round_wooden_table_01",letak,0,.86f,1.32f,1.32f);
            jam.Add(sel,Model("vintage_pocket_watch",letak+Vector3.up*1.16f,0,.44f,.49f,.49f,false).gameObject);
            Lampu(letak+Vector3.up*1.88f,hangat,3.5f,1.28f);
        }
        if((sel.x+sel.y)%2==0 || isi=='P')
        {
            Model("Chandelier_01",pusat+Vector3.up*2.52f,0,.93f,1.35f,1.35f,false);
            Lampu(pusat+Vector3.up*2.41f,isi=='P'||sel.x%2==0?hangat:dingin,5.3f,1.65f);
        }
    }
}
