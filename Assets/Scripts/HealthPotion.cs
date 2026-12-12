using UnityEngine;

public class HealthPotion : MonoBehaviour
{

    public float healAmount = 25f; //how much one potion heals
    public float lifetime = 20f; //for how many seconds it will be available

    void Start()
    {
        Destroy(gameObject, lifetime); //timed, self delete
    }

    void Update()
    {
        transform.Rotate(0f, 90f * Time.deltaTime, 0f, Space.World); //slow flat spin so it reads as a pickup
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerHealth ph = other.GetComponent<PlayerHealth>(); //is it the player?
        if (ph == null)
            return; //enemies and projectiles are ignored
        if (!ph.IsHurt())
            return; //at full health, leave it on the ground for later
        ph.Heal(healAmount); //heal
        Destroy(gameObject); //potion used up
    }
}
