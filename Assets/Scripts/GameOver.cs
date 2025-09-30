using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    public TMP_Text gameOverScoreText;
    public TMP_Text targetsDestroyedText;

    private void OnEnable()
    {
        if (GameManager.Instance != null)
        {
            gameOverScoreText.text = "Score: " + GameManager.Instance.Score;
            targetsDestroyedText.text = "Targets Destroyed: " + GameManager.Instance.TargetsDestroyed;
        }
    }

    public void TryAgain()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
