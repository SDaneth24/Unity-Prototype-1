using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public GameObject restartButton;

    private int score = 0;
    private bool isGameOver = false;

    void Start()
    {
        Time.timeScale = 1;
        if (restartButton != null) restartButton.SetActive(false);
        UpdateScoreUI(); // Set the initial "Score: 0"
    }

    public void AddScore()
    {
        if (!isGameOver) // Don't add score if the player is dead
        {
            score++;
            UpdateScoreUI(); // This updates the text on screen!
            Debug.Log("Score: " + score);
        }
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }

    public void GameOver()
    {
        isGameOver = true;
        if (restartButton != null) restartButton.SetActive(true);
        Time.timeScale = 0;
    }

    public void RestartGame()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}