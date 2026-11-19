using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using Unity.VisualScripting;
using UnityEngine;

public class LevelGenerator : MonoBehaviour
{

    public GameObject brickPrefab;
    public Transform brickParent;
    public int columns = 10;
    public Vector2 spacing = new Vector2(1.2f, 0.5f);
    public Vector2 origin = new Vector2(0f, 4f);

    [Range(0f, 0.5f)] public float baseSpecialChance = 0.16f;

    const int PatternCount = 11;

    static readonly string[] HeartMask =
    {
        ".XXX..XXX.",
        "XXXXXXXXXX",
        "XXXXXXXXXX",
        "XXXXXXXXXX",
        ".XXXXXXXX.",
        "..XXXXXX..",
        "...XXXX...",
        "....XX...."
    };

    void Awake()
    {
        int level = 1;

        GameObject gm = GameObject.Find("GameManager");
        if (gm != null) level = gm.GetComponent<GameManager>().level;

        Generate(level, GameSettings.specialMode);

    }

    public int Generate(int level, bool specialMode)
    {
        int pattern = (level - 1) % PatternCount;

        bool useRandom = (level - 1) / PatternCount >= 1 && level % 2 == 1; ;

        int rows = Mathf.Min(5 + (level - 1) / 3, 9);
        if (!useRandom) rows = PatternRows(pattern, rows);

        System.Random rng = new System.Random(level * 7919);

        bool[,] mask = new bool[rows, columns];
        int count = 0;

        for (int r = 0; r < rows; r++)
        {
            if (useRandom)
            {
                for (int c = 0; c <= (columns - 1) / 2; c++)
                {
                    bool v = rng.NextDouble() < 0.68;
                    mask[r, c] = v;
                    mask[r, columns - 1 - c] = v;
                }
            }

            else
            {
                for (int c = 0; c < columns; c++)
                {
                    mask[r, c] = Filled(pattern, r, c, rows);
                }
            }
        }

        for (int r = 0; r < rows; r++)
            for (int c = 0; c < columns; c++)
                if (mask[r, c]) count++;


        if ( count < 6)
        {
            for (int c = 0; c < columns; c++) mask[0, c] = true;
        }

        float p3 = level >= 8 ? Mathf.Min(0.05f * (level - 7), 0.35f) : 0f;
        float p2 = level >= 4 ? Mathf.Min(0.07f * (level - 3), 0.5f) : 0f;
        float specialChance = Mathf.Min(baseSpecialChance + level * 0.008f, 0.3f);

        List<Brick> bricks = new List<Brick>();

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < columns; c++)
            {
                if (!mask[r, c]) continue;

                float x = origin.x + (c - (columns - 1) / 2f) * spacing.x;
                float y = origin.y - r * spacing.y;

                GameObject go = Instantiate(brickPrefab, new Vector3(x, y, 0f), Quaternion.identity, brickParent);
                go.name = "Brick";   

                Brick brick = go.GetComponent<Brick>();

                int maxHp = Mathf.Min(2 + (level - 1) / 4, 5);
                int hp = 1 + (r % maxHp);

                if (specialMode && Random.value < specialChance)
                {
                    SpecialType type = PickSpecial();
                    brick.Setup(1, PointsFor(type), type);
                }

                else
                {
                    brick.Setup(hp, 10, SpecialType.None);
                }

                bricks.Add(brick);
            }
        }

        if (specialMode && bricks.Count >= 6)
        {
            int have = 0;
            foreach (Brick b in bricks) if (b.special != SpecialType.None) have++;

            int guard = 0;
            while (have < 2 && guard++ < 60)
            {
                Brick pick = bricks[Random.Range(0, bricks.Count)];
                if (pick.special == SpecialType.None)
                {
                    SpecialType type = PickSpecial();
                    pick.Setup(1, PointsFor(type), type);
                    have++;
                }
            }
        }

        return bricks.Count;
    }

    int PatternRows(int pattern, int defaultRows)
    {
        switch (pattern)
        {
            case 2: return Mathf.Max(4, columns / 2);
            case 4: return 7;
            case 6: return 7;
            case 7: return 8;
            case 8: return 8;
            case 9: return 8;
            default: return defaultRows;
        }
    }

    bool Filled(int pattern, int r, int c, int rows)
    {
        float u = ((c + 0.5f) / columns) * 2f - 1f;

        switch (pattern)
        {
            case 0: // righe piene
                return true;

            case 1: // scacchiera
                return (r + c) % 2 == 0;

            case 2: // piramide
                return Mathf.Abs(u) <= (r + 1f) / rows + 0.0001f;

            case 3: // colonne
                return c % 3 != 1;

            case 4: // diamante
                return Mathf.Abs(u) + Mathf.Abs(r - (rows - 1) / 2f) / (rows / 2f) <= 1f;

            case 5: // diagonali
                return (c + r) % 4 < 2;

            case 6: // cornice con blocco centrale
                return r == 0 || r == rows - 1 || c == 0 || c == columns - 1
                       || (r >= 2 && r <= rows - 3 && Mathf.Abs(u) <= 0.4f);

            case 7: // onde
                float y = (rows - 1) / 2f + Mathf.Sin(c * 0.9f) * (rows / 2f - 1f);
                return Mathf.Abs(r - y) <= 1.1f;

            case 8: // cuore (usa il disegno HeartMask)
                int mc = Mathf.Min(9, c * 10 / columns);
                return HeartMask[r][mc] == 'X';

            case 9: // clessidra
                float cr = (rows - 1) / 2f;
                return Mathf.Abs(u) <= Mathf.Abs(r - cr) / cr * 0.9f + 0.1f;

            default: // strisce
                return r % 2 == 0 || c % 2 == 0;
        }
    }

    SpecialType PickSpecial()
    {
        int roll = Random.Range(0, 86);

        if ((roll -= 22) < 0) return SpecialType.MultiBall;
        if ((roll -= 20) < 0) return SpecialType.WidePaddle;
        if ((roll -= 14) < 0) return SpecialType.SlowBall;
        if ((roll -= 18) < 0) return SpecialType.Bomb;
        return SpecialType.Gold;
    }

    int PointsFor(SpecialType type)
    {
        return type == SpecialType.Gold ? 150 : 50;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
