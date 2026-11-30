using UnityEngine;
using UnityEngine.UI;

public class Equipment : MonoBehaviour
{
    public string Name;
    public string Description;
    public Sprite Icon;
    public int Ammo;
    public int MaxAmmo;
    public bool IsUsing;
  
    public EquipmentInputType InputType;

    private void Start()
    {
        MaxAmmo = Ammo;
    }

    public virtual void OnUse(Player player) { }

    public void AddAmmo(int amount)
    {
        Ammo = Mathf.Clamp(Ammo + amount, 0, MaxAmmo); 
    }
}
