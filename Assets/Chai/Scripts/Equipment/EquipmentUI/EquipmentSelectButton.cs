using DG.Tweening;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class EquipmentSelectButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    public Equipment Equipment;
    public GameObject EquipmentPrefab;
    public TextMeshProUGUI EquipmentName;
    public TextMeshProUGUI EquipmentDescription;
    public Image EquipmentIcon;

    Sequence hoverButton;
    Sequence colorTween;
    Color defTextColor;

    private void Start()
    {
        hoverButton = DOTween.Sequence().SetAutoKill(false).Pause();
        hoverButton.Append(transform.DOScale(1.05f, .15f).SetEase(Ease.InCirc));
        hoverButton.Join(EquipmentName.DOColor(Color.white, .1f)).SetEase(Ease.OutQuad);
        hoverButton.Join(EquipmentDescription.DOColor(Color.white, .1f)).SetEase(Ease.OutQuad);

        defTextColor = EquipmentName.color;
        colorTween = DOTween.Sequence().SetAutoKill(false).Pause();
        colorTween.Append(EquipmentName.DOColor(Color.white, .5f).SetLoops(-1, LoopType.Yoyo));
        colorTween.Join(EquipmentDescription.DOColor(Color.white, .5f).SetLoops(-1, LoopType.Yoyo));
    }

    public void SetButtonValues(GameObject equipment)
    {
        if (equipment != null)
        {
            EquipmentPrefab = equipment;
            EquipmentName.text = EquipmentPrefab.GetComponent<Equipment>().Name.ToUpper(); 
            EquipmentDescription.text = EquipmentPrefab.GetComponent<Equipment>().Description;
            EquipmentIcon.sprite = EquipmentPrefab.GetComponent<Equipment>().Icon;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        colorTween.PlayForward();
        hoverButton.PlayForward();
        if (AudioManager.Instance != null) AudioManager.Instance.PlayOneShotUI(SoundType.UI_ButtonHover);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        colorTween.Pause();
        EquipmentName.color = defTextColor;
        EquipmentDescription.color = defTextColor;
        hoverButton.PlayBackwards();
        if (AudioManager.Instance != null) AudioManager.Instance.PlayOneShotUI(SoundType.UI_ButtonHover);

    }

    public void OnPointerClick(PointerEventData eventData)
    {
        hoverButton.PlayBackwards();
        if (AudioManager.Instance != null) AudioManager.Instance.PlayOneShotUI(SoundType.UI_ButtonClick);
    }
}
