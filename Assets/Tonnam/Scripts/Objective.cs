using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class Objective : Entity
{
    public GameObject DeadVFX;
    [ContextMenu("Destroy Objective")]

    private void Start()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayLoop3DSFX(
                SoundType.Radar_Beep,
                GetComponent<AudioSource>()
            );
        }
    }

    private void DestroySelf()
    {
        TakeDamage(hp);
    }

    protected override void OnDead()
    {
        if (!isActive || isDead) return;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopLoop3DSFX(
                GetComponent<AudioSource>()
            );
        }

        Debug.Log("SHOT");
        GameManager.Instance.ObjectiveDestroyed();
        var explosion = Instantiate(DeadVFX, transform.position, Quaternion.identity);
        explosion.transform.localScale = new Vector3(4, 4, 4);

        if (AudioManager.Instance != null) AudioManager.Instance.PlaySFXAtPosition(SoundType.Objective_Explosion, transform.position);

        base.OnDead();
    }
}