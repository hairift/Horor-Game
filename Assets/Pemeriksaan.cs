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
        yield return Potret("Prolog");
        Lanjut();Lanjut();Lanjut();
        Lihat(0);
        yield return Potret("Serambi");
        foreach(var sosok in System.Linq.Enumerable.Concat(kawanan,orang))
        {
            var badan=sosok.badan.GetComponentInChildren<SkinnedMeshRenderer>();
            Debug.Log("POSISI "+sosok.nama+" "+(badan.bounds.center-sosok.badan.position).ToString("F3")+" "+badan.bounds.size.ToString("F3"));
            Pastikan(sosok.gerak["diam"]!=null && sosok.gerak["jalan"]!=null && sosok.gerak[orang.Contains(sosok)?"lari":"serang"]!=null,"Animasi "+sosok.nama);
        }
        void Ke(int x,int y)
        {
            var akhir=new Vector2Int(x,y);
            for(int i=0;i<65 && Sel(transform.position)!=akhir;i++)
            {
                var langkah=rumah.denah.Berikut(Sel(transform.position),akhir);
                Jalan(langkah.x,langkah.y);
            }
            Lihat(0,8);
            Pastikan(Sel(transform.position)==akhir,"Tiba "+akhir);
        }
        Ke(3,1); Gunakan();
        Ubah(Tahap.Peta);yield return Potret("Petunjuk");Ubah(Tahap.Main);
        Ke(0,1); Gunakan();
        Lihat(90);
        var m=rumah.penjaga;
        m.Tempat(transform.position+Vector3.right*3-Vector3.up*transform.position.y);
        m.badan.rotation=Quaternion.Euler(0,-90,0);
        yield return Potret("Penyahut");
        Tembak();AturSenjata(.01f);
        Pastikan(m.lumpuh>0 && peluru==3,"Pistol melumpuhkan");
        yield return Potret("Tembakan");
        m.Rebah(8);
        Pastikan(m.lumpuh==16,"Pistol 24 detik");
        m.Rebah(16);
        Pastikan(m.lumpuh==0,"Bangkit");
        m.Tempat(Pusat(m.asal));
        AturSenjata(.55f);
        sisaPesan=0;
        foreach(int nomor in new[]{1,2,3})
        {
            var musuh=kawanan[nomor];
            musuh.Tempat(Pusat(new(1,1))-Vector3.right*1.25f);
            musuh.badan.rotation=Quaternion.Euler(0,270,0);
            Lihat(90,nomor==2?22:9);
            yield return Potret(nomor==1?"Pasien":nomor==2?"Pelacak":"Boneka");
            musuh.Tempat(Pusat(musuh.asal));
        }
        AturSenjata(1);IsiUlang();AturSenjata(2);
        Pastikan(peluru==4 && cadangan==3,"Isi ulang");
        Ke(0,3);Gunakan();
        Ke(0,5);Gunakan();
        Ke(6,3);Gunakan();
        yield return Potret("Catatan");
        Ubah(Tahap.Main);
        Ke(3,5);Gunakan();
        Physics.SyncTransforms();
        Ke(2,7);Gunakan();
        Ke(4,7);Gunakan();
        yield return Potret("Peti");
        kode="111";CobaKode();Pastikan(!kuningan,"Sandi salah");
        kode="317";CobaKode();
        Ke(3,8);Gunakan();
        Ke(7,10);Gunakan();
        Lihat(270);
        yield return Potret("Gudang");
        Tembak();Pastikan(isi[2]==1,"Senapan");
        Ke(4,12);Gunakan();
        Ke(0,11);Gunakan();
        Ke(3,0);Lihat(180);Gunakan();
        Ke(9,5);Gunakan();
        Ke(9,3);Gunakan();
        yield return Potret("Radio");
        JawabRadio(true);Pastikan(!siaran,"Suara tiruan");
        JawabRadio(false);
        Ke(12,4);Lihat(0);sisaPesan=0;
        yield return Potret("Klinik");
        Ke(12,6);Lihat(90,14);yield return Potret("Bangsal");
        Ke(14,8);Lihat(180);sisaPesan=0;yield return Potret("Sari");
        Ke(14,7);Gunakan();
        Ke(12,13);Gunakan();
        Ke(14,15);Lihat(90);sisaPesan=0;yield return Potret("Mira");
        Ke(15,15);Gunakan();
        Ke(18,15);Lihat(180);yield return Potret("Sayap");
        Ke(29,15);Gunakan();
        Ke(29,8);Gunakan();
        Pastikan(kartu && katup,"Akses isolasi");
        Physics.SyncTransforms();
        Ke(34,0);Gunakan();
        Ke(34,14);Lihat(0);yield return Potret("Bayu");
        Ke(34,15);Gunakan();
        Ubah(Tahap.Peta);yield return Potret("Peta");
        Ubah(Tahap.Tas);yield return Potret("Tas");
        Ubah(Tahap.Main);
        Ke(15,1); Gunakan();
        Pastikan(tahap==Tahap.Garasi,"Tempat evakuasi");

        foreach(var musuh in kawanan) musuh.Jatuh(150);
        for(int i=0;i<2000 && Selamat<6;i++) Ancaman(.05f);
        Pastikan(Selamat==6,"Enam penyintas tiba");
        yield return Potret("Garasi");
        for(int i=0;i<3;i++)
        {
            Ubah(Tahap.Garasi);Berangkat(i);
            Pastikan(penumpang==(i==0?1:i==1?3:6),"Kapasitas "+i);
        }
        yield return Potret("Epilog");Lanjut();Lanjut();yield return Potret("Akhir");
        Ubah(Tahap.Main);
        var o=orang[0];
        o.aman=false;o.badan.gameObject.SetActive(true);
        o.Tempat(Pusat(new(14,1)));
        amanAwal=0;m.Rebah(160);m.tenang=0;m.curiga=1;m.Tempat(o.badan.position+Vector3.forward*.4f);
        for(int i=0;i<4;i++){m.jeda=0;o.Tempat(Pusat(new(14,1)));Ancaman(.01f);}
        Pastikan(o.nyawa==0,"Penyintas bisa gugur");
        m.Tempat(Pusat(garasi)+Vector3.forward);
        m.jeda=kebal=0;Ancaman(.01f);
        Pastikan(nyawa<100,"Arif terluka");Rawat();Pastikan(nyawa==100,"P3K");
        PilihAlat(3);Lihat(0);Tembak();Pastikan(m.lumpuh>0,"Pisau");
        Pastikan(m.lumpuh==14,"Pisau 14 detik");m.Rebah(15);m.tenang=0;m.curiga=1;m.jeda=kebal=0;nyawa=1;Ancaman(.01f);
        Pastikan(tahap==Tahap.Serang,"Serangan terakhir");
        yield return Potret("Serangan");
        Ubah(Tahap.Kalah);
        yield return Potret("Kalah");
        Mulai();
        Lanjut();Lanjut();Lanjut();
        Pastikan(!Physics.Raycast(transform.position,Vector3.forward,.1f),"Serambi terbuka");
        Pastikan(Physics.Linecast(Pusat(rumah.gudang)+Vector3.up,Pusat(new(3,6))+Vector3.up),"Gudang masih terkunci");
        aktif=true;
        m=rumah.penjaga;
        m.Tempat(Pusat(new(3,1)));
        m.badan.rotation=Quaternion.Euler(0,180,0);
        amanAwal=0;
        float sebelum=Jarak(transform.position,m.badan.position);
        for(int i=0;i<20;i++) Ancaman(.025f);
        Pastikan(!m.memburu && m.curiga>0,"Belum mengejar seketika");
        for(int i=0;i<100;i++) Ancaman(.025f);
        Pastikan(Jarak(transform.position,m.badan.position)<sebelum,"Monster mengejar");
        sembunyi=true;
        for(int i=0;i<80;i++) Ancaman(.025f);
        Pastikan(!m.memburu && m.tenang>0,"Kehilangan jejak");
        Mulai();
        Pastikan(nyawa==100 && !pistol && Selamat==0 && tahap==Tahap.Prolog,"Mulai ulang bersih");
        Screen.SetResolution(Display.main.systemWidth,Display.main.systemHeight,FullScreenMode.FullScreenWindow);
        yield return new WaitForSecondsRealtime(1);
        Pastikan(Screen.fullScreen && Screen.fullScreenMode==FullScreenMode.FullScreenWindow,"Layar penuh tanpa bingkai");
        Debug.Log("UJI SELESAI");
        Application.Quit();
    }
}
