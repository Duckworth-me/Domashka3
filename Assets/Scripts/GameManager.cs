using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    private bool gameEnded = false;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Time.timeScale = 1f;
    }

    public void GameOver()
    {
        if (gameEnded) return;
        gameEnded = true;

        Debug.Log("GAME OVER! R to restart.");
        Time.timeScale = 0f;
    }

    public void Win()
    {
        if (gameEnded) return;
        gameEnded = true;

        Debug.Log("YOU WIN! R to restart.");
        Time.timeScale = 0f;
    }

    private void Update()
    {
        if (!gameEnded) return;

        var keyboard = Keyboard.current;


        if (keyboard.rKey.wasPressedThisFrame)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        if (keyboard.qKey.wasPressedThisFrame)
        {
            Application.Quit();
        }
    }
}