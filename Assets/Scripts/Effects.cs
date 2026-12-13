using UnityEngine;
using TMPro;

public class Effects : MonoBehaviour
{

    public static Effects instance; //any script can use
    public GameObject deathPuffPrefab; //Deathpuff prefab
    public CameraFollow cameraFollow; //Main Cam for shake
    public TMP_Text weaponPopupText; //upgrade word
    float popupTimer; //seconds left on popup

    void Awake()
    {
        instance = this; //register this object
    }

    void Start()
    {
        weaponPopupText.gameObject.SetActive(false); //hidden until upgrade
    }

    public void DeathPuff(Vector3 position, Color color)
    {
        GameObject puff = Instantiate(deathPuffPrefab, position, Quaternion.identity); //spawn burst
        ParticleSystem.MainModule main = puff.GetComponent<ParticleSystem>().main; //main settings
        main.startColor = color; //same as enemy
    }

    public void Shake(float strength, float duration)
    {
        cameraFollow.Shake(strength, duration); //shake it
    }

    public void WeaponPopup(string word)
    {
        weaponPopupText.text = word; //eg - SHOTGUN!
        weaponPopupText.gameObject.SetActive(true); //show it
        popupTimer = 1.5f; //on screen for 1.5s

    }

    void Update()
    {
        if (popupTimer <= 0f)
            return; //nothing showing
        popupTimer -= Time.deltaTime; //count down
        float t = 1f - popupTimer / 1.5f; //0 at the start, 1 at the end
        float scale = t < 0.15f ? Mathf.Lerp(2f, 1f, t / 0.15f) : 1f; //starts double size, punches down to normal
        weaponPopupText.transform.localScale = Vector3.one * scale; //apply punch
        weaponPopupText.alpha = popupTimer < 0.5f ? popupTimer / 0.5f : 1f; //fade out over the last half second
        if (popupTimer <= 0f)
            weaponPopupText.gameObject.SetActive(false); //hide once done
    }
}
