using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class AudioSettings : MonoBehaviour
{
    public static AudioSettings Instance { get; private set; }
    public GameObject SettingsMenu;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        Instance = this;
    }

    public void OpenSettings()
    {
        SettingsMenu.SetActive(!SettingsMenu.activeInHierarchy);
    }
}
