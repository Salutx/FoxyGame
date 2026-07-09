using UnityEngine;
using TMPro;

public class HUDManager : MonoBehaviour
{
    public static HUDManager instance;

    public TextMeshProUGUI pointsText;
    public TextMeshProUGUI livesText;

    void Start()
    {
        UpdateLives(GameManager.instance.lives);
        UpdatePoints(GameManager.instance.points);
    }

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
        }
    }

    public void UpdatePoints(int points)
    {
        pointsText.text = "Pontos: " + points;
    }

    public void UpdateLives(int lives)
    {
        livesText.text = "Vidas: " + lives;
    }
}