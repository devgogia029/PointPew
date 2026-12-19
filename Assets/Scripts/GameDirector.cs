using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System; //for List, a list that can grow, not like array

public class GameDirector : MonoBehaviour
{

    [System.Serializable] //lets the inspector show and edit this class's fields

    public class Wave
    {
        public float trickleTime = 55f; //seconds of normal trickle before this wave's countdown starts
        public int enemyCount = 12; //how many enemies the wave sends
        public int typesInWave = 1; //how many types from the spawner's list can appear in it
        public int unlockAfter = 2; //unlocked types for the trickle after the wave is cleared
        public int weaponLevel = 1; //weapon level player should have by now. Behind means catch up crate
    }

    enum Phase { Trickle, Countdown, Fighting, Breather} //this is a fixed set of named ooptions, so the director is always in exactly one phase

    public Wave[] waves; //timeline, filled in Inspector
    public EnemySpawner spawner; //to pause the trickle, spawn wave enemies and unlock types
    public CrateSpawner crateSpawner; //catch up crate
    public PlayerWeapon playerWeapon; //to check weapon level
    public TMP_Text waveText; //title line
    public TMP_Text countdownText; //countdown text goes here
    public float countdownTime = 5f; //the trickle pauses this long before the wave
    public float breatherTime = 4f; //calm after wave is cleared
    public float waveSpawnGap = 0.2f; //seconds between wave enemies so they pour in
    public float catchUpLead = 20f; //how many seconds before a wave we check your weapon
    Phase phase; //current phase
    int waveIndex; //which wave is next, 0 first, then 1 and so on
    float phaseEndTime; //when the current phase ends
    int spawnedThisWave; //wave enemies spawned so far
    float nextWaveSpawnTime; //when the next wave enemies appear
    bool catchUpDone; //so catch-up only fires once per wave
    List<GameObject> waveEnemies = new List<GameObject>(); //every enemy this wave spawned, so we know when theyre all dead


    void Start()
    {
        spawner.unlockedTypes = 1; //every run starts with walkers only
        StartTrickle(); //begin in trickle
    }

    void Update()
    {
        if (phase == Phase.Trickle)
            UpdateTrickle(); //run whichever phase player is in
        else if (phase == Phase.Countdown)
            UpdateCountdown();
        else if (phase == Phase.Fighting)
            UpdateFighting();
        else UpdateBreather(); 
    }

    void StartTrickle()
    {
        phase = Phase.Trickle; //back to normal play
        spawner.paused = false; //trickle on
        waveText.text = ""; //clear the title
        countdownText.text = ""; //clear the countdown
        catchUpDone = false; //allow the catch up check for the next wave
        if (waveIndex < waves.Length)
            phaseEndTime = Time.time + waves[waveIndex].trickleTime; //when the next countdown starts. After the last wave theres none, so it stays endless
    }

    void UpdateTrickle()
    {
        if (waveIndex >= waves.Length)
            return; //all waves done, pure endless mode
        Wave wave = waves[waveIndex]; //upcoming wave
        if (!catchUpDone && Time.time >= phaseEndTime - catchUpLead && playerWeapon.GetLevel() < wave.weaponLevel) //wave close, catch up unused, and youre behind
        {
            crateSpawner.ForceUpgradeNext(); //next crate is gold
            catchUpDone = true; //only once per wave
        }

        if (Time.time < phaseEndTime)
            return; //trickle not over yet
        phase = Phase.Countdown; //start countdown
        phaseEndTime = Time.time + countdownTime; //lasts 5 seconds
        spawner.paused = true; //trickle off
    }

    void UpdateCountdown()
    {
        float left = phaseEndTime - Time.time; //seconds until the wave
        waveText.text = "Wave " + (waveIndex + 1) + " starting in"; //title, shown for the whole countdown, wave index + 1 because players count from 1
        countdownText.text = left <= 3f ? Mathf.CeilToInt(left).ToString() : ""; //blank for the first 2 secs, then 3, 2, 1
        if (left > 0f)
            return; //not yet
        phase = Phase.Fighting; //go
        waveText.text = ""; //clear the title
        countdownText.text = ""; //clear the number
        spawnedThisWave = 0; //fresh count
        waveEnemies.Clear(); //empty list from the last wave
    }

    void UpdateFighting()
    {
        Wave wave = waves[waveIndex];
        if (spawnedThisWave < wave.enemyCount) //still sending enemies
        {
            if (Time.time >= nextWaveSpawnTime) //time for next one
            {
                waveEnemies.Add(spawner.SpawnEnemy(wave.typesInWave)); //spawn it and remember
                spawnedThisWave++;
                nextWaveSpawnTime = Time.time + waveSpawnGap;
            }
            return; //cant be cleared while still spawning
        }
        foreach (GameObject enemy in waveEnemies) //look at every wave enemy
            if (enemy.activeSelf) //switched on means alive
                return; //one is still alive, so not cleared. Destroyed objects count as null
        spawner.unlockedTypes = wave.unlockAfter; //all dead. so unlock next enemy type
        waveText.text = "Wave " + (waveIndex + 1) + " cleared!"; //celebrating in title spot
        waveIndex++; //next wave
        phase = Phase.Breather;
        phaseEndTime = Time.time + breatherTime; //4 calm seconds
    }

    void UpdateBreather()
    {
        if (Time.time >= phaseEndTime)
            StartTrickle(); //breather over, back to normal
    }
}
