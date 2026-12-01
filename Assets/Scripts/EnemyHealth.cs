using UnityEngine;

public class EnemyHealth : MonoBehaviour
{

    public float maxHealth = 100f; //maximum health of the enemy
    float health; //current health of the enemy
    void Start()
    {
        health = maxHealth; //starting health is full health
    }

    public void TakeDamage(float amount) //public so the knife can call it from another script
    {
        health -= amount; //subtracts the damage from current health
        if (health <= 0)
            Destroy(gameObject); //if health is 0, destroy the enemy
    }
}
