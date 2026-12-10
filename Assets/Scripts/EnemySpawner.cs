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

    void Update()
    {
        float t = Mathf.Clamp01(Time.timeSinceLevelLoad / rampDuration); //how far into the ramp players are, from 0 at the start to 1 at full difficulty
        if (Time.time < nextSpawnTime)
            return; //not time yet, skip this frame
        GameObject prefab = enemyPrefabs[Random.Range(0, unlockedTypes)]; //picks a random unlocked type. With whole numbers, Random.Range leaves out the top value, so (0, 2) gives 0 or 1
        float angle = Random.Range(0f, 360f); //random direction around the player, in degrees
        Vector3 offset = new Vector3(Mathf.Cos(angle * Mathf.Deg2Rad), 0f, Mathf.Sin(angle * Mathf.Deg2Rad)) * spawnDistance; //turns the angle into a flat direction. then stretches  it to the spawn distance
        Vector3 spawnPosition = player.position + offset; //that point on the ring around you
        spawnPosition.x = Mathf.Clamp(spawnPosition.x, -arenaHalfSize, arenaHalfSize); //keeps it on the floor on X
        spawnPosition.z = Mathf.Clamp(spawnPosition.z, -arenaHalfSize, arenaHalfSize); // same with Z
        spawnPosition.y = prefab.transform.position.y; //capsule height, so its feet touch the floor
        Instantiate(prefab, spawnPosition, Quaternion.identity); //you dont need the gameobject anymore
        nextSpawnTime = Time.time + Mathf.Lerp(spawnInterval, minSpawnInterval, t); //wait shrinks from 2 secs to 0.5 secs as t grows
    }
}
