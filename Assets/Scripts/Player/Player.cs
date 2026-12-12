using UnityEngine;

public class Player : MonoBehaviour
{
    public static readonly string PLAYER_TAG = "Player";
    public int health { get; private set; } = 100;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TakeDamege(int damage){
        if(health > 0)
            health -= damage;

        Debug.Log("player take " + damage.ToString() + " damage");
    }
}
