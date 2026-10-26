using UnityEngine;

public class Brick : MonoBehaviour
{

    public SpriteRenderer sr;

    public Color[] colors;

    public int healths;
    public int points = 10;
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
