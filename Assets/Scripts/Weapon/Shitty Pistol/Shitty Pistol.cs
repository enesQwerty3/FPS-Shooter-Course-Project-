using UnityEngine;

public class ShittyPistol : Weapon
{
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
        base.weaponDamage = damage;
        base.weaponRange = range;
        base.weaponShootCooldown = cooldown;
    }

    override protected void Shoot()
    {
        base.Shoot();
    }

}
