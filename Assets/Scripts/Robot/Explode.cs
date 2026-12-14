using UnityEngine;

public class Explode : MonoBehaviour
{
    Robot robot;
    ParticleSystem explosionParticleSystem;
    bool explode = false;
    [SerializeField] int explodeDamage = 50;
    void Awake()
    {
        explosionParticleSystem = GetComponentInChildren<ParticleSystem>();
        robot = GetComponentInParent<Robot>();
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag(Player.PLAYER_TAG) && !explode)
        {
            if (!explosionParticleSystem && !robot || robot.Health == 0) return;
            Debug.Log("Explode!");
            explode = true;
            explosionParticleSystem.Play();
            robot.StopRobot();
            DamagePlayer();
            robot.DestroyRobot();

        }
    }

    void DamagePlayer(){
        Player player = GameObject.FindGameObjectWithTag(Player.PLAYER_TAG).GetComponent<Player>();
        if (!player) return;
        player.TakeDamege(explodeDamage);

    }

}
