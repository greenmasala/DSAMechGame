using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SlotButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    Sequence buttonHover;
    public Transform Button;
    public Transform ReplaceText;
    public Image EquipmentIcon;
    public TextMeshProUGUI EquipmentName;
    Vector3 ogPos;
    RectTransform rect;
    public SlotSelectUI SlotSelectRef;
    public Transform SlotMoveLocation;

    Color defTextColor;
    Sequence colorTween;

    private void Start()
    {
        ReplaceText.transform.localScale = new Vector3(0, ReplaceText.transform.localScale.y);
        rect = GetComponent<RectTransform>();
        ogPos = rect.anchoredPosition;
        buttonHover = DOTween.Sequence().SetAutoKill(false).Pause(); 
        buttonHover.Append(Button.DOLocalMoveY(20f, .2f).SetEase(Ease.OutQuad));
        buttonHover.Join(ReplaceText.DOScaleX(1f, .2f)).SetEase(Ease.OutQuad);

        defTextColor = EquipmentIcon.color;
        colorTween = DOTween.Sequence().SetAutoKill(false).Pause();
        colorTween.Append(EquipmentName.DOColor(Color.white, .35f).SetLoops(-1, LoopType.Yoyo));
        colorTween.Join(EquipmentIcon.DOColor(Color.white, .35f).SetLoops(-1, LoopType.Yoyo));
    }

    private void OnEnable()
    {
        if (ogPos.x < 0f)
        {
            rect.anchoredPosition = new Vector2(ogPos.x - 1000, ogPos.y);
        }
        else
        {
            rect.anchoredPosition = new Vector2(ogPos.x + 1000, ogPos.y);
        }

        var seq = DOTween.Sequence();

        rect.DOAnchorPosX(ogPos.x, 0.2f);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        SlotSelectRef.MoveSelectedEquipment(SlotMoveLocation.position, false);
        colorTween.PlayForward();
        buttonHover.PlayForward();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        SlotSelectRef.MoveSelectedEquipment(SlotMoveLocation.position, true);
        colorTween.Pause();
        EquipmentName.color = defTextColor;
        EquipmentIcon.color = defTextColor;
        buttonHover.PlayBackwards();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayOneShotUI(SoundType.UI_ButtonClick);
        SlotSelectRef.MoveSelectedEquipment(SlotMoveLocation.position, true);
        colorTween.Pause();
        EquipmentName.color = defTextColor;
        EquipmentIcon.color = defTextColor;
        buttonHover.PlayBackwards();
    }
}
