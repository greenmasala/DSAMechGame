using UnityEngine;

public class AmmoLoot : Loot
{
    [SerializeField] private int ammoAmount = 10;

    protected override void OnCollect(Player player)
    {
        Debug.Log("AMMO ADDED!");
        player.AddAmmoByPercent(25);
        // TODO: imlpement ammo collection logic
        // player.AddAmmo(ammoAmount);
    }
}
