using UnityEngine;
using System.Collections;
using UnityEditor.Rendering.PostProcessing;

public class AK47 : Weapon
{
    WeaponHandler playerWeaponHandler;
    const int weaponID = 47;
    const float range = 400f;
    const int damage = 5;
    const float cooldown = 0.2f;
    const int magSize = 30;
    const string PLAYER_TAG = "Player";
    Vector3 weaponOffset = new Vector3(0f, -0.11f, 0f);
    Vector3 zoomInOffset = Vector3.zero;

    protected override void Awake()
    {
        base.Awake();
        playerWeaponHandler = GameObject.FindGameObjectWithTag(PLAYER_TAG).GetComponent<WeaponHandler>();
    }

    override protected  void Start()
    {
        base.Start();   //set weapon properties
    }

    override protected  void Update()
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
        StartCoroutine(AK47Shoot());
    }

    IEnumerator AK47Shoot()
    {
        while (true)
        {
            if (playerWeaponHandler.weaponHandlerState == WeaponHandler.WeaponHandlerState.ShootingWeapon && ammoAmount > 0){ //check ammo to prevent out of ammo while spraying situation (may not be neccessary for semi auto weapons)
                base.Shoot();
                PlayShootSfx();
                yield return new WaitForSeconds(weaponShootCooldown);
            }
            else{
                yield break;
            }
        }
    }

    protected override void PlayShootSfx(){
        if (audioSource.clip != null)
        {
            audioSource.PlayOneShot(audioSource.clip);
        }
    }

}
