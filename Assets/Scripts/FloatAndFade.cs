using TMPro;
using UnityEngine;

public class FloatAndFade : MonoBehaviour
{

    public float speed = 1.2f;
    public float lifetime = 1f;


    TextMeshPro tmp;
    float time;
    
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        tmp = GetComponent<TextMeshPro>();
        Destroy(gameObject, lifetime);
    }

    // Update is called once per frame
    void Update()
    {
        time += Time.deltaTime;
        transform.position += Vector3.up * speed * Time.deltaTime;

        Color c = tmp.color;
        c.a = 1f - time / lifetime;
        tmp.color = c;
    }
}
