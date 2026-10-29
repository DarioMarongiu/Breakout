
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class GameManager : MonoBehaviour
{
    public Image heart1;
    public Image heart2;
    public Image heart3;

    public TextMeshProUGUI scoreText;

    public int score = 0;
    public int lives = 3;
    public int level = 1;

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

        LoadLevel(1);

    }

    void LoadLevel(int setLevel)
    {
        level = setLevel;

        SceneManager.LoadScene("Level " + level);

        UpdateHearts();
        UpdateScore();
    }

    public void LoseLife()
    {

        lives--;

        UpdateHearts();


        if (lives == 0)
        {
            NewGame();
        }
    }

    public void HitBrick(Brick brick)
    {
        score = score + brick.points;

        UpdateScore();

        brick.Hit();
    }
    // Update is called once per frame
    void Update()
    {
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
