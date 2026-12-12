using UnityEngine;
using TMPro;

public class HUD : MonoBehaviour
{
    public PlayerHealth playerHealth; //where we read health from. We drag player in
    public RectTransform healthFill; //red bar we shrink
    public TMP_Text timerText; //timer text
    public TMP_Text killText; //kill count text
    public static int kills; //static means it belongs to the HUD class itself, not one object. Any script can reach it as HUD.kills without need a slot
    public CrateSpawner crateSpawner; //where we read the count from
    public TMP_Text crateText; //counter text
    public PlayerWeapon playerWeapon; //drag the player in here

    void Start()
    {
        kills = 0; //statics survive a scene reload, so without this your kills would carry over after pressing R
    }

    
    void Update()
    {
        healthFill.localScale = new Vector3(playerHealth.GetHealthPercent(), 1f, 1f); //squashes the red bar's width to match health. Half health means half width
        int seconds = Mathf.FloorToInt(Time.timeSinceLevelLoad); //whole seconds since the round started. It stops on game over because timeScale is 0, and resets on R
        timerText.text = (seconds / 60) + ":" + (seconds % 60).ToString("00"); //minutes, colon, then leftover seconds. "00" pads it, so 65 seconds shows 1:05
        killText.text = "Kills: " + kills; //shows the current count
        if (playerWeapon.IsMaxLevel())
            crateText.text = "MAX WEAPON"; // show this instead of counter
        else //still upgrading
            crateText.text = "Next Weapon Upgrade: " + crateSpawner.GetCratesOpened() + "/" + crateSpawner.cratesPerUpgrade; //your original line
    }
}
