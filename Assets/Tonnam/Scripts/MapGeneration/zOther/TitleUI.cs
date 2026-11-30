using DG.Tweening;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TitleUI : MonoBehaviour
{
    public GameObject FadeBlack;
    Coroutine startRoutine;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void StartGame()
    {
        if (startRoutine != null)
        {
            return;
        }

        startRoutine = StartCoroutine(StartGameEvent());
    }
    
    public void OpenSettings()
    {
        AudioSettings.Instance.OpenSettings();
    }

    public void QuitGame()
    {

        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif

    }

    IEnumerator StartGameEvent()
    {
        FadeBlack.SetActive(true);
        FadeBlack.GetComponent<Image>().DOFade(1f, .6f);
        yield return new WaitForSeconds(.8f);
        GameManager.Instance.ChangeToGameStart();
    }
}