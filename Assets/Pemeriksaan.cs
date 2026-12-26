using System.Collections;
using UnityEngine;
using static Denah;

public partial class Permainan
{
    void JalanKe(int x,int z)
    {
        var tujuan=Pusat(new Vector2Int(x,z));
        for(int i=0;i<440;i++)
        {
            var arahJalan=tujuan-tubuh.transform.position;
            arahJalan.y=0;
            if(arahJalan.magnitude<.19f) return;
            if(aktif)
            {
                var lihat=rumah.penunggu.position-tubuh.transform.position;
                arah=Mathf.Atan2(lihat.x,lihat.z)*Mathf.Rad2Deg;
                tunduk=0;
            }
            Gerak(arahJalan.normalized,aktif && tenaga>.12f,.02f);
            Perbarui(.02f,false);
            if(tahap!=Tahap.Main) break;
        }
        throw new System.Exception("Bab "+(bab+1)+" jalur terhalang di "+tubuh.transform.position+" menuju "+tujuan+" tahap "+tahap);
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
        yield return new WaitForSecondsRealtime(4);
        yield return null;
        yield return Potret("Menu");
        kembali=Tahap.Menu;
        Ubah(Tahap.Atur);
        yield return Potret("Pengaturan");
        Ubah(Tahap.Kredit);
        yield return Potret("Kredit");
        Mulai(0);
        Ubah(Tahap.Jeda);
        yield return Potret("Jeda");
        Ubah(Tahap.Main);
        JalanKe(1,1);
        JalanKe(0,1);
        JalanKe(0,3);
        JalanKe(1,3);
        Perbarui(.02f,true);
        if(!aktif) throw new System.Exception("Gagal menjangkau jam pertama");
        arah=90;
        Pandang();
        Physics.SyncTransforms();
        yield return Potret("Penunggu");
        var sebelum=rumah.penunggu.position;
        for(int i=0;i<50;i++) Perbarui(.02f,false);
        if(Vector3.Distance(sebelum,rumah.penunggu.position)>.1f) throw new System.Exception("Penunggu tidak berhenti");
        senter.enabled=false;
        for(int i=0;i<600 && tahap==Tahap.Main;i++) Perbarui(.02f,false);
        if(tahap!=Tahap.Kalah) throw new System.Exception("Pengejaran gagal");
        yield return Potret("Kalah");
        for(int tingkat=0;tingkat<3;tingkat++)
        {
            Mulai(tingkat);
            Physics.SyncTransforms();
            Perbarui(.02f,false);
            yield return Potret("Bab"+(tingkat+1));
            // Setiap pasangan angka adalah koordinat belokan pada denah.
            string rute=tingkat switch {
                0=>"11 01 03 13 03 01 11 10",
                1=>"11 01 03 01 11 31 11 10",
                _=>"21 24 04 01 41 42 41 21 20"};
            bool pertama=true;
            foreach(var langkahUji in rute.Split(' '))
            {
                var titik=new Vector2Int(langkahUji[0]-'0',langkahUji[1]-'0');
                JalanKe(titik.x,titik.y);
                if(!rumah.jam.TryGetValue(titik,out var benda)) continue;
                var arahJam=benda.transform.position-transform.position;
                arah=Mathf.Atan2(arahJam.x,arahJam.z)*Mathf.Rad2Deg;
                tunduk=21;
                Pandang();
                Perbarui(.02f,false);
                if(pertama) yield return Potret("Jam"+(tingkat+1));
                pertama=false;
                Perbarui(.02f,true);
            }
            for(int i=0;i<10;i++) Gerak(Vector3.back,false,.02f);
            arah=180;
            tunduk=0;
            Pandang();
            Perbarui(.02f,false);
            if(tingkat==0) yield return Potret("Pintu");
            Perbarui(.02f,true);
            if(tahap!=(tingkat==2?Tahap.Tamat:Tahap.Bab)) throw new System.Exception("Gagal membuka pintu");
            yield return Potret(tingkat==2?"Tamat":"Peralihan"+tingkat);
        }
        Debug.Log("UJI SELESAI");
        Application.Quit();
    }
}
