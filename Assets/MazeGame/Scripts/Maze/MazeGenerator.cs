using System.Collections.Generic;
using UnityEngine;


public class MazeGenerator
{
    static readonly Vector2Int[] CarveDirections =
    {
        new Vector2Int(2, 0),
        new Vector2Int(-2, 0),
        new Vector2Int(0, 2),
        new Vector2Int(0, -2)
    };

    static readonly Vector2Int[] NeighborDirections =
    {
        new Vector2Int(1, 0),
        new Vector2Int(-1, 0),
        new Vector2Int(0, 1),
        new Vector2Int(0, -1)
    };

    bool[,] visited;
    GameObject[,] grid;
    GameObject wallPrefab;
    int size;
    Vector3 offset;

    public int Size => size;
    public Vector3 Offset => offset;
    public GameObject[,] Grid => grid;

    /// <summary>
    /// Mevcut labirent duvarlarını ve grid verisini bellekten temizler.
    /// </summary>
    public void Clear()
    {
        if (grid != null)
        {
            for (int x = 0; x < grid.GetLength(0); x++)
            {
                for (int z = 0; z < grid.GetLength(1); z++)
                {
                    if (grid[x, z] != null)
                        Object.Destroy(grid[x, z]);
                }
            }
        }

        grid = null;
        visited = null;
    }

    /// <summary>
    /// Verilen boyut ve ofset ile yeni bir labirent oluşturur.
    /// </summary>
    public void Generate(int mazeSize, Vector3 mazeOffset, GameObject prefab)
    {
        size = mazeSize;
        offset = mazeOffset;
        wallPrefab = prefab;

        visited = new bool[size, size];
        grid = new GameObject[size, size];

        for (int x = 0; x < size; x++)
        {
            for (int z = 0; z < size; z++)
            {
                Vector3 pos = CellToWorld(x, z, 0.5f);
                grid[x, z] = Object.Instantiate(wallPrefab, pos, Quaternion.identity);
            }
        }

        Carve(1, 1);
    }

    /// <summary>
    /// Labirentin dış kenarındaki açık (duvarsız) hücreleri listeler; çıkış için kullanılır.
    /// </summary>
    public List<Vector2Int> GetBorderOpenCells()
    {
        var candidates = new List<Vector2Int>();

        for (int i = 1; i < size - 1; i++)
        {
            if (grid[1, i] == null) candidates.Add(new Vector2Int(0, i));
            if (grid[size - 2, i] == null) candidates.Add(new Vector2Int(size - 1, i));
            if (grid[i, 1] == null) candidates.Add(new Vector2Int(i, 0));
            if (grid[i, size - 2] == null) candidates.Add(new Vector2Int(i, size - 1));
        }

        return candidates;
    }

    /// <summary>
    /// Belirtilen hücredeki duvarı yok eder ve grid referansını temizler.
    /// </summary>
    public void DestroyWallAt(int x, int z)
    {
        if (grid == null || grid[x, z] == null)
            return;

        Object.Destroy(grid[x, z]);
        grid[x, z] = null;
    }

    /// <summary>
    /// Grid koordinatını dünya pozisyonuna çevirir.
    /// </summary>
    public Vector3 CellToWorld(int x, int z, float y)
    {
        return new Vector3(x, y, z) + offset;
    }

    /// <summary>
    /// Verilen başlangıç noktasından BFS ile en yakın boş (oynanabilir) hücreyi bulur.
    /// </summary>
    public Vector2Int FindNearestFreeCell(Vector2Int start)
    {
        var queue = new Queue<Vector2Int>();
        var visitedCells = new HashSet<Vector2Int>();

        queue.Enqueue(start);
        visitedCells.Add(start);

        while (queue.Count > 0)
        {
            Vector2Int cell = queue.Dequeue();

            if (IsFree(cell))
                return cell;

            foreach (Vector2Int dir in NeighborDirections)
            {
                Vector2Int next = cell + dir;

                if (!visitedCells.Contains(next) && IsInsidePlayableArea(next))
                {
                    queue.Enqueue(next);
                    visitedCells.Add(next);
                }
            }
        }

        return start;
    }

    /// <summary>
    /// Hücrenin oynanabilir alan içinde ve duvarsız olduğunu kontrol eder.
    /// </summary>
    public bool IsFree(Vector2Int cell)
    {
        return IsInsidePlayableArea(cell) && grid[cell.x, cell.y] == null;
    }

    /// <summary>
    /// Labirent boyutuna göre merkez hücre ofsetini hesaplar.
    /// </summary>
    public static Vector3 CalculateOffset(int mazeSize)
    {
        return new Vector3(-(mazeSize - 1) / 2f, 0f, -(mazeSize - 1) / 2f);
    }

    /// <summary>
    /// DFS ile labirent koridorlarını oyarak duvarları kaldırır.
    /// </summary>
    void Carve(int x, int z)
    {
        visited[x, z] = true;
        DestroyWallAt(x, z);

        Vector2Int[] dirs = (Vector2Int[])CarveDirections.Clone();
        Shuffle(dirs);

        foreach (Vector2Int d in dirs)
        {
            int nx = x + d.x;
            int nz = z + d.y;

            if (IsValidCarveTarget(nx, nz) && !visited[nx, nz])
            {
                DestroyWallAt(x + d.x / 2, z + d.y / 2);
                Carve(nx, nz);
            }
        }
    }

    /// <summary>
    /// Oyma algoritması için hücrenin geçerli sınır içinde olup olmadığını kontrol eder.
    /// </summary>
    bool IsValidCarveTarget(int x, int z)
    {
        return x > 0 && z > 0 && x < size - 1 && z < size - 1;
    }

    /// <summary>
    /// Oyuncu spawn ve BFS için hücrenin oynanabilir sınırlar içinde olup olmadığını kontrol eder.
    /// </summary>
    bool IsInsidePlayableArea(Vector2Int cell)
    {
        return cell.x > 0 && cell.y > 0 && cell.x < size - 1 && cell.y < size - 1;
    }

    /// <summary>
    /// Yön dizisini rastgele karıştırarak labirentin her seferinde farklı olmasını sağlar.
    /// </summary>
    static void Shuffle(Vector2Int[] arr)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            Vector2Int temp = arr[i];
            int r = Random.Range(i, arr.Length);
            arr[i] = arr[r];
            arr[r] = temp;
        }
    }
}
