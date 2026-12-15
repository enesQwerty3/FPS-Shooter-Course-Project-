using UnityEngine;
using UnityEngine.AI;

public class Robot : MonoBehaviour
{
    public static readonly string ROBOT_TAG = "Robot";
    NavMeshAgent agent;
    [SerializeField] ParticleSystem DestroyParticles;
    [SerializeField] Transform PlayerTransform;
    [field: SerializeField] 
    public int Health { get; private set; } = 3;
    [SerializeField] float destroyAfterSeconds = 3f;
    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        PlayerTransform = GameObject.FindGameObjectWithTag(Player.PLAYER_TAG).GetComponent<Transform>();   
        DestroyParticles = GetComponentInChildren<ParticleSystem>();
    }

    void Start()
    {
        agent.SetDestination(PlayerTransform.position);
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void TakeDamage(int damage){
        
        Health -= damage;
        if(Health <= 0){
            Health = 0;
            DestroyRobot();
        }
    }

    public void StopRobot(){
        agent.isStopped = true; //stop movement
    }

    public void DestroyRobot(){
        DestroyParticles.Play();
        StopRobot();     
        Destroy(gameObject, destroyAfterSeconds);
    }
}
