using UnityEngine;


public class Ball : MonoBehaviour
{

    public Rigidbody2D rb2d;
    public GameManager manager;
    public float speed;
    public Vector2 direction;
    public float angleEffect;
    public Vector3 initialPosition;

    public bool isClone;
    bool dying;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        if (isClone) return;

        manager = GameObject.Find("GameManager").GetComponent<GameManager>();
        initialPosition = this.transform.position;
        LaunchBall();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void LaunchBall()
    {

        this.gameObject.GetComponent<SpriteRenderer>().enabled = true;

        float x = Random.Range(-1.0f, 1.0f);
        float y = -1.0f;

        direction = new Vector2(x, y);

        direction = direction.normalized;

        rb2d.AddForce(direction * speed);
    }

    void ResetBall()
    {
        this.gameObject.GetComponent<SpriteRenderer>().enabled = false;

        rb2d.linearVelocity = Vector2.zero;
        rb2d.transform.position = initialPosition;

        Invoke("LaunchBall", 3f);
    }

    public void SpawnExtraBalls(int count)
    {
        Vector2 v = rb2d.linearVelocity;
        if (v.sqrMagnitude < 0.01f) return;

        float[] angles = { -25f, 25f };

        for (int i = 0; i < count && i < angles.Length; i++)
        {
            Ball clone = Instantiate(this, transform.position, Quaternion.identity);
            clone.isClone = true;
            clone.manager = manager;
            clone.initialPosition = initialPosition;
            clone.rb2d.linearVelocity = Quaternion.Euler(0f, 0f, angles[i]) * v;

            Transform trail = clone.transform.Find("TrailCyan");
            if (trail != null) trail.gameObject.SetActive(true);

        }
    }

    public void SetSlowTrail(bool on)
    {
        Transform trail = transform.Find("TrailOrange");
        if (trail != null) trail.gameObject.SetActive(on);
    }

    public void ScaleVelocity(float factor)
    {
        rb2d.linearVelocity = rb2d.linearVelocity * factor;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        switch (collision.gameObject.name)
        {
            case "Bottom Wall":

                int ballsAlive = 0;
                foreach (Ball other in FindObjectsByType<Ball>())
                {
                    if (!other.dying) ballsAlive++;
                }

                if (ballsAlive > 1)
                {
                    dying = true;
                    Destroy(this.gameObject);
                    break;
                }
                ResetBall();
                manager.LoseLife();

                Debug.Log("Bottom Wall hit");
                break;

            case "Paddle":

                float xoffset = this.transform.position.x - collision.transform.position.x;
                float currentSpeed = rb2d.linearVelocity.magnitude;

                rb2d.linearVelocity = new Vector2(rb2d.linearVelocity.x + (xoffset * angleEffect), rb2d.linearVelocity.y);

                rb2d.linearVelocity = rb2d.linearVelocity.normalized;
                rb2d.linearVelocity = rb2d.linearVelocity * currentSpeed;
        
                Debug.Log("Paddle hit");
                break;

            case "Brick":

                manager.HitBrick(collision.gameObject.GetComponent<Brick>());

                Debug.Log("Brick hit");
                break;


        }
    }
}
