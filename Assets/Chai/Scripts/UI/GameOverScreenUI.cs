using DG.Tweening;
using System.Collections;
using TMPro;
using UnityEngine;

public class GameOverScreenUI : MonoBehaviour
{
    public GameObject Status;
    public GameObject StatusText;
    public GameObject StatusParent;
    public GameObject Buttons;

    public void ShowGameOver(Color color, string text)
    {
        StatusText.GetComponent<TextMeshProUGUI>().color = color;
        StatusText.GetComponent<TextMeshProUGUI>().text = text;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        StartCoroutine(GameOverUI());
    }

    IEnumerator GameOverUI()
    {
        yield return new WaitForSecondsRealtime(1f);
        Status.SetActive(true);
        AudioManager.Instance.PlayOneShotUI(SoundType.UI_ButtonClick);
        yield return new WaitForSecondsRealtime(.5f);
        StatusText.SetActive(true);
        AudioManager.Instance.PlayOneShotUI(SoundType.UI_ButtonClick);
        yield return new WaitForSecondsRealtime(.5f);
        StatusParent.GetComponent<RectTransform>().DOAnchorPosY(StatusParent.GetComponent<RectTransform>().anchoredPosition.x + 170, .3f).SetUpdate(true);
        Buttons.SetActive(true);
        Buttons.GetComponent<CanvasGroup>().DOFade(1f, .3f).SetUpdate(true);
    }
}
