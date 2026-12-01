using UnityEngine;
using System.Collections;

[System.Serializable]

public class WaveSpawner_BackUp : MonoBehaviour
{
    public enum SpawnState { SPAWNING, WAITING, COUNTING};

    //WAVE CLASS
    public class Wave
    {
        //Wave Attributes
        public string name;
        public Transform enemy;

        public int numEnemy;
        public float spawnRate;

    }

    //Serializable
    [SerializeField] Wave[] waves;
    [SerializeField] Transform[] spawnPoints;


    private int waveCount = 0;

    public float waveTimer;
    public float waveCountdown;

    private SpawnState state = SpawnState.COUNTING;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        waveCountdown = waveTimer;
        
    }

    // Update is called once per frame
    void Update()
    {
        if (waveCountdown <= 0)
        {
            if(state != SpawnState.SPAWNING)
            {
                StartCoroutine(SpawnWave(waves[waveCount]));
            }
            
        }
        else
        {
            waveCountdown -= Time.deltaTime;
        }

    }

    IEnumerator SpawnWave(Wave _wave)
    {
        state = SpawnState.SPAWNING;

        //spawn bullshit
        for(int i = 0; i < _wave.numEnemy; i++)
        {
            SpawnEnemy(_wave.enemy);
            yield return new WaitForSeconds(1f / _wave.spawnRate);

        }

        state = SpawnState.WAITING;

        yield break;
    }

    void SpawnEnemy(Transform _enemy)
    {
        //Spawn enemy
        Debug.Log("Spawning Enemy: " + _enemy.name);

    }

}
