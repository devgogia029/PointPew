using UnityEngine;

public class EnemySpawner : MonoBehaviour
{

    public GameObject[] enemyPrefabs; //all types in tier order
    public int unlockedTypes = 1; //how many types from the start of the list can spawn
    public Transform player; //we spawn around the playe, so they come from all directions
    public float spawnDistance = 15f; //how far from player they will spawn, just outside camera view
    public float arenaHalfSize = 24f; //keeps spawns on the floor. Ground size 50, half is 25
    public float spawnInterval = 2f; //seconds between spawns
    float nextSpawnTime; //when the next spawn is allowed
    public float minSpawnInterval = 0.5f; //the fastest it ever spawns. Existing interval is 2 seconds
    public float rampDuration = 120f; //seconds until the game reaches full difficulty
    public bool paused; //directer switches the trickle off during countdowns, waves and breathers
    public float endlessMinInterval = 0.25f; //the fastest the tricle ever gets, long after the ramp
    public float endlessDuration = 600f; //seconds to go from minSpawnInterval to endlessInterval
    public float[] spawnWeights = { 10f, 6f, 4f, 1f }; //walker, armoured, dog, beast: higher means more common


    void Update()
    {
        if (paused)
            return; //the director has the trickle switched off
        if (Time.time < nextSpawnTime)
            return; //not time yet
        SpawnEnemy(unlockedTypes); //one trickle enemy, from the unlocked types
        float t = Mathf.Clamp01(Time.timeSinceLevelLoad / rampDuration); //0 to 1 over 180s ramp, same as before
        float t2 = Mathf.Clamp01((Time.timeSinceLevelLoad - rampDuration) / endlessDuration); //0 to 1 over 600 secs after ramp ends
        float interval = t < 1f ? Mathf.Lerp(spawnInterval, minSpawnInterval, t) : Mathf.Lerp(minSpawnInterval, endlessMinInterval, t2); //during the ramp, 2s down to 0.5s. After it 0.5s down to 0.25s, but over 600s
        nextSpawnTime = Time.time + interval; //wait for next one
    }


    public GameObject SpawnEnemy(int typesAllowed) //public, so director can spawn enemy waves. It returns the enemy, so director can track it
    {
        Vector3 spawnPosition = player.position; //overwritten by loop
        for (int attempt = 0; attempt < 10; attempt++) //try upto 10 random spots
        {
            float angle = Random.Range(0f, 360f); //random direction around player
            Vector3 offset = new Vector3(Mathf.Cos(angle * Mathf.Deg2Rad), 0f, Mathf.Sin(angle * Mathf.Deg2Rad)) * spawnDistance;
            spawnPosition = player.position + offset; //point on the ring
            spawnPosition.x = Mathf.Clamp(spawnPosition.x, -arenaHalfSize, arenaHalfSize); //inside x walls
            spawnPosition.z = Mathf.Clamp(spawnPosition.z, -arenaHalfSize, arenaHalfSize); //inside z walls
            if (!SpawnCheck.IsBlocked(spawnPosition, 1.5f)) //nothing solid within 1.5 units?
                break; //good spot, stop trying
        }
        GameObject prefab = enemyPrefabs[PickType(typesAllowed)]; //random type from the first typesAllowed in the list
        spawnPosition.y = prefab.transform.position.y; //capsule height, so its feet touch the floor
        return Pool.instance.Get(prefab, spawnPosition, Quaternion.identity); //reuse a dead enemy of this type if one is waiting
    }

    int PickType(int typesAllowed) //picks an enemy index using the weights
    {
        int count = Mathf.Min(typesAllowed, spawnWeights.Length); //never read past the end of the array
        float total = 0f; //sum of the weights were allowed to use
        for (int i = 0; i < count; i++)
            total += spawnWeights[i]; //add up the unlocked weights
        float roll = Random.Range(0f, total); //random point along the total
        for (int i = 0; i < count; i++)
        {
            if (roll < spawnWeights[i])
                return i; //the roll landed inside the type's slice
            roll -= spawnWeights[i]; //otherwise move past this slice
        }
        return count - 1; //safely fallback (rounding)
    }
}
