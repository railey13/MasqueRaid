using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using TMPro;

public class TimerScript : MonoBehaviour
 {
    //TEXT SERIALIZABLE
    [SerializeField] TextMeshProUGUI timerText;
    [SerializeField] TextMeshProUGUI waveCounterText;
    [SerializeField] TextMeshProUGUI newWaveTimerText; //countdown to new wave; enable only upon wave threshold 

    //NUM SERIALIZABLE
    [SerializeField] float waveTime; //time between each wave
    [SerializeField] int waveNum; //number of waves

    //PRIVATE VARIABLES
    private float elapsedTime; //time+
    private float remainingTime = 10;
    private bool finalWave;

    //PUBLIC VARIABLES
    public int waveCounter;

    void Awake()
    {
        remainingTime = waveTime;
        newWaveTimerText.enabled = false;
        finalWave = false;
    }

    public int returnWaveCounter()
    {
        return waveCounter + 1;
    }

    public float returnWaveTime()
    {
        return waveTime;
    }

    public bool isFinalWave()
    {
        return finalWave;

    }

    // Update is called once per frame
    void Update()
    {
        elapsedTime += Time.deltaTime;
        //remainingTime -= Time.deltaTime;

        int minutes = Mathf.FloorToInt(elapsedTime / 60);
        int seconds = Mathf.FloorToInt(elapsedTime % 60);

        waveCounter = Mathf.FloorToInt(elapsedTime / waveTime);

        if(waveCounter <= 0)
        {
            waveCounter = 0;
        }

        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds); //always enabled
        waveCounterText.text = string.Format("Wave: {0}", waveCounter + 1);

        if (waveCounter >= waveNum)
        {
            waveCounter = waveNum; //cap it permanently to waveNum
            finalWave = true;

            waveCounterText.color = Color.red;
            waveCounterText.text = "Final Wave";
        }

    }
}
