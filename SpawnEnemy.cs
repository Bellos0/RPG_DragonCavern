using UnityEngine;

public class SpawnEnemy : MonoBehaviour
{

    [SerializeField] GameObject[] spawnObject; // list cac loai monster de spawn
    [SerializeField] Transform[] spawnPointsArray; // toa do cac point monster spawn
    float spawnerTime = 5f;
    float timeDelay;
    private float currentTime;
    LogicalScript logicalScript;
    [SerializeField] private int SpawnLimited;

    private void Awake()
    {
        logicalScript = GameObject.FindObjectOfType<LogicalScript>();
        currentTime = spawnerTime;
    }


    void Respawner()
    {
        int spawnPointIndex = Random.Range(0, spawnPointsArray.Length);
        Vector3 spawnPoint = spawnPointsArray[spawnPointIndex].position;
        GameObject EnemyObject = SpawnCreature();

        Instantiate(EnemyObject, spawnPoint, Quaternion.identity);



    }

    private GameObject SpawnCreature()
    {
        // throw new System.NotImplementedException();
        int spawnIndex = Random.Range(0, spawnObject.Length);
        GameObject creature = spawnObject[spawnIndex];
        return creature;

    }

    private void Update()
    {
        currentTime = currentTime - Time.deltaTime - DelayTime();
        HandleSpawner();
    }

    private void HandleSpawner()
    {
        if (currentTime < 0 && logicalScript.respawnCondition <= SpawnLimited)
        {
            Respawner();
            logicalScript.respawnCondition++;
            currentTime = spawnerTime;
        }
    }

    private float DelayTime()
    {
        do
        {
            timeDelay = Random.Range(0, spawnerTime / 3);

        } while (timeDelay == 0);
        return timeDelay;
    }
}
