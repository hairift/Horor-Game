using System.Collections.Generic;
using UnityEngine;
using static Denah;

public sealed class Rumah
{
    public readonly GameObject akar = new("Bangunan");
    public readonly Denah denah;
    public readonly Dictionary<Vector2Int,Transform> sasaran = new();
    public readonly Transform penunggu;
    public readonly Vector3 keluar;
    public readonly Light merah;
    readonly Dictionary<string,Material> bahan = new();
    public readonly Transform gerbang;
    public readonly Arwah penjaga;
    public readonly GameObject kawat;
    public readonly List<Transform> isolasi=new();
    public readonly Vector2Int gudang=new(3,5);

    const string Kayu="oak_wood_planks";

    static readonly Color hangat = new(1,.54f,.23f);
    static readonly Color dingin = new(.35f,.68f,.88f);
    public Rumah(bool menu=false)
    {
        denah=new Denah();
        keluar=Pusat(denah.Pintu)+Vector3.back*1.65f;
        foreach(var sel in denah.Ruang)
            if(!menu || sel.x<7 && sel.y<3) BangunRuang(sel);
        Model("large_castle_door",keluar,180,3.13f,2.75f,.44f,false);
        Lampu(keluar+new Vector3(0,2.4f,.82f),new Color(1,.035f,.012f),3.6f,4);
        kawat=new GameObject("Kawat");
        kawat.transform.SetParent(akar.transform);
        for(int i=-1;i<=1;i++)
        {
            Balok(keluar+new Vector3(0,1.2f+i*.06f,.25f),new(2.8f,.027f,.04f),0,"pliers");
            var lilitan=akar.transform.GetChild(akar.transform.childCount-1);
            lilitan.Rotate(0,0,9*i);
            lilitan.SetParent(kawat.transform);
        }
        gerbang=Model("large_castle_door",Pusat(gudang)+Vector3.forward*1.9f,180,3.08f,3.05f,.39f);
        Lampu(gerbang.position+new Vector3(0,2,-1),dingin,4,2.4f);
        penjaga=new Arwah(this,"hooded_figure","Penyahut",6,5,2.12f,3.05f);
        penunggu=penjaga.badan;
        merah=Lampu(penunggu.position, new Color(1,.085f,.025f),4,3);
    }

    public Transform BuatPistol()
    {
        var induk=new GameObject("Pistol Ayah").transform;
        var model=Object.Instantiate(Resources.Load<GameObject>("service_pistol"),induk);
        // Aset berisi dua varian beserta komponen cadangan. Tampilkan hanya varian pertama.
        Renderer laras=null,pelatuk=null,palu=null;
        foreach(var bagian in model.GetComponentsInChildren<Renderer>())
        {
            string nama=bagian.name.ToLowerInvariant();
            bagian.enabled=nama.EndsWith("_a");
            if(!bagian.enabled) continue;
            bagian.sharedMaterial=Bahan("service_pistol");
            bagian.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            if(nama.Contains("slide")) laras=bagian;
            if(nama.Contains("trigger")) pelatuk=bagian;
            if(nama.Contains("hammer")) palu=bagian;
        }
        var depan=Vector3.ProjectOnPlane(pelatuk.bounds.center-palu.bounds.center,Vector3.up);
        model.transform.position-=laras.bounds.center;
        induk.rotation=Quaternion.Inverse(Quaternion.LookRotation(depan));
        induk.localScale=Vector3.one*(.15f/laras.bounds.size.z);
        var poros=new GameObject("Pegangan").transform;
        induk.SetParent(poros,true);
        return poros;
    }

