using UnityEngine;

public class EnemySpawner : MonoBehaviour
{

    public GameObject enemyPrefab; //what to spawn, we will drag enemy prefab here
    public Transform player; //we spawn around the playe, so they come from all directions
    public float spawnDistance = 15f; //how far from player they will spawn, just outside camera view
    public float arenaHalfSize = 24f; //keeps spawns on the floor. Ground size 50, half is 25
    public float spawnInterval = 2f; //seconds between spawns
    float nextSpawnTime; //when the next spawn is allowed
    public float minSpawnInterval = 0.5f; //the fastest it ever spawns. Existing interval is 2 seconds
    public float startEnemySpeed = 3f; //how fast the first enemies walk
    public float maxEnemySpeed = 6f; //how fast the late enemies will be.
    public float rampDuration = 120f; //seconds until the game reaches full difficulty

    void Update()
    {
        float t = Mathf.Clamp01(Time.timeSinceLevelLoad / rampDuration); //how far into the ramp players are, from 0 at the start to 1 at full difficulty
        if (Time.time < nextSpawnTime)
            return; //not time yet, skip this frame
        float angle = Random.Range(0f, 360f); //random direction around the player, in degrees
        Vector3 offset = new Vector3(Mathf.Cos(angle * Mathf.Deg2Rad), 0f, Mathf.Sin(angle * Mathf.Deg2Rad)) * spawnDistance; //turns the angle into a flat direction. then stretches  it to the spawn distance
        Vector3 spawnPosition = player.position + offset; //that point on the ring around you
        spawnPosition.x = Mathf.Clamp(spawnPosition.x, -arenaHalfSize, arenaHalfSize); //keeps it on the floor on X
        spawnPosition.z = Mathf.Clamp(spawnPosition.z, -arenaHalfSize, arenaHalfSize); // same with Z
        spawnPosition.y = 1f; //capsule height, so its feet touch the floor
        GameObject enemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity); //same as before, but now we save the reference to the new enemy
        enemy.GetComponent<EnemyChase>().moveSpeed = Mathf.Lerp(startEnemySpeed, maxEnemySpeed, t); //sets this enemy's speed. Lerp blends bet t=0, speed 3| t = 0.5, speed 4.5| t = 1, speed 6
        nextSpawnTime = Time.time + Mathf.Lerp(spawnInterval, minSpawnInterval, t); //wait shrinks from 2 secs to 0.5 secs as t grows
    }
}
