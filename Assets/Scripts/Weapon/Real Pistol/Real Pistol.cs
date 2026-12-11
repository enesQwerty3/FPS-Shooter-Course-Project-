using UnityEngine;

public class RealPistol : Weapon
{
    const int weaponID = 6;
    float range = 200f;
    int damage = 2;
    float cooldown = 1f;
    const int magSize = 6;
    const string PLAYER_TAG = "Player";
    Vector3 weaponOffset = Vector3.zero;
    Vector3 zoomInOffset = new Vector3(0f, 0.175f, 0.5f);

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
        base.weaponID = weaponID;
        base.weaponDamage = damage;
        base.weaponRange = range;
        base.weaponShootCooldown = cooldown;
        base.weaponPositionOffset = weaponOffset;
        base.magSize = magSize;
        base.ammoAmount = magSize;
        base.weaponZoomInPositionOffset = zoomInOffset;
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
