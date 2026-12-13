using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{

    public float maxHealth = 100f; //full health
    public float hitCooldown = 1f; //seconds of safety after a hit
    public GameObject gameOverText; //hidden text shown on death. Drag it in from inspector
    float health; //current health
    float nextHitTime; //when you can be hit again
    bool isDead; //true once player is dead, so nothing runs twice
    void Start()
    {
        health = maxHealth; //starts at full health
    }


    void Update()
    {
        if (isDead && Input.GetKeyDown(KeyCode.R)) //dead And R pressed this frame
        {
            Time.timeScale = 1f; //unfreezes time first, or the reloaded scene starts frozen
            SceneManager.LoadScene(SceneManager.GetActiveScene().name); //reloads Arena from scratch, enemies gone and full health
        }
    }
    private void OnCollisionStay(Collision collision) //Unity calls this every physics step while something is touch player collider
    {
        if (isDead)
            return; //dead players cannot be hurt again
        if (Time.time < nextHitTime)
            return; //still in the cooldown, safety window
        EnemyHealth enemy = collision.gameObject.GetComponent<EnemyHealth>(); //what touched us?
        if (enemy == null)
            return; //not an enemy, so ignore
        health -= enemy.data.contactDamage; //each type hurts differently. Beast hits 3 times harder than walker
        nextHitTime = Time.time + hitCooldown; //start safety window
        Effects.instance.Shake(0.3f, 0.2f); //jolt screen
        Debug.Log("Player Health: " + health); //shows health in the console until HUD is built
        if (health <= 0)
            Die(); //out of health, game over
    }

    void Die()
    {
        isDead = true; //remembers player is dead
        gameOverText.SetActive(true); //shows GAME OVER text
        Time.timeScale = 0f; //freezes the game, enemies, knife, physics. Update still runs, R still works
    }

    public float GetHealthPercent() //public so HUD can ask for it
    {
        return Mathf.Max(health, 0f) / maxHealth; //100 of 100 gives 1, 50 gives 0.5. Max stops it going -ve if a hit overshoots 0
    }

    public void Heal(float amount)
    {
        if (isDead)
            return; //no healing after game ends
        health = Mathf.Min(health + amount, maxHealth); //add, but never above 100
        Debug.Log("Healed. Player Health: " + health); //confirms it in console
    }

    public bool IsHurt() //potion spawner
    {
        return !isDead && health < maxHealth; //alive and missing some health
    }
}
