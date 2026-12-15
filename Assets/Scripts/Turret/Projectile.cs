using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class Projectile : MonoBehaviour
{
    GameObject player;
    [SerializeField] float projectileSpeed = 10f;
    [SerializeField] float rotationSpeed = 20f;
    float projectileOffsetY = 0.8f;
    int projectileDamage = 60;

    private void Awake()
    {
        player = GameObject.FindGameObjectWithTag(Player.PLAYER_TAG);
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (player != null)
        {
            Vector3 targetPos = player.transform.position;
            targetPos.y += projectileOffsetY;
            transform.position = Vector3.MoveTowards(
                                    transform.position,
                                    targetPos,
                                    projectileSpeed * Time.deltaTime
                                    );

            transform.LookAt(targetPos);

        }

        else
            Destroy(gameObject);
    }

    
    void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag(Player.PLAYER_TAG)){
            player.GetComponent<Player>().TakeDamege(projectileDamage);
            Destroy(gameObject);
        }


    }
}
