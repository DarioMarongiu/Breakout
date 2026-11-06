using UnityEngine;

public enum SpecialType { none, MultiBall, WidePaddle, SlowBall, Bomb, Gold }
public class Brick : MonoBehaviour
{

    public SpriteRenderer sr;

    public Color[] colors;

    public int healths;
    public int points = 10;

    public SpecialType special = SpecialType.none;
    public bool IsDestroyed;

    public void Setup(int hp, int pts, SpecialType type)
    {
        healths = hp;
        points = pts;
        special = type;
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
        sr.color = Color.Lerp(SpecialColor(), Color.white, 0.4f * t);
    }

    void SetColor()
    {
        sr.color = colors[healths - 1];
    }

    public void Hit()
    {

        healths--;

        if (healths == 0)
        {
            Destroy(this.gameObject);
        }

        else
        {
            SetColor();
        }
    }
}
