using UnityEngine;

public class Ammo : MonoBehaviour
{

    [SerializeField] AmmoSO ammoSO;
    //int ammoAmount = 0;
    //int ammoWeaponType = 0;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag(Player.PLAYER_TAG)){

            WeaponHandler playerWeaponHandler = other.GetComponent<WeaponHandler>();
            if (playerWeaponHandler != null && playerWeaponHandler.ActiveWeapon != null && ammoSO.ammoType == playerWeaponHandler.ActiveWeapon.weaponID) {
                if (!ammoSO)
                    return;
                playerWeaponHandler.TakeAmmo(ammoSO.ammoAmount);
                Destroy(gameObject);
            }
        }
    }
}
