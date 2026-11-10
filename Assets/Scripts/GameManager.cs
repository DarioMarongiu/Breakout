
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
            if (wideTimer <= 0f) RestorePaddle();
        }

        if (slowTimer > 0f)
        {
            slowTimer -= Time.deltaTime;
            if (slowTimer <= 0f)
            {
                foreach (Ball b in FindObjectsByType<Ball>()) b.ScaleVelocity(1f / slowFactor);
            }
        }
        if (GameObject.FindGameObjectsWithTag("Brick").Length == 0 && SceneManager.GetActiveScene().name.Contains("Level"))
        {
            level++;

            LoadLevel(level);
        }
    }

    public void UpdateScore()
    {
        scoreText.text = ("Score: " + score);
    }

    public void UpdateHearts()
    {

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
}
