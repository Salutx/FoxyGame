using UnityEngine;
using UnityEngine.SceneManagement;

public class EndGameManager : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            GameManager.instance.points = 0;
            GameManager.instance.lives = 3;
            SceneManager.LoadScene("Level1");
            AudioManager.instance.PlayFaseMusic();
        }
    }
}