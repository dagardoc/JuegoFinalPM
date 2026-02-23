using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public float gameDuration = 30f; // segundos para ganar

    private float timer;
    private bool gameEnded = false;

    void Start()
    {
        timer = gameDuration;
    }

    void Update()
    {
        if (gameEnded) return;

        timer -= Time.deltaTime;

        // Actualizar HUD
        FindObjectOfType<UIManager>().UpdateTimer(timer);

        if (timer <= 0)
        {
            WinGame();
        }
    }

    void WinGame()
    {
        gameEnded = true;
        SceneManager.LoadScene("WinScene");
    }

    public void GameOver()
    {
        if (gameEnded) return;

        gameEnded = true;
        SceneManager.LoadScene("LoseScene");
    }
}