using UnityEngine;

public enum SpecialType { None, MultiBall, WidePaddle, SlowBall, Bomb, Gold }
public class Brick : MonoBehaviour
{

    public SpriteRenderer sr;

    public Color[] colors;

    public int healths;
    public int points = 10;

    public int rowColor;

    public SpecialType special = SpecialType.None;
    public bool IsDestroyed;

    public void Setup(int hp, int pts, SpecialType type, int row = 0)
    {
        healths = hp;
        points = pts;
        special = type;
        rowColor = row;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        colors = new Color[5]
        {
            Color.red,
            Color.yellow,
            Color.green,
            new Color(0.0f, 0.3f, 1.0f),
            Color.purple

        };

        SetColor();

    }

    // Update is called once per frame
    void Update()
    {
        if (special == SpecialType.None) return;

        float t = 0.5f + 0.5f * Mathf.Sin(Time.time * 5f);
        sr.color = Color.Lerp(SpecialColor(), Color.white, 0.5f * t);
    }

    Color SpecialColor()
    {
        switch (special)
        {
            case SpecialType.MultiBall: return Color.cyan;
            case SpecialType.WidePaddle: return Color.magenta;
            case SpecialType.SlowBall: return new Color(1f, 0.5f, 0f);
            case SpecialType.Bomb: return Color.gray;
            case SpecialType.Gold: return new Color(1f, 0.85f, 0.2f);
            default: return Color.white;

        }
    }
    void SetColor()
    {

        if (special != SpecialType.None)
        {
            sr.color = SpecialColor();
            return;
        }
        Color baseColor = colors[rowColor % colors.Length];

        sr.color = colors[healths - 1];
    }

    public void Hit()
    {

        healths--;

        if (healths == 0)
        {
            IsDestroyed = true;
            Destroy(this.gameObject);
        }

        else
        {
            SetColor();
        }
    }
}
