using System.Collections;
using UnityEngine;
using static Denah;

public partial class Permainan
{
    void Pastikan(bool syarat,string nama)
    {
        if(!syarat) throw new System.Exception(nama);
        Debug.Log("LULUS "+nama);
    }

    void Jalan(int x,int z)
    {
        var tujuanJalan=Pusat(new Vector2Int(x,z));
        for(int i=0;i<500;i++)
        {
            var selisih=tujuanJalan-tubuh.transform.position;
            selisih.y=0;
            if(Mathf.Abs(tubuh.transform.position.y)>.3f) throw new System.Exception("Keluar lantai "+tubuh.transform.position);
            if(selisih.magnitude<.12f) return;
            Gerak(selisih.normalized,false,.025f);
        }
        throw new System.Exception("Jalur terhalang "+tubuh.transform.position+" ke "+tujuanJalan);
    }

    void Lihat(float sudut,float turun=0)
    {
        arah=sudut;
        tunduk=turun;
        Pandang();
        Physics.SyncTransforms();
        Perbarui(.01f,false);
    }

    void Gunakan()
    {
        Pastikan(petunjuk!="","Interaksi "+Sel(transform.position)+" "+petunjuk);
        Perbarui(.02f,true);
    }

    IEnumerator Potret(string namaBerkas)
    {
        yield return null;
        yield return null;
        yield return new WaitForEndOfFrame();
        var foto=ScreenCapture.CaptureScreenshotAsTexture();
        System.IO.File.WriteAllBytes(System.IO.Path.Combine(Application.dataPath,"..",namaBerkas+".png"),foto.EncodeToPNG());
        Destroy(foto);
        Debug.Log("POTRET "+namaBerkas);
    }

