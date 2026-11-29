using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : Entity
{
    public Transform[] Slots;
    public Equipment[] Weapons;
    public TextMeshProUGUI[] EquipmentAmmo;
    public TextMeshProUGUI HealthText;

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
        UpdateHealthText();

        GameManager.Instance.OnPlayerLoaded(this);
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
        switch (Weapons[index].InputType)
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

    public void DisableControl()
    {
        isDisabledInput = true;
    }

    public void UpdateText(int index)
    {
        EquipmentAmmo[index].text = Weapons[index].Ammo.ToString();
    }

    public void UpdateHealthText()
    {
        HealthText.text = hp.ToString();
    }

    void InputReceiver(bool input, int index)
    {
        if (isDisabledInput) return;

        if (input)
        {
            Weapons[index].OnUse(this);
            Weapons[index].IsUsing = true;
            UpdateText(index);
        }
        else if (Weapons[index].IsUsing)
        {
            Weapons[index].IsUsing = false;

            // [Ben] Chai, my ShieldEquipment isn't a GunEquipment, so GetComponent returned null here
            // and threw on release. Only guns get the muzzle flash call now.
            if (Weapons[index] is GunEquipment gun)
                gun.MuzzleFlashController(false);
        }
    }

    protected override void OnDead()
    {
        DisableControl();
        GameManager.Instance.OnPlayerDie();
        base.OnDead();
    }
}
