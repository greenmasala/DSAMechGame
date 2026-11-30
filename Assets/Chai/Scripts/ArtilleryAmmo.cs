using System.Diagnostics.Metrics;
using UnityEngine;
using UnityEngine.AdaptivePerformance;
using UnityEngine.UIElements;

public class ArtilleryAmmo : Bullet
{
    float radius = 5;
    bool hasExploded = false;

    private void OnCollisionEnter(Collision collision)
    {
        if (hasExploded) return;
        hasExploded = true;

        impactPoint = collision.GetContact(0).point;
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySFXAtPosition(SoundType.Artillery_Explosion, impactPoint);

        if (ImpactVFX != null)
        {
            Debug.Log("done???");
            Instantiate(ImpactVFX, impactPoint, Quaternion.identity);
        }
            
        var surroundingObjs = Physics.OverlapSphere(transform.position, radius);

        foreach (var obj in surroundingObjs)
        {
            Entity entObj = obj.GetComponent<Entity>();
            if (entObj == null) continue;

            entObj.TakeDamage(Damage);
        }

        Destroy(gameObject);
    }

    private void OnDrawGizmos()
    {
        if (!hasExploded) return;

        Gizmos.DrawWireSphere(impactPoint, radius);

    }
}


