using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private CanvasGroup gameOverGroup;
    [SerializeField] private CanvasGroup winGroup;

    private void Awake()
    {
        gameOverGroup.alpha = 0f;
        gameOverGroup.interactable = false;
        gameOverGroup.blocksRaycasts = false;

        winGroup.alpha = 0f;
        winGroup.interactable = false;
        winGroup.blocksRaycasts = false;
    }

    public void ShowGameOverScreen()
    {
        gameOverGroup.alpha = 1f;
        gameOverGroup.interactable = true;
        gameOverGroup.blocksRaycasts = true;
    }

    public void ShowWinScreen()
    {
        winGroup.alpha = 1f;
        winGroup.interactable = true;
        winGroup.blocksRaycasts = true;
    }

    public void BackToTitleScreen()
    {
        GameManager.Instance.ChangeToTitleScreen();
    }

    public void QuitGame()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else 
        Application.Quit();
        #endif
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
