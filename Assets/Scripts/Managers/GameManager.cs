using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int points = 0;
    public int lives = 3;
    public int currentLevel = 1;
    public int currentLevelPoints = 0;
    public int pointsAtLevelStart = 0;
    public int totalLevels = 3;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name.StartsWith("Level"))
        {
            pointsAtLevelStart = points;
            currentLevelPoints = 0;
        }
    }

    public void AddPoints(int amount)
    {
        points += amount;
        currentLevelPoints += amount;
        HUDManager.instance.UpdatePoints(points);
    }

    public void ResetPoints()
    {
        points = 0;
        currentLevelPoints = 0;
        HUDManager.instance.UpdatePoints(points);
    }

    public void ResetLives()
    {
        lives = 3;
        HUDManager.instance.UpdateLives(lives);
    }

    public void ResetGame()
    {
        ResetPoints();
        ResetLives();
        currentLevel = 1;
        pointsAtLevelStart = 0;
    }

    public void LoseLife()
    {
        lives -= 1;
        HUDManager.instance.UpdateLives(lives);
        AudioManager.instance.PlaySFX("damage");

        if (lives <= 0)
        {
            GameOver();
        }
        else
        {
            points = pointsAtLevelStart;
            currentLevelPoints = 0;
            HUDManager.instance.UpdatePoints(points);

            SceneManager.LoadScene("Level" + currentLevel);
        }
    }

    public void NextLevel()
    {
        currentLevel++;

        if (currentLevel > totalLevels)
            SceneManager.LoadScene("EndGame");
        else
            SceneManager.LoadScene("Level" + currentLevel);
    }

    public void GameOver()
    {
        SceneManager.LoadScene("GameOver");
        AudioManager.instance.PlayGameOverMusic();
        ResetGame();
    }
}