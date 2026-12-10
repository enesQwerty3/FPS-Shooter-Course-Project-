using UnityEngine;
using System.Collections;
using UnityEditor.Rendering.PostProcessing;

public class AK47 : Weapon
{
    Player player;
    const float range = 400f;
    const int damage = 5;
    const float cooldown = 0.2f;
    const int magSize = 30;
    const string PLAYER_TAG = "Player";
    Vector3 weaponOffset = new Vector3(0f, -0.11f, 0f);
    AudioSource audioSource;

    protected override void Awake()
    {
        base.Awake();
        player = GameObject.FindGameObjectWithTag(PLAYER_TAG).GetComponent<Player>();
        audioSource = GetComponent<AudioSource>();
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
        base.weaponDamage = damage;
        base.weaponRange = range;
        base.weaponShootCooldown = cooldown;
        base.weaponPositionOffset = weaponOffset;
        base.magSize = magSize;
        base.ammoAmount = magSize;
    }

    override protected void Shoot()
    {
        StartCoroutine(AK47Shoot());
    }

    IEnumerator AK47Shoot()
    {
        while (true)
        {
            if (player.playerState == Player.PlayerState.ShootingWeapon && ammoAmount > 0){ //check ammo to prevent out of ammo while spraying situation (may not be neccessary for semi auto weapons)
                base.Shoot();
                PlayShootSfx();
                yield return new WaitForSeconds(weaponShootCooldown);
            }
            else{
                yield break;
            }
        }
    }

    void PlayShootSfx(){
        audioSource.PlayOneShot(audioSource.clip);

    }

}
