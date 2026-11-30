using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(AudioSource))]
public class Player : Entity
{
    public Transform[] Slots;
    public Equipment[] Equipments;
    public TextMeshProUGUI[] EquipmentAmmo;
    public TextMeshProUGUI HealthText;
    public CustomPlayerController PlayerController;

    public float CurrentHealth => hp;

    // [Ben] Chai, my ShieldEquipment sets this (0.75 = take 25% damage) while the shield is held up
    [HideInInspector] public float DamageReduction;
    private bool isDisabledInput;

    public override void TakeDamage(float damage)
    {
        if (DamageReduction > 0f)
            Debug.Log($"[Shield] Blocked {damage * DamageReduction:F0} of {damage:F0} damage");

        base.TakeDamage(damage * (1f - DamageReduction));
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateText(0);
        UpdateText(1);
        UpdateHealth(maxHP);

        PlayerController = GetComponent<CustomPlayerController>();
        GameManager.Instance.OnPlayerLoaded(this);
        SetDisableInput(true);
    }

    // Update is called once per frame
    void Update()
    {
        UseEquipment(0, KeyCode.Mouse0);
        UseEquipment(1, KeyCode.Mouse1);
    }

    private void OnEnable()
    {
        OnHealthChanged += UpdateHealth;
        PauseScreenManager.OnPauseToggled += HandlePauseToggled;
    }

    private void OnDisable()
    {
        OnHealthChanged -= UpdateHealth;
        PauseScreenManager.OnPauseToggled -= HandlePauseToggled;
    }

    private void HandlePauseToggled(bool isPaused)
    {
        isDisabledInput = isPaused;
    }

    private void UpdateHealth(float hp)
    {
        HealthText.text = hp.ToString("F0");
    }

    public void UseEquipment(int index, KeyCode key)
    {
        switch (Equipments[index].InputType)
        {
            case EquipmentInputType.Click:

                InputReceiver(Input.GetKeyDown(key), index);
                break;

            case EquipmentInputType.Hold:

                InputReceiver(Input.GetKey(key), index);
                //if (Input.GetKey(key))
                //{
                //    Weapons[index].OnUse(this);
                //    UpdateText(index);
                //}

                break;

            case EquipmentInputType.Release:

                InputReceiver(Input.GetKeyUp(key), index);
                //if (Input.GetKey(key))
                //{
                //    Weapons[index].OnUse(this);
                //    UpdateText(index);
                //}

                break;
        }
    }

    public void UpdateText(int index)
    {
        EquipmentAmmo[index].text = Equipments[index].Ammo.ToString();
    }

    //public void UpdateHealthText()
    //{
    //    HealthText.text = hp.ToString();
    //}

    void InputReceiver(bool input, int index)
    {
        if (isDisabledInput) return;

        if (input)
        {
            Equipments[index].OnUse(this);
            Equipments[index].IsUsing = true;
            UpdateText(index);
        }
        else if (Equipments[index].IsUsing)
        {
            Equipments[index].IsUsing = false;

            if (Equipments[index] is GatlingGun gatling)
            {
                AudioManager.Instance.StopLoop3DSFX(
                    gatling.GetComponent<AudioSource>()
                );
            }

            // [Ben] Chai, my ShieldEquipment isn't a GunEquipment, so GetComponent returned null here
            // and threw on release. Only guns get the muzzle flash call now.
            if (Equipments[index] is GunEquipment gun)
                gun.MuzzleFlashController(false);
        }
    }

    protected override void OnDead()
    {
        SetDisableInput(true);
        GameManager.Instance.OnPlayerDie();
        base.OnDead();
    }

    public void AddAmmoByPercent(int percent)
    {
        for (int i = 0; i < Equipments.Length; i++)
        {
            {
                Debug.Log($"Ammo added: {GetMaxAmmoPercent(i, percent)}");
                Equipments[i].AddAmmo(GetMaxAmmoPercent(i, percent));
                EquipmentAmmo[i].text = Equipments[i].Ammo.ToString();
            }
        }
    }

    public int GetMaxAmmoPercent(int index, int percent)
    {
        Debug.Log(Equipments[index].MaxAmmo);
        int ammoAmount = (Equipments[index].MaxAmmo * percent) / 100;
        return ammoAmount;
    }

    public void SetDisableShootInput(bool input)
    {
        isDisabledInput = input;

        if (AudioManager.Instance != null)
        {
            for (int i = 0; i < Equipments.Length; i++)
            {
                if (Equipments[i] is GatlingGun gatling)
                {
                    AudioManager.Instance.StopLoop3DSFX(
                        gatling.GetComponent<AudioSource>()
                    );
                }
            }
        }
    }

    public void SetDisableMoveInput(bool input)
    {
        PlayerController.DisableMovement = input;
        PlayerCamera.Instance.DisableMouselook = input;
    }

    public void SetDisableInput(bool input)
    {
        SetDisableMoveInput(input);
        SetDisableShootInput(input);
    }

    private void OnDestroy()
    {
        Debug.Log("PLAYER DESTROYED");
    }
}
