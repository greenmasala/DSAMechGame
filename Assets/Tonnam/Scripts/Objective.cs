using UnityEngine;

public class Objective : Entity
{
    public GameObject DeadVFX;
    [ContextMenu("Destroy Objective")]
    private void DestroySelf()
    {
        TakeDamage(hp);
    }

    protected override void OnDead()
    {
        if (!isActive) return;

        GameManager.Instance.ObjectiveDestroyed();
        var explosion = Instantiate(DeadVFX, transform.position, Quaternion.identity);
        explosion.transform.localScale = new Vector3(4, 4, 4);
        base.OnDead();
    }
}