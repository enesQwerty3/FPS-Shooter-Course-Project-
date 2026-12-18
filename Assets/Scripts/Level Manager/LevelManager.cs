using StarterAssets;
using Unity.Cinemachine;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    //tag
    public static readonly string LEVEL_MANAGER_TAG = "LevelManager";
    //player
    Player player;
    [SerializeField] GameObject playerGO;
    [SerializeField] CinemachineVirtualCamera deathVirtualCamera;
    [SerializeField] GameObject weaponCamera;
    bool isPlayerDead = false;
    int gameOverVirtualCameraPriority = 20;
    const int maxScore = 100;
    const int startSceneIndex = 0;
    //UI
    UIManager uiManager;
    
    void Awake()
    {
        playerGO = GameObject.FindGameObjectWithTag(Player.PLAYER_TAG);
        player = playerGO.GetComponent<Player>();
        uiManager = GameObject.FindGameObjectWithTag("UIManager").GetComponent<UIManager>();
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        CheckPlayerDead();
        CheckPlayerWin();
    }

    void CheckPlayerDead(){
        if(!player) return;
        if(player.playerState == Player.PlayerState.Dead && !isPlayerDead)
        {
            Debug.Log("Level manager: player dead.");
            isPlayerDead = true;
            PlayerDead();
        }
    }


    void CheckPlayerWin(){
        if(!player) return;
        if(player.playerState != Player.PlayerState.Dead && player.score == maxScore){
            PlayerWin();
        }
    }

    void PlayerDead(){
        ActivatePlayerDeathCam();
        uiManager.DisablePlayerUI();
        uiManager.ShowGameOverUI();
        //Invoke("RestartLevel", 5f);
    }

    void PlayerWin() {
        uiManager.ShowPlayerWinUI();
        Invoke(nameof(LoadStartLevel), 3f);    
    }

    void LoadStartLevel(){
        SceneManager.LoadScene(startSceneIndex);
        uiManager.EnableCursor();
    }

    void ActivatePlayerDeathCam(){

        playerGO.SetActive(false);
        Destroy(playerGO, 3f);
        deathVirtualCamera.Priority = gameOverVirtualCameraPriority;
    }

    public void RestartLevel(){
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}

