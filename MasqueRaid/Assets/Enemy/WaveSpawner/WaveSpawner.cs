using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using TMPro;

[System.Serializable]

public class Wave
{
    public int noOfEnemies;
    public GameObject[] enemyTypes;
    public float spawnInterval;

}
public enum spawnState { WAITING, SPAWNING, COUNTING };

public class WaveSpawner : MonoBehaviour
{
    //SERIALIZABLE
    [SerializeField] Wave[] waves;
    [SerializeField] Transform[] spawnPoints;

    //PRIVATE VARIABLES
    //Timer
    [SerializeField] GameObject timer;
    private TimerScript timerScript;
    private int waveTimer;
    private float nextSpawnTime;

    //Wave Counting
    private Wave currentWave;
    private int currentWaveNum = 0;
    private float waveCountdown;
    private bool finalWave;

    //Enemy Counting
    private int enemyCounter;
    private bool canSpawn = true;

    //Enemy Counter UI
    [SerializeField] TextMeshProUGUI enemyCounterText;

    //SpawnState enum
    private spawnState state = spawnState.COUNTING; //instantiate to COUNTING

    private void Start()
    {
        enemyCounter = 0;
        finalWave = false;

        timerScript = timer.GetComponent<TimerScript>();

        waveCountdown = timerScript.returnWaveTime();
    }

    void SpawnWave()
    {
        //can convert into coroutine
        //this needs a lock
        state = spawnState.SPAWNING;

        if (canSpawn && nextSpawnTime < Time.time)
        {
            GameObject randomEnemy = currentWave.enemyTypes[Random.Range(0, currentWave.enemyTypes.Length)]; //this doesn't work
            Transform randomPoint = spawnPoints[Random.Range(0, spawnPoints.Length)]; //this works
            Instantiate(randomEnemy, randomPoint.position, Quaternion.identity);

            currentWave.noOfEnemies--;
            //variety in enemy spawn rate per wave
            nextSpawnTime = Time.time + currentWave.spawnInterval;

            //limiting spawn interval for each wave to specified number of enemies
            if (currentWave.noOfEnemies == 0)
            {
                canSpawn = false;
            }
        }

        state = spawnState.WAITING;

    }
    
    /*
    IEnumerator SpawnWaveRoutine()
    {
        state = spawnState.SPAWNING;

        GameObject randomEnemy = currentWave.enemyTypes[Random.Range(0, currentWave.enemyTypes.Length)]; //this doesn't work
        Transform randomPoint = spawnPoints[Random.Range(0, spawnPoints.Length)]; //this works
        Instantiate(randomEnemy, randomPoint.position, Quaternion.identity);

        currentWave.noOfEnemies--;
        //variety in enemy spawn rate per wave
        nextSpawnTime = Time.time + currentWave.spawnInterval;

        //limiting spawn interval for each wave to specified number of enemies
        if (currentWave.noOfEnemies == 0)
        {
            canSpawn = false;
        }

        state = spawnState.WAITING;

        yield break;
    }
    */

    // Update is called once per frame
    void Update()
    {
        currentWave = waves[currentWaveNum];
        SpawnWave();

        waveTimer = timerScript.returnWaveCounter();
        finalWave = timerScript.isFinalWave();

        GameObject[] totalEnemies = GameObject.FindGameObjectsWithTag("Enemy");
        enemyCounter = totalEnemies.Length;
        enemyCounterText.text = string.Format("Enemies Left: {0}", enemyCounter);

        /*
         * should guarantee that next wave activates REGARDLESS of how many enemies
         * in the current wave are still alive
        */
        if (currentWaveNum < waveTimer && waveCountdown <= 0)
        {
            if(finalWave != true)
            {
                currentWaveNum++;
                SpawnWave();
            }
            else
            {
                currentWaveNum = waveTimer;
            }

            waveCountdown -= Time.deltaTime;

        }
    }

}
