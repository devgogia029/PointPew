using UnityEngine;

public class EnemySpawner : MonoBehaviour
{

    public GameObject enemyPrefab; //what to spawn, we will drag enemy prefab here
    public Transform player; //we spawn around the playe, so they come from all directions
    public float spawnDistance = 15f; //how far from player they will spawn, just outside camera view
    public float arenaHalfSize = 24f; //keeps spawns on the floor. Ground size 50, half is 25
    public float spawnInterwal = 2f; //seconds between spawns
    float nextSpawnTime; //when the next spawn is allowed

    void Update()
    {
        if (Time.time < nextSpawnTime)
            return; //not time yet, skip this frame
        float angle = Random.Range(0f, 360f); //random direction around the player, in degrees
        Vector3 offset = new Vector3(Mathf.Cos(angle * Mathf.Deg2Rad), 0f, Mathf.Sin(angle * Mathf.Deg2Rad)) * spawnDistance; //turns the angle into a flat direction. then stretches  it to the spawn distance
        Vector3 spawnPosition = player.position + offset; //that point on the ring around you
        spawnPosition.x = Mathf.Clamp(spawnPosition.x, -arenaHalfSize, arenaHalfSize); //keeps it on the floor on X
        spawnPosition.z = Mathf.Clamp(spawnPosition.z, -arenaHalfSize, arenaHalfSize); // same with Z
        spawnPosition.y = 1f; //capsule height, so its feet touch the floor
        Instantiate(enemyPrefab, spawnPosition, Quaternion.identity); //creates the enemy, with no rotation
        nextSpawnTime = Time.time + spawnInterwal; //starts the wait for the next one
    }
}
