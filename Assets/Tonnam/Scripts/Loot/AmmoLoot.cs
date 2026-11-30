using UnityEngine;

public class AmmoLoot : Loot
{
    [SerializeField] private int percent = 20;

    protected override void OnCollect(Player player)
    {
        Debug.Log("AMMO ADDED!");
        player.AddAmmoByPercent(percent);
        // TODO: imlpement ammo collection logic
        // player.AddAmmo(ammoAmount);
    }
}
