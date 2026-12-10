using UnityEngine;


[CreateAssetMenu(fileName = "NewEnemy", menuName = "Point n Pew/Enemy")]
public class EnemyData : ScriptableObject
{
    public string enemyName = "Walker"; //display name
    public float maxHealth = 20f; //hit points
    public float moveSpeed = 3f; //walking speed. Keeping it under 7
    public float contactDamage = 10f; //how much 1 touch takes off your health

}
