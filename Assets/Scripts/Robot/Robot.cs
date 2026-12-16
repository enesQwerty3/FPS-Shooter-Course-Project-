using UnityEngine;
using UnityEngine.AI;

public class Robot : MonoBehaviour
{
    //tag
    public static readonly string ROBOT_TAG = "Robot";
    //components
    NavMeshAgent agent;
    [SerializeField] ParticleSystem DestroyParticles;
    SphereCollider takeDamageCollider;
    //player 
    [SerializeField] Transform PlayerTransform;
    //properties
    [field: SerializeField] 
    public int Health { get; private set; } = 3;
    public int points { get; private set; } = 10;
    [SerializeField] float destroyAfterSeconds = 3f;
    
    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        PlayerTransform = GameObject.FindGameObjectWithTag(Player.PLAYER_TAG).GetComponent<Transform>();   
        DestroyParticles = GetComponentInChildren<ParticleSystem>();
        takeDamageCollider = GetComponent<SphereCollider>();
    }

    void Start()
    {
        agent.SetDestination(PlayerTransform.position);
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void TakeDamage(int damage, Player player){
        
        Health -= damage;
        if(Health <= 0){
            Health = 0;
            DestroyRobot();
            player.AddScore(points);
        }
    }

    public void StopRobot(){
        agent.isStopped = true; //stop movement
    }

    public void DestroyRobot(){
        DestroyParticles.Play();
        StopRobot();     
        takeDamageCollider.enabled = false;
        Destroy(gameObject, destroyAfterSeconds);
    }
}
