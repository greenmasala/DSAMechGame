using UnityEngine;
using UnityEngine.Events;

public class GameStateChangedListener : MonoBehaviour
{
    [SerializeField] private GameState stateToListenFor;
    [SerializeField] private UnityEvent onStateChanged;

    private void OnEnable()
    {
        GameManager.OnGameStateChanged += HandleGameStateChanged;
    }

    private void OnDisable()
    {
        GameManager.OnGameStateChanged -= HandleGameStateChanged;
    }

    private void HandleGameStateChanged(GameState newState)
    {
        if ((newState & stateToListenFor) != 0)
        {
            Debug.Log($"Game state changed to {newState}");
            onStateChanged?.Invoke();
        }
    }
}
