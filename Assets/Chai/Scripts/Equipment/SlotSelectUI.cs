using DG.Tweening;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SlotSelectUI : MonoBehaviour
{
    public Image MechImage;
    public Transform SelectedEquipment;
    Vector3 selEquipOGPos;

    private void Start()
    {
        selEquipOGPos = SelectedEquipment.transform.position;
    }

    private void OnEnable()
    {
        MechImage.transform.localScale = new Vector3(0, MechImage.transform.localScale.y);
        MechImage.transform.DOScaleX(1, .3f).SetEase(Ease.OutQuad);
    }

    public void MoveSelectedEquipment(Vector3 targetLocation, bool moveBack)
    {
        if (!moveBack)
        {
            SelectedEquipment.DOMove(targetLocation, .3f);
        }
        else
        {
            SelectedEquipment.DOMove(selEquipOGPos, .3f);
        }
    }
}
