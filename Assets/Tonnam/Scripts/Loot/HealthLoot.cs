using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class HealthLoot : Loot
{
    [SerializeField] private int healthAmount = 50;

    protected override void OnCollect(Player player)
    {
        player.Heal(healthAmount);
        AudioManager.Instance.PlayOneShot3DSFX(SoundType.HealBox, GetComponent<AudioSource>());
    }
}
