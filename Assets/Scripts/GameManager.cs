using UnityEngine.InputSystem;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class GameManager : MonoBehaviour
{
    public Image heart1;
    public Image heart2;
    public Image heart3;

    public Image heart4;
    public Image heart5;

    public TextMeshProUGUI scoreText;

    public int score = 0;
    public int lives = 3;
    public int level = 1;

    public int levelsForExtraLife;
    public float wideDuration = 12f;
    public float wideFactor = 1.5f;
    public float slowDuration = 10f;
    public float slowFactor = 0.65f;
    public float bombRadius = 1.6f;
    public int maxBalls = 5;

    int cleanLevelsInRow;
    bool lostLifeThisLevel;
    float wideTimer;
    float slowTimer;
    Vector3 paddleBaseScale = Vector3.one;

    public GameObject bombEffectPrefab;
    public GameObject goldTextPrefab;
    SpriteRenderer paddleSr;


    int MaxLives
    {

        get
        {

            int m = 3;
            if (heart4 != null) m++;
            if (heart5 != null) m++;
            return m;
        }
    }

    void QuitGame()
    {
        UnityEditor.EditorApplication.isPlaying = false;
    }


    void Awake()
    {
        DontDestroyOnLoad(this.gameObject);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        NewGame();
    }

    void NewGame()
    {
        score = 0;
        lives = 3;
        level = 1;

        cleanLevelsInRow = 0;
        lostLifeThisLevel = false;

        LoadLevel(1);

    }

    void LoadLevel(int setLevel)
    {
        level = setLevel;

        wideTimer = 0f;
        slowTimer = 0f;

        SceneManager.LoadScene("Level Endless");

        UpdateHearts();
        UpdateScore();
    }

    public void LoseLife()
    {

        lives--;

        lostLifeThisLevel = true;
        cleanLevelsInRow = 0;

        UpdateHearts();


        if (lives == 0)
        {
            NewGame();
        }
    }

    public void HitBrick(Brick brick)
    {

        if (brick == null || brick.IsDestroyed) return;

        score = score + brick.points;

        UpdateScore();

        brick.Hit();

        if (brick.IsDestroyed) ActivateSpecial(brick);
    }
    // Update is called once per frame
    void Update()
    {

        if (wideTimer > 0f)
        {
            wideTimer -= Time.deltaTime;

            if (paddleSr != null)
            {
                float t = 0.5f + 0.5f * Mathf.Sin(Time.time * 8f);
                paddleSr.color = Color.Lerp(Color.white, Color.red, t);

            }

            if (wideTimer <= 0f) RestorePaddle();
        }

        if (slowTimer > 0f)
        {
            slowTimer -= Time.deltaTime;
            if (slowTimer <= 0f)
            {
                foreach (Ball b in FindObjectsByType<Ball>())
                {
                    b.ScaleVelocity(1f / slowFactor);
                    b.SetSlowTrail(false);
                }
            }
        }
        if (GameObject.FindGameObjectsWithTag("Brick").Length == 0 && SceneManager.GetActiveScene().name.Contains("Level"))
        {
            LevelCompleted();

            level++;

            LoadLevel(level);
        }

        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            QuitGame();
        }
    }

    public void UpdateScore()
    {
        scoreText.text = ("Score: " + score);
    }

    public void UpdateHearts()
    {

        if (heart4 != null) heart4.enabled = lives >= 4;
        if (heart5 != null) heart5.enabled = lives >= 5;

        switch (lives)
        {
            case 3:
                heart1.enabled = true;
                heart2.enabled = true;
                heart3.enabled = true;
                break;

            case 2:
                heart1.enabled = true;
                heart2.enabled = true;
                heart3.enabled = false;
                break;

            case 1:
                heart1.enabled = true;
                heart2.enabled = false;
                heart3.enabled = false;
                break;

            case 0:
                heart1.enabled = false;
                heart2.enabled = false;
                heart3.enabled = false;
                break;
        }
    }

    void LevelCompleted()
    {
    
        if (!lostLifeThisLevel)
        {
            cleanLevelsInRow++;

            if (cleanLevelsInRow>= levelsForExtraLife)
            {
                cleanLevelsInRow = 0;
                if (lives < MaxLives) lives++;
            }
        }

        else
        {
            cleanLevelsInRow = 0;
        }

        lostLifeThisLevel = false;
    }

    void ActivateSpecial(Brick brick)
    {

        Debug.Log("Potere attivato: " + brick.special);

        Vector3 pos = brick.transform.position;

        switch (brick.special)
        {
            case SpecialType.MultiBall: SpawnExtraBalls(); break;
            case SpecialType.WidePaddle: StartWide(); break;
            case SpecialType.SlowBall: StartSlow(); break;
            case SpecialType.Bomb:if (bombEffectPrefab != null) Instantiate(bombEffectPrefab, pos, Quaternion.identity);
                Explode(pos);
                break; 
            case SpecialType.Gold: if (goldTextPrefab != null) Instantiate(goldTextPrefab, pos + Vector3.up * 0.4f, Quaternion.identity);break;
        }
    }

    void SpawnExtraBalls()
    {
        Ball[] balls = FindObjectsByType<Ball>();
        if (balls.Length >= maxBalls) return;

        foreach (Ball b in balls)
        {
            if (b.rb2d.linearVelocity.sqrMagnitude > 0.01f)
            {
                b.SpawnExtraBalls(2);
                break;
            }
        }
    }

    void StartWide()
    {
        Paddle p = FindAnyObjectByType<Paddle>();

        if (p == null)
        {
            Debug.LogError("Error: Paddle not Found");
            return;
        }

        if (wideTimer <= 0f)
        {
            paddleBaseScale = p.transform.localScale;

            paddleSr = p.GetComponent<SpriteRenderer>();

            if (paddleSr == null)
            {
                Debug.LogError("SpriteRenderer is Missing");
                return;
            }

            p.transform.localScale = new Vector3(
                paddleBaseScale.x * wideFactor,
                paddleBaseScale.y,
                paddleBaseScale.z
            );
        }

        wideTimer = wideDuration;
    }

    void StartSlow()
    {
        if (slowTimer <= 0f)
        {
            foreach (Ball b in FindObjectsByType<Ball>())
            {
                b.ScaleVelocity(slowFactor);
                b.SetSlowTrail(true);
            }
                
        }

        slowTimer = slowDuration; 
    }

    void Explode(Vector3 center)
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(center, bombRadius);

        foreach (Collider2D h in hits)
        {
            Brick b = h.GetComponent<Brick>();

            while (b != null && !b.IsDestroyed) HitBrick(b);
        }
    }

    void RestorePaddle()
    {
        Paddle p = FindAnyObjectByType<Paddle>();
        if (p != null) p.transform.localScale = paddleBaseScale;

        if (paddleSr != null) paddleSr.color = Color.white;
    }    

    void ClearEffects()
    {
        if (wideTimer > 0f) RestorePaddle();
        wideTimer = 0f;
        slowTimer = 0f; 

        foreach (Ball b in FindObjectsByType<Ball>())
        {
            b.SetSlowTrail(false);
        }
    }
}
