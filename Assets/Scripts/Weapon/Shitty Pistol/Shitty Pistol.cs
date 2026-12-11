using UnityEngine;

public class ShittyPistol : Weapon
{
    const int weaponID = -1;
    float range = 100f;
    int damage = 1;
    float cooldown = 2f;
    protected override void Awake()
    {
        base.Awake();
    }

    protected override void Start()
    {
        base.Start();
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();
    }

    protected override void SetWeaponProperties(){
        base.weaponID = weaponID;
        base.weaponDamage = damage;
        base.weaponRange = range;
        base.weaponShootCooldown = cooldown;
    }

    protected override void Shoot()
    {
        base.Shoot();
        PlayShootSfx();
    }

    protected override void PlayShootSfx()
    {
        if (audioSource.clip != null)
        {
            audioSource.PlayOneShot(audioSource.clip);
        }
    }

}
