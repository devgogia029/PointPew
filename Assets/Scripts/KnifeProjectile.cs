using UnityEngine;

public class KnifeProjectile : MonoBehaviour
{

    public float speed = 15f; //how fast the knife moves
    public float damage = 10f; //how much damage the knife does
    public float lifetime = 2f; //sconds before it deletes itself if it hits nothing
    void Start()
    {
        Destroy(gameObject, lifetime); //timed self-delete, so missed knives dont pile up in the scene
    }


    void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime); //moves the knife forward every frame
    }

    void OnTriggerEnter(Collider other) //Unity calls this when knife's trigger touches another collider
    {
        EnemyHealth enemy = other.GetComponent<EnemyHealth>(); //checks if the thing hits an enemy, and gets its health script if it does
        if (enemy != null) //null means it hits something else, like floor or player, so ignore
        {
            enemy.TakeDamage(damage); //hurt the enemy
            Destroy(gameObject); //knife is used up
        }

    }
}
