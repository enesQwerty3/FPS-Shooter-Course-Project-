using System.Collections;
using UnityEngine;

public class Turret : MonoBehaviour
{
    bool playerDetected = false;
    GameObject player;
    GameObject turretGun;
    Transform projectilePosition;
    [SerializeField] GameObject projectilePrefab;
    Coroutine shootCoroutine;
    const string TURRET_GUN_STRING = "Modal/Turret Gun";
    const string PROJECTILE_POSITION_STRING = "Modal/Turret Gun/Projectile Position";
    
    private void Awake()
    {
        turretGun = gameObject.transform.Find(TURRET_GUN_STRING).gameObject;
        projectilePosition = gameObject.transform.Find(PROJECTILE_POSITION_STRING);
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        RotateTowardsEnemy();
    }

    void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag(Player.PLAYER_TAG)){
            player = other.gameObject;
            playerDetected = true;
        }    
    }

    private void OnTriggerExit(Collider other)
    {
        if(other.gameObject.CompareTag(Player.PLAYER_TAG)){
            playerDetected = false;
            player = null;
            StopCoroutine(shootCoroutine);
            shootCoroutine = null;
        }
    }

    void RotateTowardsEnemy()
    {
        if (playerDetected && player && player.activeSelf)
        {
            turretGun.transform.LookAt(player.transform.position);
            ShootProjectile();
        }
    
    }

    void ShootProjectile(){
        if(shootCoroutine == null)
            shootCoroutine =  StartCoroutine(Shoot());
    }

    IEnumerator Shoot(){
        while (playerDetected) {
            GameObject projectile = Instantiate(projectilePrefab, projectilePosition.position, projectilePosition.rotation);
            yield return new WaitForSeconds(3f);
        }
        yield break;
    }
}
