using UnityEngine;

public class RealPistol : Weapon
{
    float range = 200f;
    int damage = 2;
    float cooldown = 1f;

    protected override void Awake()
    {
        base.Awake();
    }

    override protected void Start()
    {
        base.Start();
    }

    // Update is called once per frame
    override protected void Update()
    {
        base.Update();
    }

    protected override void SetWeaponProperties()
    {
        base.weaponDamage = damage;
        base.weaponRange = range;
        base.weaponShootCooldown = cooldown;
    }

    override protected void Shoot()
    {
        base.Shoot();
    }

}
