using UnityEngine;
using static Denah;

public partial class Permainan
{
    bool DiGudang(Vector2Int sel)=>sel.y>=6 && sel.x<=6 || sel.x==7 && sel.y==10;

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
            if(!pintuGudang && DiGudang(Sel(posisi))) continue;
            m.tenang=Mathf.Max(0,m.tenang-detik);
            if(amanAwal>0 || m.tenang>0)
            {
                m.Aksi("diam");
                continue;
            }
            if(m.memburu && (m.pengejaran>=8 || m.ingatan<=0))
            {
                m.Reda(9);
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
                m.curiga=Mathf.Clamp01(m.curiga+(tampak?detik/2.6f:-detik*1.4f));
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
                        korban.nyawa=Mathf.Max(0,korban.nyawa-25);
                        if(korban.nyawa==0)
                        {
                            korban.Jatuh(99999);
                            korban.badan.GetComponent<Light>().enabled=false;
                        }
                        Pesan(korban.nama+(korban.nyawa==0?" gugur di lorong.":" diserang! Lindungi dia."));
                    }
                    else if(kebal<=0)
                    {
                        nyawa=Mathf.Max(0,nyawa-(m.jenis=="dog"?25:34));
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
            if(m.ingatan<=0)
            {
                if(m==rumah.penjaga)
                {
                    if(Jarak(posisi,Pusat(lintasan[patroli]))<.22f) patroli=(patroli+1)%lintasan.Length;
                    m.tujuan=lintasan[patroli];
                }
                else m.tujuan=m.asal;
            }
            if(!pintuGudang && DiGudang(m.tujuan)) m.tujuan=rumah.gudang;
            m.Jalan(rumah.denah,Pusat(m.tujuan),detik*(m.ingatan>0?m.cepat:1.35f));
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
