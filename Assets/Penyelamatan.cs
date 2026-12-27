using UnityEngine;
using static Denah;

public partial class Permainan
{
    void AturPatroli()
    {
        kawanan[0].Jalur(new(6,3),new(4,1),new(0,1),new(0,5),new(6,5));
        kawanan[1].Jalur(new(0,10),new(2,10),new(2,13),new(0,13));
        kawanan[2].Jalur(new(16,9),new(12,9),new(12,4),new(16,4));
        kawanan[3].Jalur(new(9,9),new(11,9),new(11,13),new(9,13));
        kawanan[4].Jalur(new(14,9),new(14,7),new(14,9),new(11,9));
        kawanan[5].Jalur(new(2,14),new(2,12),new(6,12),new(5,14));
        kawanan[6].Jalur(new(16,15),new(11,15),new(11,13),new(16,13));
        kawanan[7].Jalur(new(12,7),new(12,4),new(12,7),new(7,7));
        kawanan[8].Jalur(new(26,6),new(26,4),new(22,4),new(22,6));
        kawanan[9].Jalur(new(26,12),new(26,14),new(24,14),new(24,12),new(24,15),new(26,15),new(26,12),new(28,12));
        kawanan[10].Jalur(new(34,4),new(34,6),new(32,6),new(32,4));
        kawanan[11].Jalur(new(28,15),new(28,12),new(30,14),new(31,15));
        kawanan[12].Jalur(new(0,23),new(2,23),new(2,17),new(0,17));
        kawanan[13].Jalur(new(8,23),new(8,25),new(16,25),new(16,23));
        kawanan[14].Jalur(new(24,19),new(22,19),new(22,23),new(20,23),new(20,25),new(24,25),new(24,23),new(26,23),new(26,21),new(24,21));
        kawanan[15].Jalur(new(30,21),new(30,23),new(28,23),new(28,21));
    }

    bool DiGudang(Vector2Int sel)=>sel.y<16 && sel.y>=6 && sel.x<=6 || sel.x==7 && sel.y==10;

