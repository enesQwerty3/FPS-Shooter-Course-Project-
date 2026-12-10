using UnityEngine;
using UnityEngine.AI;

public class Robot : MonoBehaviour
{
    NavMeshAgent agent;
    [SerializeField] ParticleSystem DestroyParticles;
    [SerializeField] Transform PlayerTransform;
    [SerializeField] int Health = 3;
    [SerializeField] float destroyAfterSeconds = 3f;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        DestroyParticles = GetComponentInChildren<ParticleSystem>();
    }

    void Start()
    {
        agent.SetDestination(PlayerTransform.position);
    }

    // Update is called once per frame
    void Update()
    {
        CheckHealth();
    }

    public void TakeDamage(int damage){
        if (Health > 0)
            Health -= damage;
        //Debug.Log("Health: " + Health.ToString());
    }

    void CheckHealth(){
        if (Health <= 0)
        {
            DestroyRobot();    
        }
    }

    void DestroyRobot(){
        DestroyParticles.Play();
        agent.isStopped = true; //stop movement
        Destroy(gameObject, destroyAfterSeconds);
    }
}
