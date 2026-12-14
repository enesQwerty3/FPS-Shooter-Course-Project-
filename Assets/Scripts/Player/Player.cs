using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public static readonly string PLAYER_TAG = "Player";
    public enum PlayerState
    {
        Spawned,
        Idle,
        Dead,
    }
    public PlayerState playerState { get; private set; }

    //components 
    PlayerInput playerInput;
    public int health { get; private set; } = 100;

    void Awake()
    {
        playerState = PlayerState.Spawned;    
        playerInput = GetComponent<PlayerInput>();
    }

    void Start()
    {
        playerState = PlayerState.Idle;
    }

    void Update()
    {
        
    }

    public void TakeDamege(int damage){
        health -= damage;
        
        if(health <= 0){
            health = 0;
            playerState = PlayerState.Dead;
            PlayerDead();
        }
            
        Debug.Log("player take " + damage.ToString() + " damage");
    }

    void PlayerDead(){
        DisableInput();
        Debug.Log("Player dead!");
    }

    void DisableInput(){
        playerInput.actions.Disable();
    }

    void EnableInput(){
        playerInput.actions.Enable();
    }
}
