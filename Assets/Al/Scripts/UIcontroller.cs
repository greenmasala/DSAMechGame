using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    [Header("Scripts to read from")]
    public Player player;
    public StaminaController stamina;

    [Header("Health")]
    public Image healthFill;
    public Image healthDamage;     
    public TMP_Text healthNumber;
    public float maxHealth = 1000f;
    public float healthFullFill = 0.8f;

    [Header("Energy")]
    public Image energyFill;
    public TMP_Text energyNumber;
    public float energyFullFill = 0.75f;
    public float energySpeed = 3f;

    //energy ui flow
    float energyShown = 1f;

    public float barDownSpeed = 0.15f; 
    public float barUpSpeed = 0.5f;

    //public float pulseSize = 0.03f;
    //public float pulseSpeed = 4f;

    [Header("Ammo")]
    public TMP_Text leftAmmo;
    public TMP_Text rightAmmo;

    [Header("Objective")]
    public TMP_Text objectiveText;
    public int objectiveDone = 0;
    public int objectiveTotal = 10;
    
    //ui health delay
    float lastHealth = -1f;
    float damageAmount;  
    float tickSize;
    float tickTimer;


    [Header("Bar Colors")]
    public Color healthBarColor = new Color(0.2f, 1f, 0f);
    public Color energyBarColor = new Color(0.2f, 1f, 0f);

    [Header("Text Colors")]
    public Color healthTextColor = Color.white;
    public Color energyTextColor = Color.white;
    public Color ammoTextColor = new Color(0.2f, 1f, 0f);
    public Color objectiveTextColor = new Color(0.2f, 1f, 0f);

    void Start()
    {
        
    }

    void LateUpdate()
    {
        UpdateHealth();
        UpdateEnergy();
        UpdateAmmo();
        UpdateObjective();
        UpdateColors();
    }

    void UpdateColors()
    {
        healthFill.color = healthBarColor;
        energyFill.color = energyBarColor;

        healthNumber.color = healthTextColor;
        energyNumber.color = energyTextColor;
        leftAmmo.color = ammoTextColor;
        rightAmmo.color = ammoTextColor;
        objectiveText.color = objectiveTextColor;
    }

    void UpdateHealth()
    {
        float health = player.CurrentHealth;
        float percent = Mathf.Clamp01(health / maxHealth);

        if (lastHealth < 0f)
        {
            damageAmount = percent;
            lastHealth = health;
        }

        if (health < lastHealth)
        {
            tickTimer = 0.3f;                          
            tickSize = (damageAmount - percent) / 6f;
        }

        lastHealth = health;

        if (damageAmount > percent)
        {
            tickTimer -= Time.deltaTime;

            if (tickTimer <= 0f)
            {
                damageAmount = Mathf.Max(percent, damageAmount - tickSize);
                tickTimer = 0.07f;
            }
        }
        else
        {
            damageAmount = percent;
        }

        healthFill.fillAmount = percent * healthFullFill;
        healthDamage.fillAmount = damageAmount * healthFullFill;
        healthNumber.text = Mathf.CeilToInt(Mathf.Max(0f, health)).ToString("000");
    }


    void UpdateEnergy()
    {
        float percent = Mathf.Clamp01(stamina.CurrentEnergy / stamina.MaxEnergy);

        float speed = percent < energyShown ? barDownSpeed : barUpSpeed;

        energyShown = Mathf.MoveTowards(energyShown, percent, speed * Time.deltaTime);

        energyFill.fillAmount = energyShown * energyFullFill;
        energyNumber.text = Mathf.CeilToInt(stamina.CurrentEnergy).ToString("000");

        ////booounce
        //float wave = Mathf.Abs(Mathf.Sin(Time.time * pulseSpeed * Mathf.PI));
        //float shown = Mathf.Clamp01(energyShown - wave * pulseSize);

        //energyFill.fillAmount = shown * energyFullFill;


    }

    void UpdateAmmo()
    {
        leftAmmo.text = player.Equipments[0].Ammo.ToString().PadLeft(3, '0');
        rightAmmo.text = player.Equipments[1].Ammo.ToString().PadLeft(3, '0');
    }

    void UpdateObjective()
    {
        AddObjective();
        objectiveText.text = objectiveDone + "/" + objectiveTotal;
    }

    void AddObjective()
    {
        objectiveDone = GameManager.Instance.ObjectivesDestroyed;
    }
}