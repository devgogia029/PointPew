using UnityEngine;

public class CrateSpawner : MonoBehaviour
{

    public GameObject cratePrefab; //normal brown crate
    public GameObject upgradeCratePrefab; //gold crate
    public Transform player; //crates spawn around the player
    public PlayerWeapon playerWeapon; //who gets upgraded
    public float minDistance = 12f; //closest a crate can appear, just off-screen
    public float maxDistance = 22f; //furthest it can appear
    public float arenaHalfSize = 24f; //keeps crates on the floor. Raise it when arena grows
    public float crateInterval = 8f; //seconds after breaking one before the next appears
    public int cratesPerUpgrade = 10; //empty crates before the gold one
    int cratesOpened; //empties broken since the last upgrade
    GameObject currentCrate; //the crate on the map now. Null means none
    float nextCrateTime; //when the next crate may appear

    void Start()
    {
        nextCrateTime = Time.time + crateInterval; //first crate arrives a few seconds in
    }


    void Update()
    {
        if (playerWeapon.IsMaxLevel())
            return; //maxed out, so never spawn another crate
        if (currentCrate != null)
            return; //one is already out
        if (Time.time < nextCrateTime)
            return; //not time yet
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
        spawnPosition.y = 0.75f; //half of crates size
        bool upgrade = cratesOpened >= cratesPerUpgrade; //after 10 empties, the next one is gold
        GameObject prefab = upgrade ? upgradeCratePrefab : cratePrefab; //? : picks gold if upgrade is true, brown otherwise
        currentCrate = Instantiate(prefab, spawnPosition, Quaternion.identity); //creates it and remembers it
        Crate crate = currentCrate.GetComponent<Crate>(); //grabs its script
        crate.isUpgrade = upgrade; //tells it which kind it is
        crate.spawner = this; //tells it who to report to
    }

    public void CrateOpened(bool wasUpgrade) //crate calls this when breaks
    {
        if (wasUpgrade) //gold crate
        {
            playerWeapon.Upgrade(); //next weapon
            cratesOpened = 0; //counter starts over
        }
        else if (cratesOpened < cratesPerUpgrade) //an empty crate, so count it
        cratesOpened++;
        nextCrateTime = Time.time + crateInterval; //starts the wait for next crate
    }

    public int GetCratesOpened()
    {
        return cratesOpened;
    }

    public GameObject GetCurrentCrate()
    {
        return currentCrate; //for arrow and the weapon
    }

    public void ForceUpgradeNext()
    {
        if (cratesOpened < cratesPerUpgrade)
            cratesOpened = cratesPerUpgrade; //jump counter to full, so next crate spawnes gold. HUD shows 5 / 5
    }
}
