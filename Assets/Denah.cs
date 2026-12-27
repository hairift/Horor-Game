using UnityEngine;
using System.Collections.Generic;

public sealed class Denah
{
    // Baris pertama berada di selatan. Huruf menandai isi ruangan.
    readonly string[] baris = {
        "###P#########....#.....#.....#...#Y",
        "L..F..a.A.###..X.#.###.#.###.#.###.",
        "b#k#k#s##k####.###...#...#...#...#.",
        "K..t..B##V##H#.#####.#####.#####.#.",
        ".#.#.#.##............#...H.....#...",
        "M..G..r..D##.###.#.#.#.###.###.###.",
        "###k########.E##.#.#...#...#...#...",
        "##T.C##.H....#J#.#.#####.#.#.###.##",
        "##.R.#######.#.#.#...#...#.#.Z.#..H",
        "##.#.####........###.#.###.###.###.",
        "...#...S#.#.##.#.#...#...#.....#...",
        "N#.###.##.#.##.#H#.#####.#####.#.#.",
        ".#..H..##.#.##.#.#...H...#...#...#.",
        "...##.###...I..#.#.#####.#.#.#####.",
        "##....#####.####.#.#...#...#...#...",
        "###########....U.....#.....#.W...#Q",
        "############.#####.######.#####.###",
        ".....#.......#.....#.......#.......",
        ".#.#.#.#####.#.###.#.#####.#.#####.",
        ".#.#...#...#...#...#.#..3#...#...#.",
        ".#.#####.#.#####.###.#.#.#####.#.#.",
        ".#....H..#...#...#H..#.#.....#.#...",
        ".#####.#####.#.###.###.###.#.#.###.",
        "...#...#.....#.....#...#...#...#H..",
        ".#.#.###.#######.###.###.#######.#.",
        "1..#.....2.........#.............#4"
    };
    public int Lebar=>baris[0].Length;
    public int Tinggi=>baris.Length;
    public const float Ukuran = 3.8f;
    public static readonly Vector2Int[] Arah = {Vector2Int.up,Vector2Int.right,Vector2Int.down,Vector2Int.left};

    public Vector2Int Pintu {get; private set;}
    public List<Vector2Int> Ruang {get;} = new();
    public Denah()
    {
        for(int z=0;z<baris.Length;z++)
        for(int x=0;x<baris[z].Length;x++)
        {
            var titik = new Vector2Int(x,z);
            if(!Terbuka(titik)) continue;
            Ruang.Add(titik);
            if(Isi(titik)=='P') Pintu=titik;
        }

    }
    public char Isi(Vector2Int titik) => baris[titik.y][titik.x];
    public bool Terbuka(Vector2Int titik) => titik.y>=0 && titik.y<baris.Length &&
        titik.x>=0 && titik.x<baris[titik.y].Length && Isi(titik)!='#';
    public static Vector3 Pusat(Vector2Int titik) => new Vector3(titik.x,0,titik.y)*Ukuran;
    public static Vector2Int Sel(Vector3 posisi) => new(Mathf.RoundToInt(posisi.x/Ukuran),Mathf.RoundToInt(posisi.z/Ukuran));

    // Denah tetap selama satu permainan. Simpan arah tiap persimpangan yang sudah diperiksa.
    readonly Dictionary<(Vector2Int,Vector2Int),Vector2Int> arahJalan=new();

    // Pencarian melebar dari tujuan supaya langkah pertama langsung diketahui.
    public Vector2Int Berikut(Vector2Int asal,Vector2Int tujuan)
    {
        if(asal==tujuan) return tujuan;
        if(arahJalan.TryGetValue((asal,tujuan),out var langkah)) return langkah;
        Queue<Vector2Int> antrean = new();
        HashSet<Vector2Int> lewat = new(){tujuan};
        antrean.Enqueue(tujuan);
        while(antrean.Count>0)
        {
            var kini=antrean.Dequeue();
            foreach(var arah in Arah)
            {
                var tetangga=kini+arah;
                if(!Terbuka(tetangga) || !lewat.Add(tetangga)) continue;
                arahJalan[(tetangga,tujuan)]=kini;
                if(tetangga==asal) return kini;
                antrean.Enqueue(tetangga);
            }
        }
        throw new System.InvalidOperationException("Ruangan terputus "+asal+" ke "+tujuan);
    }
}