    public Material Bahan(string nama)
    {
        if(bahan.TryGetValue(nama,out var hasil)) return hasil;
        hasil=new Material(Resources.Load<Shader>("Permukaan"));
        hasil.mainTexture=Resources.Load<Texture2D>(nama);
        var relief=Resources.Load<Texture2D>(nama+"_n");
        if(relief) hasil.SetTexture("_Benturan",relief);
        if(nama=="square_tiled_wall") hasil.color=new Color(.35f,.57f,.51f);
        if(nama=="Baja")
        {
            hasil.mainTexture=Resources.Load<Texture2D>("ceiling_interior");
            hasil.color=new Color(.12f,.14f,.15f);
        }
        if(nama=="fish_knife") hasil.color=Color.gray*.58f;
        if(nama==Kayu) hasil.color=new Color(.39f,.28f,.21f);
        if(nama.EndsWith("_atlas"))
        {
            hasil.mainTexture.filterMode=FilterMode.Bilinear;
            hasil.color=nama=="hooded_figure_atlas"?new Color(.86f,.59f,.5f):new Color(.59f,.54f,.49f);
        }
        if(nama=="service_pistol") hasil.color=new Color(.43f,.45f,.46f);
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
    public Transform Model(string nama,Vector3 dasar,float sudut,float tinggi,float lebar,float dalamnya,bool padat=true)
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
        if(nama=="large_castle_door")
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
        Balok(pusat-Vector3.up*.1f,new(Ukuran,.2f,Ukuran),0,sel.y>=16 && sel.x<12 || sel.x>=17?"herringbone_parquet":sel.x>=10 && sel.y>2?"worn_tile_floor":sel.y>=6 || sel.x>=10?"concrete_floor_damaged_01":"herringbone_parquet",true);
        Balok(pusat+Vector3.up*3.55f,new(Ukuran,.2f,Ukuran),0,"ceiling_interior",true);
        if(sel.x>=10 || sel.y>=9 || sel.y>=7 && sel.x>=7)
        {
            Sayap(sel,pusat,isi);
            return;
        }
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
            string dinding=sel.y>=6?"red_plaster_weathered":sel.x>=4?"blue_plaster_weathered":"decrepit_wallpaper";
            Balok(tepi+Vector3.up*1.72f,new(3.81f,3.46f,.12f),sudut,dinding);
            Balok(tepi+Vector3.up*.52f,new(3.8f,1.04f,.17f),sudut,Kayu);
            foreach(float y in new[]{.09f,1.04f,3.35f})
                Balok(tepi+Vector3.up*y,new(3.8f,.12f,.25f),sudut,Kayu);
            for(int k=-2;k<=2;k++) Balok(tepi+Vector3.up*.54f+sisi*(k*.73f),new(.042f,.92f,.209f),sudut,Kayu);
            if(isi=='P' && i==2) continue;
            var letak=tepi-depan*.61f;
            if(!terisi && "KBTCRFAMVD".IndexOf(isi)<0)
            {
                string nama=isi switch {
                    'a'=>"ArmChair_01",'b'=>"vintage_wooden_drawer_01",'s'=>"wooden_bookshelf_worn",
                    'r'=>"Rockingchair_01",'t'=>"wheelchair_01",'k' or 'L'=>"GothicCabinet_01",
                    'P'=>"vintage_grandfather_clock_01",_=>sel.y>=6?"wooden_crate_01":"GothicCommode_01"};
                var perabot=Model(nama,letak,sudut+180,2.65f,2.53f,1.06f);
                if(isi=='k' || isi=='L') sasaran.Add(sel,perabot);
                if(nama=="GothicCommode_01")
                {
                    float atas=perabot.GetComponent<BoxCollider>().bounds.max.y;
                    Model("vintage_oil_lamp",letak+sisi*.55f+Vector3.up*atas,180+sudut,.53f,.32f,.32f,false);
                    Model("Television_01",letak-sisi*.27f+Vector3.up*atas,180+sudut,.59f,.76f,.55f,false);
                }
                terisi=true;
            }
            else if(sel.y<6 && (sel.x+i+sel.y)%3==0)
                Model("antique_ceramic_vase_01",letak+sisi*.87f,sudut,.92f,.55f,.55f);
        }
        if("KBTCRFAMVD".IndexOf(isi)>=0)
        {
            var arahMeja=isi switch {'F' or 'R' or 'D'=>Vector3.forward,'K' or 'T' or 'M'=>Vector3.left,'A'=>Vector3.back,_=>Vector3.right};
            var letak=pusat+arahMeja*1.15f;
            int sudut=arahMeja.x<0?90:arahMeja.x>0?270:arahMeja.z<0?0:180;
            var meja=Model(sel.y>=6?"wooden_crate_01":"round_wooden_table_01",letak,0,.95f,1.29f,1.29f);
            letak.y=meja.GetComponent<BoxCollider>().bounds.max.y+.016f;
            string barang=isi switch {'B'=>"binder_notebook",'T'=>"pliers",'R'=>"portable_cassette_player",
                'A'=>"ammo_box",'M'=>"metal_toolbox",'V'=>"vintage_radio_transceiver",'D'=>"power_box_01",
                'C'=>"treasure_chest",'F'=>"vintage_telephone_wall_clock",_=>"Kunci"};
            var benda=isi=='K'?Kunci(letak):Model(barang,letak,sudut,.84f,.89f,.73f,false);
            if(isi=='T' || isi=='K')
            {
                // Letakkan logam di atas permukaan peti dengan memperhitungkan poros aslinya.
                benda.localScale*=isi=='K'?.72f:.77f;
                benda.rotation=Quaternion.Euler(87,isi=='K'?112:51,0);
                var bagian=benda.GetComponentsInChildren<Renderer>();
                var batas=bagian[0].bounds;
                foreach(var gambar in bagian) batas.Encapsulate(gambar.bounds);
                benda.position+=letak-batas.center+Vector3.up*batas.extents.y;
            }
            sasaran.Add(sel,benda);
            Lampu(letak+Vector3.up*.94f-arahMeja*.24f,hangat,3.6f,1.8f);
        }
        if(sel.y>=6)
        {
            if(sel.x!=3)
            {
                float sisi=sel.x==2?-1:1;
                var tumpukan=pusat+new Vector3(sisi*1.14f,0,1.18f);
                var peti=Model("wooden_crate_02",tumpukan,6*sisi,1.2f,1.14f,1.08f);
                tumpukan.y=peti.GetComponent<BoxCollider>().bounds.max.y;
                Model("cardboard_box_01",tumpukan,-9*sisi,.86f,.91f,.92f,false);
                Model("wooden_crate_01",pusat+new Vector3(sisi*1.17f,0,-1.15f),-7,1.1f,1.14f,1.05f);
                if(sel.y==7) Model("wooden_bookshelf_worn",pusat+new Vector3(0,0,-1.47f),0,2.5f,1.24f,.65f);
            }
            if(sel.x==3) Lampu(pusat+Vector3.up*2.86f,dingin,5,1.3f);
        }
        else if((sel.x+sel.y)%2==0 || isi=='P')
        {
            Model("Chandelier_01",pusat+Vector3.up*2.52f,0,.93f,1.35f,1.35f,false);
            Lampu(pusat+Vector3.up*2.41f,sel.x>6?new Color(.32f,.64f,.56f):isi=='P'||sel.x%2==0?hangat:dingin,5.3f,1.65f);
        }
    }

    void Sayap(Vector2Int sel,Vector3 pusat,char isi)
    {
        bool utara=sel.y>=16;
        bool timur=utara?sel.x<12 || sel.x>=25:sel.x>=17;
        bool klinik=sel.x>=9 && sel.y>=3 && !timur;
        if(isi=='E')
        {
            var ranjang=Model("old_bed_frame",pusat+Vector3.right*.87f,0,2.4f,2.32f,2.32f);
            var ukuran=ranjang.GetComponent<BoxCollider>().bounds.size;
            if(ukuran.x>ukuran.z) ranjang.Rotate(0,90,0);
        }
        if(isi=='Y' || isi=='Q')
        {
            float sisiPintu=isi=='Y'?1:-1;
            isolasi.Add(Model("large_castle_door",pusat+Vector3.forward*1.9f*sisiPintu,isi=='Y'?0:180,3.4f,3.8f,.42f));
        }
        int pola=sel.x*7+sel.y;
        bool ada=false;
        for(int i=0;i<4;i++)
        {
            if(denah.Terbuka(sel+Arah[i])) continue;
            var depan=new Vector3(Arah[i].x,0,Arah[i].y);
            var sisi=Vector3.Cross(Vector3.up,depan);
            var tepi=pusat+depan*1.9f;
            int sudut=i*90;
            Balok(tepi+Vector3.up*1.72f,new(3.81f,3.46f,.12f),sudut,timur?(sel.y<7 || utara && sel.x<12?"decrepit_wallpaper":"blue_plaster_weathered"):klinik?"ceiling_interior":"red_plaster_weathered");
            Balok(tepi+Vector3.up*.65f,new(3.81f,1.3f,.16f),sudut,klinik?"square_tiled_wall":Kayu);
            Balok(tepi+Vector3.up*1.29f,new(3.81f,.075f,.21f),sudut,"Baja");
            if(klinik && pola%4==0)
            {
                for(int k=0;k<2;k++)
                    Balok(tepi-depan*.16f+Vector3.up*(2.91f+k*.14f),new(3.8f,.085f,.12f),sudut,"Baja");
            }
            if(ada) continue;
            ada=true;
            var tempat=tepi-depan*.65f;
            if(isi=='W' || isi=='Z')
            {
                var meja=Model("vintage_wooden_drawer_01",tempat,sudut+180,1.05f,1.7f,1.1f);
                tempat.y=meja.GetComponent<BoxCollider>().bounds.max.y+.012f;
                sasaran[sel]=Model(isi=='W'?"binder_notebook":"power_box_01",tempat,sudut+180,.82f,.8f,.73f,false);
                Lampu(tempat+Vector3.up,hangat,4,2);
            }
            else if(timur && isi=='.')
            {
                string nama=(pola%9) switch {
                    0=>"ornate_mirror_01",1=>"painted_wooden_bench",2=>"gothic_statue",
                    3=>"painted_wooden_stool",4=>"wooden_bookshelf_worn",5=>"vintage_wooden_drawer_01",_=>""};
                if(nama=="ornate_mirror_01") Model(nama,tepi-depan*.21f+Vector3.up*1.38f,sudut+180,1.45f,1.4f,.29f,false);
                else if(nama!="")
                {
                    var bagian=Model(nama,tempat,sudut+180,2.64f,2.6f,1.08f);
                    if(pola%9==5) Model("mantel_clock_01",tempat+Vector3.up*bagian.GetComponent<BoxCollider>().bounds.max.y,sudut+180,.51f,.54f,.4f,false);
                }
            }
            else if(isi=='H' || isi=='S' || klinik && pola%5==0 && isi=='.')
            {
                var meja=Model(klinik?"metal_office_desk":"wooden_crate_02",tempat,sudut+180,.96f,2.15f,1.13f);
                tempat.y=meja.GetComponent<BoxCollider>().bounds.max.y+.02f;
                sasaran[sel]=isi=='S'?Senapan(tempat,sudut):Model(isi=='H'?"medical_box":"industrial_microscope",tempat,sudut+180,.65f,.75f,.7f,false);
                Lampu(tempat+Vector3.up,hangat,3,1.6f);
            }
            else if(isi=='.' && pola%3!=0)
            {
                string nama=klinik?"wheelchair_01":(pola%2==0?"industrial_storage_cart":"wooden_ladder");
                Model(nama,tempat,sudut+180,2.8f,1.17f,1.19f);
            }
            if(pola%3==0)
                Model("industrial_caged_sconce",tepi-depan*.18f+Vector3.up*2.12f,sudut+180,.52f,.5f,.35f,false);
        }
        if(pola%2==0 || isi!='.')
        {
            if(timur) Model("Chandelier_01",pusat+Vector3.up*2.49f,0,.91f,1.25f,1.25f,false);
            else Model("hanging_industrial_lamp",pusat+Vector3.up*2.8f,0,.68f,.68f,.68f,false);
            Lampu(pusat+Vector3.up*2.54f,timur && (sel.y<10 || utara && sel.x<12) || isi=='X'?hangat:klinik?new Color(.54f,.91f,.81f):dingin,6,1.7f);
        }
        if(isi=='X')
        {
            Model("vintage_radio_transceiver",pusat+Vector3.right*1.2f+Vector3.up*.9f,270,.68f,.85f,.72f,false);
            Model("metal_office_desk",pusat+Vector3.right*1.2f,270,.9f,2,.98f);
        }
    }

    public Transform Senapan(Vector3 tempat,float sudut)
    {
        var induk=new GameObject("Senapan laras ganda").transform;
        induk.SetParent(akar.transform);
        void Pasang(PrimitiveType bentuk,Vector3 letak,Vector3 ukuran,string nama)
        {
            var bagian=GameObject.CreatePrimitive(bentuk);
            bagian.transform.SetParent(induk,false);
            bagian.transform.localPosition=letak;
            bagian.transform.localScale=ukuran;
            if(bentuk==PrimitiveType.Cylinder) bagian.transform.localRotation=Quaternion.Euler(90,0,0);
            bagian.GetComponent<Collider>().enabled=false;
            bagian.GetComponent<Renderer>().sharedMaterial=Bahan(nama);
        }
        foreach(float x in new[]{-.018f,.018f})
            Pasang(PrimitiveType.Cylinder,new(x,0,.24f),new(.035f,.285f,.035f),"Baja");
        Pasang(PrimitiveType.Cube,new(0,-.026f,.18f),new(.071f,.035f,.28f),Kayu);
        Pasang(PrimitiveType.Cube,new(0,-.017f,-.055f),new(.072f,.065f,.16f),"Baja");
        Pasang(PrimitiveType.Cube,new(0,-.043f,-.27f),new(.056f,.098f,.31f),Kayu);
        Pasang(PrimitiveType.Cube,new(0,.02f,.48f),new(.005f,.01f,.016f),"Baja");
        induk.SetPositionAndRotation(tempat+Vector3.up*.04f,Quaternion.Euler(0,sudut+90,90));
        return induk;
    }

    Transform Kunci(Vector3 letak)
    {
        var induk=new GameObject("Kunci gudang").transform;
        induk.SetParent(akar.transform);
        var kuningan=new Material(Bahan(Kayu));
        kuningan.mainTexture=null;
        kuningan.color=new Color(.42f,.33f,.16f);
        kuningan.SetColor("_Nyala",new Color(.09f,.06f,.01f));
        bahan.Add("Kuningan",kuningan);
        void Bagian(float x,float y,float lebar,float tinggi,float sudut)
        {
            var batang=GameObject.CreatePrimitive(PrimitiveType.Cube);
            batang.transform.SetParent(induk);
            batang.transform.localPosition=new Vector3(x,y,0);
            batang.transform.localScale=new Vector3(lebar,tinggi,.033f);
            batang.transform.localRotation=Quaternion.Euler(0,0,sudut);
            batang.GetComponent<Collider>().enabled=false;
            batang.GetComponent<Renderer>().sharedMaterial=kuningan;
        }
        for(int i=0;i<16;i++)
        {
            float a=i*Mathf.PI/8;
            Bagian(.096f*Mathf.Cos(a),.096f*Mathf.Sin(a)+.42f,.029f,.049f,i*22.5f);
        }
        Bagian(0,.175f,.034f,.34f,0);
        Bagian(.05f,.045f,.115f,.038f,0);
        Bagian(.035f,.107f,.075f,.027f,0);
        induk.SetPositionAndRotation(letak+Vector3.up*.04f,Quaternion.Euler(0,90,14));
        return induk;
    }
}
