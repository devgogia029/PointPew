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
        Vector3 spawnPosition = player.position;
        for (int attempt = 0; attempt < 10; attempt++)
        {
            float angle = Random.Range(0f, 360f); //random direction around you
            float distance = Random.Range(minDistance, maxDistance); //random distance, near or far
            Vector3 offset = new Vector3(Mathf.Cos(angle * Mathf.Deg2Rad), 0f, Mathf.Sin(angle * Mathf.Deg2Rad)) * distance; //same trick like enemies
            spawnPosition = player.position + offset; //the point around you
            spawnPosition.x = Mathf.Clamp(spawnPosition.x, -arenaHalfSize, arenaHalfSize); //stays on floor on x axis
            spawnPosition.z = Mathf.Clamp(spawnPosition.z, -arenaHalfSize, arenaHalfSize); //same with z axis
            if (!SpawnCheck.IsBlocked(spawnPosition, 1.5f)) //clear spot?
                break; //use it
        }
        spawnPosition.y = 0.5f; //half of potions height, so it sits on floor
        currentPotion = Instantiate(potionPrefab, spawnPosition, Quaternion.identity); //create it and remember it
    }

    public GameObject GetCurrentPotion() //arrow asks for this
    {
        return currentPotion; //null once picked up or has arrived
    }
}
