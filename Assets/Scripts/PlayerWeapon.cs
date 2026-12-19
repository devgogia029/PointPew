using UnityEngine;

public class PlayerWeapon : MonoBehaviour
{

    public WeaponData weapon; //weapon asset in use. Every number bow comes from here
    public WeaponData[] upgrades; //the ladder in order. Knife, Axe, later Pistol, Shotgun, AK
    int level; //which rung you are on. 0 is first
    public Transform aimPivot; //pivot that turns toward the mouse
    float nextFireTime; //clock time when the next throw is allowed
    public CrateSpawner crateSpawner; //so the weapon can see current crate
    void Start()
    {
        weapon = upgrades[0]; //every run starts on knife
    }

    void Update()
    {
        if (Time.time < nextFireTime)
            return; //still on cooldown, so stop here and skip this frame
        EnemyHealth[] enemies = FindObjectsByType<EnemyHealth>(); //gets every enemy in the scene
        Transform nearest = null; //was EnemyHealth instead of transform
        float nearestDistance = weapon.range; //start at max range, so anything further is ignored automatically
        for (int i = 0; i < enemies.Length; i++) //go through every enemy by index
        {
            Vector3 toEnemy = enemies[i].transform.position - transform.position; //arrow from player to enemy
            toEnemy.y = 0f; //flatten it, so height doesnt affect dist or angle
            float distance = toEnemy.magnitude; //length of the arrow, which is how far away it is
            float angle = Vector3.Angle(aimPivot.forward, toEnemy); //angle between where the gun points and where the enemy is
            if (distance <= nearestDistance && angle <= weapon.coneAngle / 2f && !SpawnCheck.WallBetween(transform.position, enemies[i].transform.position)) //inside range, closer than the best so far, and inside the cone AND nothing solid in between
            {
                nearest = enemies[i].transform; //new best target | was nearest = enemies[i]
                nearestDistance = distance; //so the next enemy must beat this one
            }
        }
        GameObject crate = crateSpawner.GetCurrentCrate(); //the crate on map, if any
        if (crate !=null)
        {
            Vector3 toCrate = crate.transform.position - transform.position; //arrow from you to crate
            toCrate.y = 0f; //flatten it, same as for enemies
            if (toCrate.magnitude <= nearestDistance && Vector3.Angle(aimPivot.forward, toCrate) <= weapon.coneAngle / 2f && !SpawnCheck.WallBetween(transform.position, crate.transform.position)) //in the cone and closer than the nearest enemy. nearestDistance is already the closest enemy's distance, so any closer zombie wins
                nearest = crate.transform; //the crate becomes the target
        }
        if (nearest == null)
            return; //nothing in the cone, so no throw
        Vector3 throwDirection = nearest.position - transform.position; //aim the knife at enemy or crate, not laser line | was nearest.transform.position
        throwDirection.y = 0f; //keep it flat, so knife flies level
        Quaternion throwRotation = Quaternion.LookRotation(throwDirection); //turns that direction into a rotation the knife can use
        for (int p = 0; p < weapon.pellets; p++) //once per pellet, Knife, axe, pistol, ak fire 1, shotgun fires 5
        {
            float offset = 0f; //this pellets angle away from the target line
            if (weapon.pellets > 1)
                offset = Mathf.Lerp(-weapon.spreadAngle / 2f, weapon.spreadAngle / 2f, p / (weapon.pellets - 1f)); //spreads pellets evenly accross the fan. With 5 pellets at 30 degrees, thats -15, -7.5, 0, 7.5, 15
            Quaternion pelletRotation = throwRotation * Quaternion.Euler(0f, offset, 0f); //turns the throw direction by that offset. Multiplying rotations adds them together
            GameObject projectile = Pool.instance.Get(weapon.projectilePrefab, transform.position, pelletRotation); //reuse a knife/axe/bullet instead of making new one
            KnifeProjectile knife = projectile.GetComponent<KnifeProjectile>(); //garbs the script
            knife.damage = weapon.damage; //damage
            knife.speed = weapon.projectileSpeed; //speed
            knife.pierceLeft = weapon.pierceCount; //pierce
            knife.falloff = weapon.pierceFallOff; //falloff
            knife.spinSpeed = weapon.spinSpeed; //spin
        }
        nextFireTime = Time.time + weapon.fireInterval; //starts cooldown
    }

    public void Upgrade()
    {
        if (level >= upgrades.Length - 1)
            return; //already on last weapon
        level++; //up one rung
        weapon = upgrades[level]; //swap to weapons asset
        Effects.instance.WeaponPopup(weapon.weaponName.ToUpper() + "!"); //eg AXE!, PISTOL!
        Effects.instance.Shake(0.2f, 0.15f); //small punch
        Debug.Log("Upgraded to " + weapon.weaponName); //confirms it in console
    }

    public int GetLevel()
    {
        return level; //the director asks which rung youre on. Knife 0, axe 1, pistol 2, shotgun 3, ak 4
    }

    public bool IsMaxLevel()
    {
        return level >= upgrades.Length - 1; //the last indes means AK
    }
}
