using Unity.VisualScripting;
using UnityEngine;
using TMPro;
using static WeaponHandler;

public class UIManager : MonoBehaviour
{
    WeaponHandler playerWeaponHandler;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    const string PLAYER_TAG = "Player";
    const string CROSSHAIR_TAG = "Crosshair";
    const string AMMO_TAG = "Ammo";
    GameObject crosshair;
    GameObject ammo;
    TMP_Text ammoText;

    private void Awake()
    {
        if (GameObject.FindGameObjectWithTag(PLAYER_TAG).GetComponent<WeaponHandler>())
            playerWeaponHandler = GameObject.FindGameObjectWithTag(PLAYER_TAG).GetComponent<WeaponHandler>();

        crosshair = GameObject.FindGameObjectWithTag(CROSSHAIR_TAG);        //check if game object or component exists
        ammo = GameObject.FindGameObjectWithTag(AMMO_TAG);                  //
        ammoText = ammo.GetComponent<TMP_Text>();                           //
    }

    void Start()
    {
        ammo.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        SetCrossHair();
        ShowAmmo();
    }

    void SetCrossHair() {
        if (!playerWeaponHandler)
            return;

        switch (playerWeaponHandler.weaponHandlerState) {

        case WeaponHandler.WeaponHandlerState.Idle:
            crosshair.SetActive(false);
            break;

        case WeaponHandler.WeaponHandlerState.AimingWeapon: 
            crosshair.SetActive(false); 
            break;

        case WeaponHandler.WeaponHandlerState.EquippedWeapon:
            crosshair.SetActive(true);
            break;
        
        default:

            break;
        }

    }       

    void ShowAmmo(){
        if(playerWeaponHandler && playerWeaponHandler.ActiveWeapon && ammo){
            if(!ammo.activeSelf){
                ammo.gameObject.SetActive(true);
            }
            ammoText.text = playerWeaponHandler.ActiveWeapon.ammoAmount.ToString();
        }

        else{
            ammo.gameObject.SetActive(false);

        }
    }
}
