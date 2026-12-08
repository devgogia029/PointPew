using UnityEngine;

public class Crate : MonoBehaviour
{
    public bool isUpgrade; //true for gold crate. Spawner sets it
    public CrateSpawner spawner; //who to tell when it breaks
    public int hitsToBreak = 5; //hits from any weapon. It counts hits, not damage
    int hits; //hits taken so far

    public void TakeHit()
    {
        if (hits >= hitsToBreak)
            return; //already broken, so two knives in one frame cannot count  twice
        hits++; //one more hit
        transform.localScale *= 0.92f; //shrinks a little each hit, so you see it taking damage
        if (hits >= hitsToBreak)
        {
            spawner.CrateOpened(isUpgrade); //tells the spawner, which counts it or upgrades you
            Destroy(gameObject); //crate breaks
        }
    }
}
