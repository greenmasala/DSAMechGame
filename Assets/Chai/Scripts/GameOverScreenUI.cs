using DG.Tweening;
using System.Collections;
using UnityEngine;

public class GameOverScreenUI : MonoBehaviour
{
    public GameObject Status;
    public GameObject StatusText;
    public GameObject StatusParent;
    public GameObject Buttons;

    private void OnEnable()
    {
        StartCoroutine(GameOverUI());
    }

    //private void OnDisable()
    //{
    //    StopCoroutine(GameOverUI());
    //}

    IEnumerator GameOverUI()
    {
        yield return new WaitForSeconds(.5f);
        Status.SetActive(true);
        yield return new WaitForSeconds(.2f);
        StatusText.SetActive(true);
        yield return new WaitForSeconds(.3f);
        StatusParent.GetComponent<RectTransform>().DOAnchorPosY(StatusParent.GetComponent<RectTransform>().anchoredPosition.x + 170, .3f);
        Buttons.SetActive(true);
        Buttons.GetComponent<CanvasGroup>().DOFade(1f, .3f);
    }
}
