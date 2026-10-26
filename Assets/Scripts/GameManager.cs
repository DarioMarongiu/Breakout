using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{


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
    }

    public void LoseLife()
    {

        lives--;
        
        if (lives == 0)
        {
            NewGame();
        }
    }

    public void HitBrick(Brick brick)
    {
        score = score + brick.points;

        brick.Hit();
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
