using UnityEngine;

public class EnemyHealth : MonoBehaviour
{

    public EnemyData data; //enemy's stats asset. One slot, and the other scripts read it from here
    float health; //current health of the enemy
    void Start()
    {
        health = data.maxHealth; //starting health is full health
    }

    public void TakeDamage(float amount) //public so the knife can call it from another script
    {
        if (health <= 0)
            return; //already dead, Two knives can hit in the same frame, and Destroy only happens at the end of the frame, so without this one enemy could  count as 2 kills
        health -= amount; //subtracts the damage from current health
        if (health <= 0)
        {
            HUD.kills++; //adds one to kill count
            Destroy(gameObject); //same as before
        }
    }
}
