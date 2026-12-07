using UnityEngine;

public class PlayerWeapon : MonoBehaviour
{

    public WeaponData weapon; //weapon asset in use. Every number bow comes from here
    
    public Transform aimPivot; //pivot that turns toward the mouse
    float nextFireTime; //clock time when the next throw is allowed

    void Update()
    {
        if (Time.time < nextFireTime)
            return; //still on cooldown, so stop here and skip this frame
        EnemyHealth[] enemies = FindObjectsByType<EnemyHealth>(); //gets every enemy in the scene
        EnemyHealth nearest = null; //will hold the best target, null means none found yet
        float nearestDistance = weapon.range; //start at max range, so anything further is ignored automatically
        for (int i = 0; i < enemies.Length; i++) //go through every enemy by index
        {
            Vector3 toEnemy = enemies[i].transform.position - transform.position; //arrow from player to enemy
            toEnemy.y = 0f; //flatten it, so height doesnt affect dist or angle
            float distance = toEnemy.magnitude; //length of the arrow, which is how far away it is
            float angle = Vector3.Angle(aimPivot.forward, toEnemy); //angle between where the gun points and where the enemy is
            if (distance <= nearestDistance && angle <= weapon.coneAngle / 2f) //inside range, closer than the best so far, and inside the cone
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
        GameObject projectile = Instantiate(weapon.projectilePrefab, transform.position, throwRotation);
        KnifeProjectile knife = projectile.GetComponent<KnifeProjectile>(); //grabs the projectiles script
        knife.damage = weapon.damage; //hands over this weapons damage
        knife.speed = weapon.projectileSpeed; //speed of weapon
        nextFireTime = Time.time + weapon.fireInterval; //starts cooldown
    }
}
