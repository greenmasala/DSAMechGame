using System;
using Cysharp.Threading.Tasks;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.SceneManagement;

[Flags]
public enum GameState
{
    None        = 0,
    TitleScreen = 1 << 0,
    Playing     = 1 << 1,
    GameOver    = 1 << 2,
    PlayerWon   = 1 << 3,
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public static event Action<GameState> OnGameStateChanged;
    public static GameState CurrentGameState { get; private set; } = GameState.TitleScreen;

    [SerializeField] private GameState initialState = GameState.TitleScreen;
    [SerializeField] private MapGenerator mapGenerator;
    [SerializeField] private int objectiveToDestroy = 10;
    public int ObjectivesDestroyed = 0;

    [SerializeField] private string titleSceneName = "TitleScreen";
    [SerializeField] private string gameSceneName = "Player in Terrain Demo";

    private int objectivesLeft;

    public void ObjectiveDestroyed()
    {
        if (CurrentGameState != GameState.Playing) return;

        objectivesLeft--;
        ObjectivesDestroyed++;
        AudioManager.Instance.PlayOneShotSFX(SoundType.Object_PingSound);
        if (objectivesLeft <= 0)
        {
            Debug.Log($"{objectiveToDestroy} objectives destroyed! Game Over!");
            PlayerWon();
        }
    }

    public void OnPlayerDie()
    {
        if (CurrentGameState != GameState.Playing) return;
        Debug.Log("Player died! Game Over!");
        GameOver();
    }


    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        switch (initialState)
        {
            case GameState.TitleScreen:
                TitleScreen().Forget();
                break;
            case GameState.Playing:
                GameStart().Forget();
                break;
            case GameState.GameOver:
                GameOver();
                break;
            case GameState.PlayerWon:
                PlayerWon();
                break;
            default:
                Debug.LogWarning("Invalid initial game state. Defaulting to TitleScreen.");
                TitleScreen().Forget();
                break;
        }
    }

    public void OnPlayerLoaded(Player player)
    {
        if (CurrentGameState != GameState.Playing) return;

        Debug.Log($"Player ref:" + player);
        mapGenerator.SetReferencePoint(player.transform);
    }

    public void ChangeToTitleScreen() => TitleScreen().Forget();
    public void ChangeToGameStart()   => GameStart().Forget();
    public void ChangeToGameOver()    => GameOver();
    public void ChangeToPlayerWon()   => PlayerWon();

    [Button]
    private async UniTaskVoid TitleScreen()
    {
        if (SceneManager.GetActiveScene().name != titleSceneName)
        {
            await SceneManager.LoadSceneAsync(titleSceneName);
        }

        CurrentGameState = GameState.TitleScreen;
        OnGameStateChanged?.Invoke(CurrentGameState);
    }

    [Button]
    private async UniTaskVoid GameStart()
    {
        // if (CurrentGameState == GameState.Playing) return;
        
        await SceneManager.LoadSceneAsync(gameSceneName);

        objectivesLeft = objectiveToDestroy;
        ObjectivesDestroyed = 0;
        CurrentGameState = GameState.Playing;
        OnGameStateChanged?.Invoke(CurrentGameState);
    }

    [Button]
    private void GameOver()
    {
        if (CurrentGameState == GameState.GameOver || CurrentGameState == GameState.PlayerWon) return;

        CurrentGameState = GameState.GameOver;
        OnGameStateChanged?.Invoke(CurrentGameState);
    }

    [Button]
    private void PlayerWon()
    {
        if (CurrentGameState == GameState.GameOver || CurrentGameState == GameState.PlayerWon) return;

        CurrentGameState = GameState.PlayerWon;
        OnGameStateChanged?.Invoke(CurrentGameState);
    }

    [Button]
    private void PrintGameStateListeners()
    {
        if (OnGameStateChanged == null)
        {
            Debug.Log("No listeners for OnGameStateChanged.");
            return;
        }

        foreach (var d in OnGameStateChanged.GetInvocationList())
        {
            Debug.Log($"Listener: {d.Method.Name} in {d.Target}");
        }
    }

    //public void Restart()
    //{
    //    Time.timeScale = 1f;
    //    SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    //}
}
