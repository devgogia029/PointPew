using UnityEngine;
using TMPro;

public class CrateArrow : MonoBehaviour
{
    public CrateSpawner crateSpawner; //where we ask for the current crate
    public float edgePadding = 60f; //how far inside the screen edge the arrow stays
    RectTransform rect; //the arrow's screen position and rotation
    TMP_Text arrowText; //the ">" itself, so we can hide it
    Camera cam; //turns world positions into screen positions

    void Start()
    {
        rect = GetComponent<RectTransform>(); //cache it
        arrowText = GetComponent<TMP_Text>(); //cache it
        cam = Camera.main; //game camera
    }

    // Update is called once per frame
    void Update()
    {
        GameObject crate = crateSpawner.GetCurrentCrate(); //is the crate out?
        arrowText.enabled = crate != null; //show the arrow only while crate exists
        if (crate == null)
            return; //nothing to point at
        Vector3 screenPos = cam.WorldToScreenPoint(crate.transform.position); //the crates spot on screen. in pixels. Off-screen gives values outside the screen
        bool behind = screenPos.z < 0f; //true when crate behind the camera, mirrors the spot
        if (behind)
            screenPos = new Vector3(Screen.width - screenPos.x, Screen.height - screenPos.y, 0f); //flip it back to the correct side
        rect.localScale = Vector3.one * (1f + Mathf.Sin(Time.time * 8f) * 0.15f); //small animation, pulsing animation
        bool onScreen = screenPos.x > edgePadding && screenPos.x < Screen.width - edgePadding && screenPos.y > edgePadding && screenPos.y < Screen.height - edgePadding && !behind; //is the crate visible?
        if (onScreen)
        {
            rect.position = screenPos + Vector3.up * 80f; //hower just above the crate
            rect.rotation = Quaternion.Euler(0f, 0f, -90f); //point down at it
            return;
        }

        Vector3 center = new Vector3(Screen.width / 2f, Screen.height / 2f, 0f); //middle of the screen
        Vector3 dir = screenPos - center; //from the middle toward the crate
        if (behind)
            screenPos = center + dir.normalized * 10000f; //push it far off-screen, so the clamp pins the arrow to the edge
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg; //that direction as an angle in degrees
        rect.rotation = Quaternion.Euler(0f, 0f, angle); //point the ">" that way
        rect.position = new Vector3(Mathf.Clamp(screenPos.x, edgePadding, Screen.width - edgePadding), Mathf.Clamp(screenPos.y, edgePadding, Screen.height - edgePadding), 0f); //pin to the screen edge nearest the crate
    }
}
