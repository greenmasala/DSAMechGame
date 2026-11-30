using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private CanvasGroup gameOverGroup;

    private void Awake()
    {
        gameOverGroup.alpha = 0f;
        gameOverGroup.interactable = false;
        gameOverGroup.blocksRaycasts = false;
    }

    public void ShowScreen(Color color, string text)
    {
        gameOverGroup.GetComponent<GameOverScreenUI>().ShowGameOver(color, text);
        gameOverGroup.alpha = 1f;
        gameOverGroup.interactable = true;
        gameOverGroup.blocksRaycasts = true;
    }

    public void ShowGameOverScreen()
    {
        ShowScreen(Color.red, "MIA");
        AudioManager.Instance.PlayOneShotUI(SoundType.UI_LoseSound);
    }

    public void ShowWinScreen()
    {
        ShowScreen(Color.green, "RESCUED");
        AudioManager.Instance.PlayOneShotUI(SoundType.UI_WinSound);
    }

    public void BackToTitleScreen()
    {
        Time.timeScale = 1f;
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

    public async void Restart()
    {
        Time.timeScale = 1f;
        // await SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        GameManager.Instance.ChangeToGameStart();
    }
}
