using UnityEngine;

public class EnemyChase : MonoBehaviour
{

    public float moveSpeed = 3f; //how fast the enemy moves
    Rigidbody rb; //cached reference to the enemy's rigidbody
    Transform player; //who to chase
    void Start()
    {
        rb = GetComponent<Rigidbody>(); //fills cached reference to the rigidbody
        player = GameObject.FindWithTag("Player").transform; //finds the player object by its tag
        moveSpeed = GetComponent<EnemyHealth>().data.moveSpeed; //takes the type's speed from the same asset. why getcomponent: the data slot lives on enemyhelth, so we dont need a second slot that could get out of sync
    }


    void FixedUpdate()
    {
        Vector3 direction = player.position - transform.position; //the arrow from enemy to player
        direction.y = 0f; //flatten it so enemy stays on the ground
        direction = direction.normalized; //makes the arrow length 1, so speed is constant and not faster when far
        rb.linearVelocity = new Vector3(direction.x * moveSpeed, rb.linearVelocity.y, direction.z * moveSpeed); //move along the arrow, keeping current y so gravity still works
    }
}
