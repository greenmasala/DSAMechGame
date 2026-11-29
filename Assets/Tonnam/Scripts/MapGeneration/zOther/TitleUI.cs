using UnityEngine;

public class TitleUI : MonoBehaviour
{
    public void StartGame()
    {
        GameManager.Instance.ChangeToGameStart();
    }

    public void QuitGame()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else 
        Application.Quit();
        #endif
    }
}