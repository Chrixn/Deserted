using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
public class EnemySpawn : MonoBehaviour
{
    public GameObject EnemyPrefab;
    [SerializeField] private Transform[] patrolPoints;
    private int _minEnemiesPerBatch = 1;
    private int _maxEnemiesPerBatch = 3;
    //min & max amount of time between batch spawning
    private float _minSpawnInterval = 1f;
    private float _maxSpawnInterval = 2f;
    //spawn radius around "spawner"
    public float _spawnRadius = 10f;
    //we need enemy spawn count to see if enemies take normal route or reversed
    private int _enemySpawnCount = 0;
    //store coroutine so you can stop this exact coroutine when u exit the spawnsphere
    private Coroutine _spawnCoroutine;
    //players in sphere so that the coroutine only stops if all players exit the sphere
    private int _playersInSphere = 0;
    //if player enters spawn zone-> start spawning enemies
    private void OnTriggerEnter(Collider other)
    {
        // Check if the object that entered the trigger is the Player
        if (other.CompareTag("Player"))
        {
            _playersInSphere++;
            //makes sure that you dont start 2 coroutines at the same time 
            if (_spawnCoroutine == null)
            {
                Debug.Log("in");
                _spawnCoroutine = StartCoroutine(SpawnEnemies());
            }
        }
    }
    //if players inside all exit then stop coroutine
    private void OnTriggerExit(Collider other)
    {
        // Check if the object that entered the trigger is the Player
        if (other.CompareTag("Player"))
        {
            _playersInSphere--;
            if (_playersInSphere <= 0)
            {
                _playersInSphere = 0; //just in case so the players dont go negative
                //if there is a coroutine -> stop coroutine
                if (_spawnCoroutine != null)
                {
                    StopCoroutine(_spawnCoroutine);
                    _spawnCoroutine = null;
                }
            }
        }
    }
    private IEnumerator SpawnEnemies()
    {
        //while loop that keeps looping forever
        while (true)
        {
            float interval = Random.Range(_minSpawnInterval, _maxSpawnInterval);
            //waits for x amount of time
            yield return new WaitForSeconds(interval);
            int enemiesBatchSize = Random.Range(_minEnemiesPerBatch, _maxEnemiesPerBatch);
            for (int i = 0; i < 2; i++)
            {
                //spawns enemies on random position in spawn radius
                Vector3 spawnOffset = Random.insideUnitCircle * _spawnRadius;
                Vector3 spawnPosition = (Vector3)gameObject.transform.position + spawnOffset;
                NavMeshHit hit;
                if (NavMesh.SamplePosition(spawnPosition, out hit, 10f, NavMesh.AllAreas))
                {
                    //make sure the enemies spawn on the navmesh
                    spawnPosition = hit.position;
                    //(quaternion means spawn with no rotation)
                    GameObject newEnemy = Instantiate(EnemyPrefab, spawnPosition, Quaternion.identity);
                    EnemyController enemyController = newEnemy.GetComponent<EnemyController>();
                    //if the enemyspawncount remainder is 0 then the boolean is false (if bool is false then the enemies take the non reversed route)
                    bool reversePatrol = _enemySpawnCount % 2 != 0;
                    enemyController.SetPatrolPoints(patrolPoints, reversePatrol);
                    _enemySpawnCount++;
                }
            }
        }
    }
}