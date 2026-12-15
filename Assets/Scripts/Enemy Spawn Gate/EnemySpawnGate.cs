using NUnit.Framework;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using Unity.VisualScripting;
using UnityEngine;

public class EnemySpawnGate : MonoBehaviour
{
    GameObject player;
    List<GameObject> EnemyList = new List<GameObject>();
    [SerializeField] GameObject EnemyPrefab;
    [SerializeField] int enemySpawnAmount = 1;
    const float enemyCheckActiveDelay = 5f;
    float enemyCheckActiveTimer = 0f;
    Transform enemySpawnPos;
    private void Awake()
    {
        enemySpawnPos = transform.Find("Spawn Position");
        player = GameObject.FindGameObjectWithTag(Player.PLAYER_TAG);
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        CheckEnemy();
    }


    void SpawnEnemy(){
        if(EnemyList.Count == 0 && player.activeSelf){
            for (int i = 0; i < enemySpawnAmount; i++) {
                GameObject Enemy = Instantiate(EnemyPrefab, enemySpawnPos.position, Quaternion.identity);
                EnemyList.Add(Enemy);
            }
        }
    }

    bool CheckEnemyActive(){
        foreach (GameObject enemy in EnemyList) {
            if (enemy == null || enemy.IsDestroyed()){
                EnemyList.Remove(enemy);
            }
        }
        if (EnemyList.Count == 0)
            return false;
        else 
            return true;
    }

    void CheckEnemy(){
        if (player.IsDestroyed() || player == null) return;
        enemyCheckActiveTimer += Time.deltaTime;
        if (enemyCheckActiveTimer >= enemyCheckActiveDelay)
        {
            enemyCheckActiveTimer = 0f;
            bool isEnemyActive = CheckEnemyActive();
            if (isEnemyActive) return;
            SpawnEnemy();

        }
    }
}
