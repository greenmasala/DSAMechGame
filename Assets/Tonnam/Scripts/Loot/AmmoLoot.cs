using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AmmoLoot : Loot
{
    [SerializeField] private int percent = 20;

    protected override void OnCollect(Player player)
    {
        Debug.Log("AMMO ADDED!");
        player.AddAmmoByPercent(percent);
        AudioManager.Instance.PlayOneShot3DSFX(SoundType.AmmoBox, GetComponent<AudioSource>());
        // TODO: imlpement ammo collection logic
        // player.AddAmmo(ammoAmount);
    }
}
