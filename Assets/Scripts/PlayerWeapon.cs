using UnityEngine;

public class PlayerWeapon : MonoBehaviour
{
    public GameObject knifePrefab; //knife prefab that spawns
    public Transform aimPivot; //pivot that turns toward the mouse
    public float range = 10f; //max distance an enemy can be and still get targetted
    public float coneAngle = 40f; //total cone width in degrees, 20 each side of laser
    public float fireInterval = 0.5f; //time between shots
    float nextFireTime; //clock time when the next throw is allowed

    void Update()
    {
        if (Time.time < nextFireTime)
            return; //still on cooldown, so stop here and skip this frame
        EnemyHealth[] enemies = FindObjectsByType<EnemyHealth>(); //gets every enemy in the scene
        EnemyHealth nearest = null; //will hold the best target, null means none found yet
        float nearestDistance = range; //start at max range, so anything further is ignored automatically
        for (int i = 0; i < enemies.Length; i++) //go through every enemy by index
        {
            Vector3 toEnemy = enemies[i].transform.position - transform.position; //arrow from player to enemy
            toEnemy.y = 0f; //flatten it, so height doesnt affect dist or angle
            float distance = toEnemy.magnitude; //length of the arrow, which is how far away it is
            float angle = Vector3.Angle(aimPivot.forward, toEnemy); //angle between where the gun points and where the enemy is
            if (distance <= nearestDistance && angle <= coneAngle / 2f) //inside range, closer than the best so far, and inside the cone
            {
                nearest = enemies[i]; //new best target
                nearestDistance = distance; //so the next enemy must beat this one
            }
        }
        if (nearest == null)
            return; //nothing in the cone, so no throw
        Vector3 throwDirection = nearest.transform.position - transform.position; //aim the knife at enemy, not laser line
        throwDirection.y = 0f; //keep it flat, so knife flies level
        Quaternion throwRotation = Quaternion.LookRotation(throwDirection); //turns that direction into a rotation the knife can use
        Instantiate(knifePrefab, transform.position, throwRotation); //creates a knife at player, facing target
        nextFireTime = Time.time + fireInterval; //starts cooldown
    }
}
