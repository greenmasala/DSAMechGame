    using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class ArtilleryGun : GunEquipment
{
    public GameObject AmmoObj;
    
    public override void OnUse(Player player)
    {
        if (CanShoot & Ammo > 0)
        {
            //OnShake(.35f, .5f);
            Recoil(.5f, 2f);
            CameraShake.Shake(.35f, 1.5f);
            StartCoroutine(ShootWithDelay());
            if (AudioManager.Instance != null) AudioManager.Instance.PlayOneShot3DSFX(SoundType.Artillery_Shot, GetComponent<AudioSource>());
        }
    }

    IEnumerator ShootWithDelay()
    {
        Ammo--;
        CanShoot = false;
        var ammoObj = Instantiate(AmmoObj, ShootPoint.position, ShootPoint.rotation);
        ammoObj.GetComponent<ArtilleryAmmo>().Damage = Damage;
        //ammoObj.GetComponent<Rigidbody>().linearVelocity = ShootPoint.transform.up * Power;

        yield return new WaitForSeconds(1.5f);

        CanShoot = true;
    }
}