    IEnumerator Pemeriksaan()
    {
        yield return new WaitForSecondsRealtime(3);
        yield return Potret("Menu");
        Ubah(Tahap.Atur);
        yield return Potret("Pengaturan");
        Ubah(Tahap.Kredit);
        yield return Potret("Kredit");
        Mulai();
        Ubah(Tahap.Jeda);
        yield return Potret("Jeda");
        Ubah(Tahap.Main);
        Lihat(0);
        yield return Potret("Serambi");
        Jalan(3,1);
        Lihat(0,8);
        Gunakan();
        yield return Potret("Telepon");
        Lihat(90);
        Lempar();
        Pastikan(lempar==2 && ingatan>0 && tujuan.x>3,"Botol mengalihkan pemburu");
        Jalan(2,1);
        Jalan(2,2);
        Lihat(90);
        Gunakan();
        Pastikan(sembunyi,"Bersembunyi");
        yield return Potret("Lemari");
        Perbarui(.02f,true);
        Jalan(2,3);
        Jalan(2,5);
        Jalan(3,5);
        Lihat(0);
        Gunakan();
        Pastikan(!pintuGudang,"Gudang masih terkunci");
        rumah.penunggu.position=Pusat(rumah.gudang)+Vector3.right*3.35f;
        rumah.penunggu.rotation=Quaternion.Euler(0,-90,0);
        sisaPesan=0;
        waktu=16;
        Lihat(90);
        for(int i=0;i<6;i++) Perbarui(.025f,false);
        petunjuk="";
        yield return Potret("Penyahut");
        for(int i=0;i<120 && tahap==Tahap.Main;i++) Perbarui(.025f,false);
        Pastikan(tahap==Tahap.Serang,"Serangan");
        yield return new WaitForSecondsRealtime(1.2f);
        yield return Potret("Kalah");
        // Pisahkan pengujian gerak dan teka-teki dari simulasi pemburu.
        for(int putaran=0;putaran<2;putaran++)
        {
            Mulai();
            Jalan(3,1);
            Jalan(0,1);
            Jalan(0,3);
            waktu=16;
            sisaPesan=0;
            Lihat(-90,34);
            if(putaran==0) yield return Potret("Kunci");
            Gunakan();
            Pastikan(kunci,"Kunci di kamar");
            Jalan(6,3);
            Lihat(90,23);
            Gunakan();
            Pastikan(buku && tahap==Tahap.Catatan,"Buku Ibu");
            if(putaran==0) yield return Potret("Catatan");
            Ubah(Tahap.Main);
            Jalan(6,5);
            Jalan(3,5);
            Lihat(0);
            Gunakan();
            Pastikan(pintuGudang,"Pintu gudang terbuka");
            Jalan(3,7);
            Lihat(270,8);
            if(putaran==0) yield return Potret("Gudang");
            Jalan(2,7);
            Lihat(-90,24);
            Gunakan();
            Pastikan(tang,"Tang");
            if(putaran==1)
            {
                Jalan(3,7);
                Jalan(3,8);
                Lihat(0,32);
                yield return Potret("Rekaman");
                Gunakan();
                Jalan(3,7);
            }
            Jalan(4,7);
            Lihat(90,14);
            Gunakan();
            kode="123";
            CobaKode();
            Pastikan(!kuningan,"Sandi salah ditolak");
            Lihat(90,14);
            Gunakan();
            if(putaran==0) yield return Potret("Peti");
            kode="317";
            CobaKode();
            Pastikan(kuningan,"Sandi benar");
            Jalan(3,7);
            Jalan(3,5);
            Jalan(4,5);
            Jalan(4,1);
            Jalan(3,1);
            Jalan(3,0);
            for(int i=0;i<6;i++) Gerak(Vector3.back,false,.02f);
            Lihat(180);
            if(putaran==0) yield return Potret("Kawat");
            Gunakan();
            Pastikan(putus,"Kawat terpotong");
            Lihat(180);
            Gunakan();
            Pastikan(tahap==Tahap.Tamat && rekaman==(putaran==1),"Akhir cerita "+putaran);
            yield return Potret(rekaman?"Ketukan":"Panggilan");
        }
        bool bebas=false;
        foreach(float jeda in new[]{0f,4f,8f,13f,19f,25f})
        {
            bebas=Pelarian(jeda);
            Debug.Log("Pelarian "+jeda+" "+bebas+" "+tubuh.transform.position);
            yield return null;
            if(bebas) break;
        }
        Pastikan(bebas,"Lolos saat diburu");
        Debug.Log("UJI SELESAI");
        Application.Quit();
    }
    // Ulangi lintasan sambil memperbarui posisi pemburu pada setiap langkah.
    bool Pelarian(float tunda)
    {
        Mulai();
        senter.enabled=false;
        bool Tuju(int x,int z)
        {
            var tujuanJalan=Pusat(new Vector2Int(x,z));
            for(int i=0;i<350;i++)
            {
                if(tahap!=Tahap.Main) return false;
                var selisih=tujuanJalan-tubuh.transform.position;
                selisih.y=0;
                if(selisih.magnitude<.13f) return true;
                Gerak(selisih.normalized,bahaya>.21f && tenaga>.05f,.04f);
                Perbarui(.04f,false);
            }
            return false;
        }
        if(!Tuju(3,1) || !Tuju(0,1) || !Tuju(0,3)) return false;
        Perbarui(.04f,true);
        for(float t=0;t<tunda;t+=.04f) Perbarui(.04f,false);
        if(!Tuju(0,5) || !Tuju(3,5)) return false;
        Perbarui(.04f,true);
        if(!pintuGudang || !Tuju(3,7) || !Tuju(2,7)) return false;
        Perbarui(.04f,true);
        if(!Tuju(4,7)) return false;
        Perbarui(.04f,true);
        if(tahap!=Tahap.Sandi) return false;
        kode="317";
        CobaKode();
        if(!Tuju(3,7) || !Tuju(3,6)) return false;
        if(bahaya<.4f)
        {
            Perbarui(.04f,true);
            for(int i=0;i<240;i++) Perbarui(.04f,false);
            if(sembunyi) Perbarui(.04f,true);
            senter.enabled=false;
        }
        if(!Tuju(3,5) || !Tuju(4,5) || !Tuju(4,1) || !Tuju(3,1) || !Tuju(3,0)) return false;
        for(int i=0;i<5;i++)
        {
            Gerak(Vector3.back,false,.04f);
            Perbarui(.04f,false);
        }
        Perbarui(.04f,true);
        Perbarui(.04f,true);
        return tahap==Tahap.Tamat;
    }
}
