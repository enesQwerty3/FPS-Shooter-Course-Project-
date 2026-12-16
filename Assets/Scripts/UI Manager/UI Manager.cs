using Unity.VisualScripting;
using UnityEngine;
using TMPro;
using static WeaponHandler;

public class UIManager : MonoBehaviour
{
    Player player;
    WeaponHandler playerWeaponHandler;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    const string CROSSHAIR_TAG = "Crosshair";
    const string AMMO_TAG = "Ammo";
    const string HEALTH_TAG = "Health";
    const string GAMEOVER_TAG = "GameOver";
    const string PLAYER_SCORE_TAG = "PlayerScore";
    //UI elements
    GameObject crosshair;
    GameObject ammo;
    GameObject health;
    GameObject gameOver;
    GameObject playerScore;
    //texts
    TMP_Text ammoText;
    TMP_Text healthText;
    TMP_Text playerScoreText;

    private void Awake()
    {
        if (GameObject.FindGameObjectWithTag(Player.PLAYER_TAG).GetComponent<WeaponHandler>())
            playerWeaponHandler = GameObject.FindGameObjectWithTag(Player.PLAYER_TAG).GetComponent<WeaponHandler>();

        if (GameObject.FindGameObjectWithTag(Player.PLAYER_TAG).GetComponent<Player>())
            player = GameObject.FindGameObjectWithTag(Player.PLAYER_TAG).GetComponent<Player>();

        crosshair = GameObject.FindGameObjectWithTag(CROSSHAIR_TAG);        //check if game object or component exists
        ammo = GameObject.FindGameObjectWithTag(AMMO_TAG);                  //
        ammoText = ammo.GetComponent<TMP_Text>();                           //
        health = GameObject.FindGameObjectWithTag(HEALTH_TAG);
        healthText = health.GetComponent<TMP_Text>();
        gameOver = GameObject.FindGameObjectWithTag(GAMEOVER_TAG);
        playerScore = GameObject.FindGameObjectWithTag(PLAYER_SCORE_TAG);
        playerScoreText = playerScore.transform.Find("Score Value Text").gameObject.GetComponent<TMP_Text>();
    }

    void Start()
    {
        ammo.gameObject.SetActive(false);
        gameOver.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        DisplayUI();
    }

    void DisplayUI(){
        if (player.playerState != Player.PlayerState.Dead)
        {
            DisableCursor();
            SetCrossHair();
            ShowAmmo();
            ShowHealth();
            ShowScore();
        }

        else if (player.playerState == Player.PlayerState.Dead){
            EnableCursor();
            ShowGameOverUI();
            DisableScore();
        }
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

    void ShowHealth()
    {
        if (player)
        {
            if (!health.activeSelf)
            {
                health.gameObject.SetActive(true);
            }
            healthText.text = player.health.ToString();
        }
    }

    void ShowScore(){
        if (player){
            playerScore.gameObject.SetActive(true);
            playerScoreText.text = player.score.ToString();
        
        }
       
    }
    void DisableScore(){
        playerScore.gameObject.SetActive(false);   
    }

    void ShowGameOverUI(){
        gameOver.SetActive(true);
    }

    void EnableCursor(){
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    void DisableCursor()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }


    public void DisableUI(){
        crosshair.SetActive(false);
        ammo.SetActive(false);
        health.SetActive(false);
    }


}
