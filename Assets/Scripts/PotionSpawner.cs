using UnityEngine;

public class PotionSpawner : MonoBehaviour
{

    public GameObject potionPrefab; //health potion prefab
    public Transform player; //potions spawn around the player
    public PlayerHealth playerHealth; //to ask whether player is hurt
    public float spawnInterval = 30f; //how much time between each spawn
    public float minDistance = 12f; //not right on top of you
    public float maxDistance = 22f; //close enough to go for
    public float arenaHalfSize = 24f; //same as other spawners
    float timer; //counts up only while youre hurt
    GameObject currentPotion; //the potion on the map now. Null means none


    void Update()
    {
        if (!playerHealth.IsHurt())
        {
            timer = 0f; //reset, so countdown starts fresh
            return; //never spawn while full or dead
        }

        if (currentPotion != null)
            return; //one is already out
        timer += Time.deltaTime; //count time spent hurt
        if (timer < spawnInterval)
            return; //not yet
        timer = 0f; //reset for next one
        float angle = Random.Range(0f, 360f); //random direction around player
        float distance = Random.Range(minDistance, maxDistance); //random distance. near or far
        Vector3 offset = new Vector3(Mathf.Cos(angle * Mathf.Deg2Rad), 0f, Mathf.Sin(angle * Mathf.Deg2Rad)) * distance; //same as crates
        Vector3 spawnPosition = player.position + offset; //point around player
        spawnPosition.x = Mathf.Clamp(spawnPosition.x, -arenaHalfSize, arenaHalfSize); //stays on the floor on X
        spawnPosition.z = Mathf.Clamp(spawnPosition.z, -arenaHalfSize, arenaHalfSize); //same with Z
        spawnPosition.y = 0.5f; //half of potions height, so it sits on floor
        currentPotion = Instantiate(potionPrefab, spawnPosition, Quaternion.identity); //create it and remember it
    }

    public GameObject GetCurrentPotion() //arrow asks for this
    {
        return currentPotion; //null once picked up or has arrived
    }
}
