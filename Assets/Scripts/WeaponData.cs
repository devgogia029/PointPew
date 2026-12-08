using UnityEngine;

[CreateAssetMenu(fileName = "NewWeapon", menuName = "Point n Pew/Weapon")] //it adds a Point n Pew > Weapon entry to the Create Menu
public class WeaponData : ScriptableObject //scriptableObject means "data asset" not component or object
{
    public string weaponName = "Knife"; //display name, for HUD later
    public GameObject projectilePrefab; //what gets thrown or fired
    public float damage = 10f; //damage per hit
    public float projectileSpeed = 15f; //how fast it flies
    public float range = 10f; //how far away a target can be
    public float coneAngle = 40f; //total cone width in degrees
    public float fireInterval = 0.5f; //seconds between shots
    public int pierceCount = 1; //how many enemies one projectile can hit before its used up
    public float pierceFallOff = 0.5f; //damage multiplier after each pierce. 0.5 means second enemy takes half
    public int pellets = 1; //projectiles per shot, shotgun uses 5
    public float spreadAngle = 0f; //total fan width of the pellets in degrees. 0 means all in one line
    public float spinSpeed = 0f; //visual spin in degrees per second. The axe uses this
}
