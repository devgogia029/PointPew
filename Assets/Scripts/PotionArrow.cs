using UnityEngine;
using TMPro;

public class PotionArrow : MonoBehaviour
{

    public PotionSpawner potionSpawner; //where we ask for potion position
    public float edgePadding = 60f; //how far inside the screen edge the arrow stays
    RectTransform rect; //arrows screen position and rotation
    TMP_Text arrowText; // the ">"
    Camera cam; //turns world positions into screen positions

    void Start()
    {
        rect = GetComponent<RectTransform>(); //cache
        arrowText = GetComponent<TMP_Text>(); //cache
        cam = Camera.main; //game cam
    }

    void Update()
    {
        GameObject potion = potionSpawner.GetCurrentPotion(); //is potion out?
        arrowText.enabled = potion != null; //show arrow only while potion exists
        if (potion == null)
            return; //nothing to point at
        Vector3 screenPos = cam.WorldToScreenPoint(potion.transform.position); //potions spot on screen
        bool behind = screenPos.z < 0f; //true when potion behind the camera, mirroring screen spot
        if (behind)
            screenPos = new Vector3(Screen.width - screenPos.x, Screen.height - screenPos.y, 0f); //flip it back to the correct side
        rect.localScale = Vector3.one * (1f + Mathf.Sin(Time.time * 8f) * 0.15f); //same as arrow pulse
        bool onScreen = screenPos.x > edgePadding && screenPos.x < Screen.width - edgePadding && screenPos.y > edgePadding && screenPos.y < Screen.height - edgePadding && !behind; //is potion available?
        if (onScreen)
        {
            rect.position = screenPos + Vector3.up * 80f; //hover just above potion
            rect.rotation = Quaternion.Euler(0f, 0f, -90f); //pown down at it
            return; // done this frame
        }

        Vector3 center = new Vector3(Screen.width / 2f, Screen.height / 2f, 0f); //middle of screen
        Vector3 dir = screenPos - center; //from the middle towerd the potion
        if(behind)
            screenPos = center + dir.normalized * 10000f; //push it far off-screen, so the clamp pins the arrow to the edge
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg; //direction as an angle
        rect.rotation = Quaternion.Euler(0f, 0f, angle); //point ">" that way
        rect.position = new Vector3(Mathf.Clamp(screenPos.x, edgePadding, Screen.width - edgePadding), Mathf.Clamp(screenPos.y, edgePadding, Screen.height - edgePadding), 0f); //Ping to nearest screen edge
    }
}
