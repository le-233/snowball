using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{
    public bool isGameOver = false;
    public SnowballController snowballController;
    public GameObject gameOverPanel;
    public TMP_Text finalScoreText;
    public bool isGameWin = false;
    public TMP_Text gameOverTitle;
    public void GameOver()
    {
        if (isGameOver || isGameWin)
        {
            return;
        }
        isGameOver = true;
        SoundManager.Instance.PlayWin();
        snowballController.enabled = false;
        finalScoreText.text = ScoreManager.Instance.GetScore().ToString();
        Invoke(nameof(ShowGameOverPanel), 1f);
        Debug.Log("Game Over!");
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void ShowGameOverPanel()
    {
        gameOverTitle.text = isGameWin ? "YOU WIN!" : "GAME OVER";
        gameOverPanel.SetActive(true);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    void Start()
    {
        gameOverPanel.SetActive(false);
    }
    public void GameWin()
    {
        if (isGameOver || isGameWin)
        {
            return;
        }

    isGameWin = true;
    SoundManager.Instance.PlayWin();
    snowballController.enabled = false;
    finalScoreText.text = ScoreManager.Instance.GetScore().ToString();
    Invoke(nameof(ShowGameOverPanel), 1f);
    Debug.Log("You Win!");
    }
}
