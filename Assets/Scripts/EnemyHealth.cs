using UnityEngine;

public class EnemyHealth : MonoBehaviour
{

    public EnemyData data; //enemy's stats asset. One slot, and the other scripts read it from here
    float health; //current health of the enemy
    Renderer rend; //enemy's mesh renderer, to change color
    Color baseColor; //normal Color
    float flashTimer; //seconds of white flash

    void Awake() //run once, when enemy is first created
    {
        rend = GetComponent<Renderer>(); //capsules renderer
        baseColor = rend.material.color; //remember real color once, before any flash
    }

    private void OnEnable() //runs everytime the enemy is switched on, new or reused
    {
        health = data.maxHealth; //full health again
        flashTimer = 0f; //no leftover flash
        rend.material.color = baseColor; //in case dies mid flash
    }

    public void TakeDamage(float amount) //public so the knife can call it from another script
    {
        if (health <= 0)
            return; //already dead, Two knives can hit in the same frame, and Destroy only happens at the end of the frame, so without this one enemy could  count as 2 kills
        health -= amount; //subtracts the damage from current health
        rend.material.color = Color.white; //flash white
        flashTimer = 0.12f; //for a split second
        if (health <= 0)
        {
            HUD.kills++; //adds one to kill count
            Effects.instance.DeathPuff(transform.position, baseColor); //burst in enemy's color
            if (data.maxHealth >= 100f)
                Effects.instance.Shake(0.25f, 0.15f); //only big ones shake screen like beast
            Pool.instance.Release(gameObject); //back to pool instead of destroying
        }
    }

    void Update()
    {
        if (flashTimer <= 0f)
            return; //if not flashing, so stop here
        flashTimer -= Time.deltaTime; //countdown
        if (flashTimer <= 0f)
            rend.material.color = baseColor; //back to normal
    }
}
