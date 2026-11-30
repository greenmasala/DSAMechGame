using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PauseScreenManager : MonoBehaviour
{
    public static PauseScreenManager Instance { get; private set; }

    public static event Action<bool> OnPauseToggled;

    [SerializeField] private GameObject pauseScreen;
    [SerializeField] private InputActionReference pauseActionReference;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        Instance = this;
    }

    private void OnEnable()
    {
        pauseActionReference.action.performed += TogglePauseScreen;
    }

    private void OnDisable()
    {
        pauseActionReference.action.performed -= TogglePauseScreen;
    }

    public void Resume()
    {
        if (pauseScreen == null) return;

        Time.timeScale = 1f; // Resume the game
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        pauseScreen.SetActive(false);
        OnPauseToggled?.Invoke(false);
        AudioManager.Instance.PlayOneShotUI(SoundType.UI_ButtonClick);
    }

    public void QuitToTitleScreen()
    {
        Resume(); // Ensure the game is resumed before quitting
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

    public void OpenSettings()
    {
        AudioSettings.Instance.OpenSettings();
    }

    public void RestartGame()
    {
        Resume(); // Ensure the game is resumed before restarting
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        GameManager.Instance.ChangeToGameStart();
    }

    public void TogglePauseScreen(InputAction.CallbackContext _)
    {
        if (GameManager.CurrentGameState != GameState.Playing) return;
        if (pauseScreen == null) return;

        bool isActive = pauseScreen.activeSelf;
        pauseScreen.SetActive(!isActive);

        if (!isActive)
        {
            Time.timeScale = 0f; // Pause the game
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            OnPauseToggled?.Invoke(true);
            AudioManager.Instance.PlayOneShotUI(SoundType.UI_ButtonClick);
        }
        else
        {
            Resume();
        }
    }
}