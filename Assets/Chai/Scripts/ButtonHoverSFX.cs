using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonHoverSFX : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        AudioManager.Instance.PlayOneShotUI(SoundType.UI_ButtonClick);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        AudioManager.Instance.PlayOneShotUI(SoundType.UI_ButtonClick);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayOneShotUI(SoundType.UI_ButtonHover);
    }
}