    void Ancaman(float detik)
    {
        bahaya=kecurigaan=0;
        peringatan="";
        foreach(var o in orang)
        {
            if(o.nyawa==0){o.Rebah(detik);continue;}
            if(o.aman) continue;
            if(!o.ikut)
            {
                var arahLihat=transform.position-o.badan.position;
                arahLihat.y=0;
                bool dekatPemain=arahLihat.magnitude<7 && !Physics.Linecast(transform.position,o.badan.position+Vector3.up);
                if(dekatPemain && arahLihat.magnitude>.2f)
                    o.badan.rotation=Quaternion.RotateTowards(o.badan.rotation,Quaternion.LookRotation(arahLihat),detik*140);
                o.Aksi(dekatPemain && (waktu+o.asal.x)%5<2?"sapa":"diam");
                continue;
            }
            if(o.salam>0)
            {
                o.salam-=detik;
                o.Aksi("tunjuk");
                continue;
            }
            if(Sel(o.badan.position)==garasi)
            {
                o.aman=true;
                o.badan.gameObject.SetActive(false);
                Pesan(o.nama+" sudah di garasi. "+Selamat+" orang menunggu.");
            }
            else o.Jalan(rumah.denah,Pusat(garasi),detik*o.cepat);
        }
        foreach(var m in kawanan)
        {
            if(m.lumpuh>0){m.Rebah(detik);continue;}
            var posisi=m.badan.position;
            bool gudangTertutup=!pintuGudang && DiGudang(Sel(posisi));
            m.tenang=Mathf.Max(0,m.tenang-detik);
            if(!aktif || gudangTertutup || amanAwal>0 || m.tenang>0)
            {
                m.Patroli(rumah.denah,detik);
                continue;
            }
            if(m.memburu && (m.pengejaran>=BatasKejar || m.ingatan<=0))
            {
                m.Reda(tingkat==Tingkat.Mudah?13:tingkat==Tingkat.Sulit?6:9);
                continue;
            }
            m.ingatan-=detik;
            m.jeda-=detik;
            var mataMusuh=posisi+Vector3.up*m.tinggi*.76f;
            float jarak=Jarak(posisi,transform.position);
            float jangkauan=m.memburu?10:m.jenis=="dog"?7:senter.enabled?8:3.6f;
            bool depan=jarak<2.4f || Vector3.Dot(m.badan.forward,(tubuh.transform.position-posisi).normalized)>.22f;
            bool melihat=!sembunyi && jarak<jangkauan && (depan || m.memburu) &&
                !Physics.Linecast(transform.position,mataMusuh);
            var target=tubuh.transform.position;
            Arwah korban=null;
            float dekat=melihat?jarak:5;
            foreach(var o in orang)
            {
                if(!o.ikut || o.aman || o.nyawa==0) continue;
                float selisih=Jarak(posisi,o.badan.position);
                if(selisih>=dekat || Physics.Linecast(mataMusuh,o.badan.position+Vector3.up)) continue;
                korban=o;
                dekat=selisih;
                target=o.badan.position;
            }
            bool tampak=korban!=null || melihat;
            if(m.memburu) m.pengejaran+=detik;
            else
            {
                m.curiga=Mathf.Clamp01(m.curiga+(tampak?detik/WaktuCuriga:-detik*1.4f));
                if(tampak && m.curiga<1)
                {
                    if(m.curiga>kecurigaan && (melihat || jarak<12))
                    {
                        kecurigaan=m.curiga;
                        peringatan=korban!=null?korban.nama+" terlihat":m.nama+" mulai curiga. Putus pandangan.";
                    }
                    m.Aksi("diam");
                    continue;
                }
                if(tampak) m.memburu=true;
            }
            if(tampak)
            {
                if(melihat) bahaya=Mathf.Max(bahaya,Mathf.Clamp01(1-jarak/9));
                m.tujuan=Sel(target);
                m.ingatan=1.8f;
                if(!m.suara.isPlaying && dekat<7) m.suara.Play();
                if(dekat<1.22f)
                {
                    var hadap=target-posisi;
                    hadap.y=0;
                    if(hadap.sqrMagnitude>.001f) m.badan.rotation=Quaternion.LookRotation(hadap);
                    m.Aksi("serang");
                    if(m.jeda>0) continue;
                    m.jeda=1.9f;
                    if(korban!=null)
                    {
                        korban.nyawa=Mathf.Max(0,korban.nyawa-(tingkat==Tingkat.Mudah?15:tingkat==Tingkat.Sulit?34:25));
                        if(korban.nyawa==0)
                        {
                            korban.Jatuh(99999);
                            korban.badan.GetComponent<Light>().enabled=false;
                        }
                        Pesan(korban.nama+(korban.nyawa==0?" gugur di lorong.":" diserang! Lindungi dia."));
                    }
                    else if(kebal<=0)
                    {
                        nyawa=Mathf.Max(0,nyawa-(tingkat==Tingkat.Mudah?20:tingkat==Tingkat.Sulit?42:m.jenis=="dog"?25:34));
                        kebal=1.7f;
                        tenaga=Mathf.Max(.48f,tenaga);
                        efek.PlayOneShot(pecah,.64f);
                        if(nyawa==0)
                        {
                            efek.PlayOneShot(m.suara.clip,.92f);
                            penyebab=m.nama;
                            var wajah=posisi+Vector3.up*m.tinggi*.84f;
                            transform.position=wajah+m.badan.forward*.62f;
                            transform.LookAt(wajah);
                            mata.fieldOfView=49;
                            jedaSerang=.93f;
                            Ubah(Tahap.Serang);
                            return;
                        }
                    }
                    continue;
                }
                if(dekat<3.7f){m.Jalan(rumah.denah,target,detik*m.cepat,true);continue;}
            }
            if(m.ingatan<=0 || !pintuGudang && DiGudang(m.tujuan) ||
                !katup && "YQ".Contains(rumah.denah.Isi(m.tujuan).ToString()))
                m.Patroli(rumah.denah,detik);
            else m.Jalan(rumah.denah,Pusat(m.tujuan),detik*m.cepat);
        }
        bahaya=Mathf.Max(bahaya,kebal*.54f);
    }

    bool Siap=>Selamat>0 || orang.TrueForAll(o=>o.nyawa==0);

    void Berangkat(int nomor)
    {
        if(!Siap || !putus || !kuningan || nomor==2 && !siaran) return;
        kendaraan=nomor;
        penumpang=Mathf.Min(Selamat,nomor==0?1:nomor==1?3:orang.Count);
        panel=0;
        if(nomor==1) Bicara(5);
        Ubah(Tahap.Tamat);
    }

    void Lanjut()
    {
        if(++panel<3) return;
        if(tahap==Tahap.Tamat) Menu();
        else Ubah(Tahap.Main);
    }
}
