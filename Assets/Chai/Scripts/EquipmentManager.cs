using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class EquipmentManager : MonoBehaviour
{
    public List<GameObject> EquipmentList;
    public EquipmentSelectButton[] EquipmentButtons;
    public Equipment[] EquippedEquipment;
    GameObject selectedEquipment;
    public Player Player;
    public GameObject EquipmentSelectUI;
    public GameObject SlotSelectUI;

    public Image SelectedEquipmentIcon;
    public TextMeshProUGUI SelectedEquipmentName;

    public Image[] SlotImages;
    public TextMeshProUGUI[] SlotNames;

    public static EquipmentManager Instance;

    void Awake() => Instance = this;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Player = FindFirstObjectByType<Player>();
    }

    // Update is called once per frame
    //void Update()
    //{
    //    if (Input.GetKeyDown(KeyCode.P))
    //    {
    //        GetEquipment();
    //    }
    //}

    void GetEquipment()
    {
        EquippedEquipment = Player.Equipments; //need to fix
        List<GameObject> availablePool = new List<GameObject>();

        foreach (var item in EquipmentList)
        {
            availablePool.Add(item);
        }

        for (int i = 0; i < EquipmentButtons.Length; i++)
        {
            int randomIndex = Random.Range(0, availablePool.Count);
            Debug.Log($"GOT EQUIPMENT: " + availablePool.Count);
            EquipmentButtons[i].SetButtonValues(availablePool[randomIndex]);
            availablePool.RemoveAt(randomIndex);
        }

        ShowEquipmentSelect();
    }

    public static void EquipmentSelectPopup() => Instance.GetEquipment();

    public void ShowEquipmentSelect()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        Player.SetDisableShootInput(true);
        EquipmentSelectUI.SetActive(!EquipmentSelectUI.activeInHierarchy);
        SlotSelectUI.SetActive(false);
    }

    public void ShowSlotSelect()
    {
        SetSelectedEquipment();
        SlotSelectUI.SetActive(!SlotSelectUI.activeInHierarchy);
    }

    public void SetEquipment(int index)
    {
        selectedEquipment = EquipmentButtons[index].EquipmentPrefab;

        ShowSlotSelect();
    }

    public void SetSlot(int index)
    {
        Transform child = Player.Slots[index].GetChild(0);
        Destroy(child.gameObject);
        GameObject newWeapon = Instantiate(selectedEquipment, Player.Slots[index]);
        newWeapon.transform.position = Player.Slots[index].transform.position;
        //newWeapon.transform.localRotation = Quaternion.Euler(-90, 0, 0);
        Player.Equipments[index] = newWeapon.GetComponent<Equipment>();
        Player.UpdateText(index);

        ShowEquipmentSelect();
        ShowSlotSelect();
        Player.SetDisableShootInput(false);
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void SetSelectedEquipment()
    {
        SelectedEquipmentIcon.sprite = selectedEquipment.GetComponent<Equipment>().Icon;
        SelectedEquipmentName.text = selectedEquipment.GetComponent<Equipment>().Name;

        for (int i = 0; i < EquippedEquipment.Length; i++)
        {
            SlotImages[i].sprite = EquippedEquipment[i].Icon;
            SlotNames[i].text = EquippedEquipment[i].Name;
        }
    }

    public void RefillAmmo()
    {
        Player.AddAmmoByPercent(100);
        ShowEquipmentSelect();
        Player.SetDisableShootInput(false);
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }
}
