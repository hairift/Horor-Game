using UnityEngine;
using static Denah;

public partial class Permainan
{
    bool DiGudang(Vector2Int sel)=>sel.y>=6 && sel.x<=6 || sel.x==7 && sel.y==10;

    void Ancaman(float detik)
    {
        bahaya=0;
        foreach(var o in orang)
        {
            if(o.nyawa==0){o.Rebah(detik);continue;}
            if(o.aman) continue;
            if(!o.ikut)
            {
                var arahLihat=transform.position-o.badan.position;
                arahLihat.y=0;
                if(arahLihat.magnitude>.2f) o.badan.rotation=Quaternion.LookRotation(arahLihat);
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
            m.ingatan-=detik;
            m.jeda-=detik;
            var mataMusuh=posisi+Vector3.up*m.tinggi*.76f;
            float jarak=Jarak(posisi,transform.position);
            bool melihat=!sembunyi && jarak<(m.jenis=="dog"?13:senter.enabled?11:4.5f)
                && !Physics.Linecast(transform.position,mataMusuh);
            if(melihat) bahaya=Mathf.Max(bahaya,Mathf.Clamp01(1-jarak/8));
            var target=tubuh.transform.position;
            Arwah korban=null;
            float dekat=melihat?jarak:9;
            foreach(var o in orang)
            {
                if(!o.ikut || o.aman || o.nyawa==0) continue;
                float selisih=Jarak(posisi,o.badan.position);
                if(selisih>=dekat || Physics.Linecast(mataMusuh,o.badan.position+Vector3.up)) continue;
                korban=o;
                dekat=selisih;
                target=o.badan.position;
            }
            if(korban!=null || melihat)
            {
                m.tujuan=Sel(target);
                m.ingatan=3;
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
        penumpang=Mathf.Min(Selamat,nomor==0?1:nomor==1?3:4);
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
