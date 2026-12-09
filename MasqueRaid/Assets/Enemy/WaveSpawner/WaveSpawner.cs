using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using TMPro;
using UnityEngine.UI;

[System.Serializable]

public class Wave
{
    public int noOfEnemies;
    public GameObject[] enemyTypes;
    public float spawnInterval;

}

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
    private int currentWaveNum = -1;

    //Enemy Counting
    private int enemyCounter;
    private bool canSpawn = true;

    //Enemy Counter UI
    [SerializeField] TextMeshProUGUI enemyCounterText;

    [SerializeField] private GameObject _gameOverSceen;
    [SerializeField] private Text _gameOverText;
    private void Start()
    {
        enemyCounter = 0;
        timerScript = timer.GetComponent<TimerScript>();
    }

    void SpawnWave()
    {
        if (canSpawn && nextSpawnTime < Time.time)
        {
            GameObject randomEnemy = currentWave.enemyTypes[Random.Range(0, currentWave.enemyTypes.Length)]; //this doesn't work
            Transform randomPoint = spawnPoints[Random.Range(0, spawnPoints.Length)]; //this works
            Instantiate(randomEnemy, randomPoint.position, Quaternion.identity);

            
            // if there are leftover enemies from previous wave, spawn one of them
            if (currentWaveNum > 0) {
                Wave prevWwave = waves[currentWaveNum - 1];
                if (prevWwave.noOfEnemies > 0) {
                    GameObject leftOverEnemy = prevWwave.enemyTypes[Random.Range(0, prevWwave.enemyTypes.Length)];
                    Transform randomPos = spawnPoints[Random.Range(0, spawnPoints.Length)]; 
                    Instantiate(leftOverEnemy, randomPos.position, Quaternion.identity);
                    prevWwave.noOfEnemies--;
                }
            }

            currentWave.noOfEnemies--;
            //variety in enemy spawn rate per wave
            nextSpawnTime = Time.time + currentWave.spawnInterval;

            //limiting spawn interval for each wave to specified number of enemies
            if (currentWave.noOfEnemies == 0)
            {
                canSpawn = false;
            }
        }

    }

    // Update is called once per frame
    void Update()
    {
        //GameObject[] totalEnemies = GameObject.FindGameObjectsWithTag("Enemy");
        //enemyCounter = totalEnemies.Length;
        //enemyCounterText.text = string.Format("Enemies Left: {0}", enemyCounter);

        /*
         * should guarantee that next wave activates REGARDLESS of how many enemies
         * in the current wave are still alive
        */

        waveTimer = timerScript.returnWaveCounter();
        int waveIndex = waveTimer - 1; // index starts at 0

        if (waveIndex >= 0 && waveIndex < waves.Length) {
            if (currentWaveNum !=  waveIndex) {

                currentWaveNum = waveIndex;
                currentWave = waves[currentWaveNum];

                canSpawn = true;
                nextSpawnTime = 0.0f;
            }
        }

        SpawnWave();
    }
}
