using DG.Tweening;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Intro : MonoBehaviour
{
    public GameObject FadeBlack;
    Coroutine continueCo;
    public Player Player;
    public GameObject PlayerBlock;

    private void Start()
    {
        Player = FindFirstObjectByType<Player>();
        Player.SetDisableInput(true);
        //Time.timeScale = 0f; // Pause the game
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ContinueEvent()
    {
        if (continueCo != null)
        {
            return;
        }

        continueCo = StartCoroutine(Continue());
    }

    IEnumerator Continue()
    {
        FadeBlack.GetComponent<CanvasGroup>().DOFade(0f, 1f).SetUpdate(true); 
        yield return new WaitForSecondsRealtime(1.4f);
        Player.SetDisableInput(false);
        gameObject.GetComponent<CanvasGroup>().blocksRaycasts = false;
        Destroy(PlayerBlock);
        //Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        gameObject.GetComponent<CanvasGroup>().DOFade(0f, .4f);
    }
}
