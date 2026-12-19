using UnityEngine;

public class KnifeProjectile : MonoBehaviour
{

    public float speed = 15f; //how fast the knife moves
    public float damage = 10f; //how much damage the knife does
    public float lifetime = 2f; //sconds before it deletes itself if it hits nothing
    public int pierceLeft = 1; //enemies this projectile can still hit. weapon sets it
    public float falloff = 0.5f; //damage multiplier per pierce.
    public float spinSpeed; //visual spin
    Vector3 direction; //flight direction, looked in at launch
    EnemyHealth lastHit; //the enemy we just hit, so cant hit it twice in a row
    float dieTime; //clock time when knife goes back to the pool if it hits nothing

    private void OnEnable() //runs everytime the knife is switched on, new or reused
    {
        direction = transform.forward; //look at the launch direction, same as before
        dieTime = Time.time + lifetime; //replaces Destroy(gameObject, lifetime)
        lastHit = null; //forget the last enemy from its previous flight
    }


    void Update()
    {
        if (Time.time >= dieTime)
        {
            Pool.instance.Release(gameObject); //back to pool
            return; //stop, dont move a switched-off knife
        }
        transform.position += direction * speed * Time.deltaTime; //move along the locked direction, not the spinning forward
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World); //spn flat around the up axis, like a disc sceen from top-down camera. at 0 spin, nothing happens
    }

    void OnTriggerEnter(Collider other) //Unity calls this when knife's trigger touches another collider
    {
        if (other.CompareTag("Wall"))
        {
            Pool.instance.Release(gameObject); //back to pool instead of destroying
            return;
        }

        Crate crate = other.GetComponent<Crate>(); //did we hit a crate?
        if (crate != null) //yes
        {
            crate.TakeHit(); //count the hit
            Pool.instance.Release(gameObject); //back to pool instead of destroying
            return; //done, skip the enemy check below
        }    
        EnemyHealth enemy = other.GetComponent<EnemyHealth>(); //checks if the thing hits an enemy, and gets its health script if it does
        if (enemy == null || enemy == lastHit) //null means it hits something else, like floor or player, so ignore
            return; //not an enemy, or the one we just hit, so ignore it
        enemy.TakeDamage(damage); //hurt the enemy
        lastHit = enemy; //remember it
        pierceLeft--; //one fewer enemy left to pierce
        if (pierceLeft <= 0)
            Pool.instance.Release(gameObject); //back to pool instead of destroying
        else damage *= falloff; //keep flying, but weaker

    }
}
