using UnityEngine;

public class PlayerAim : MonoBehaviour
{

    public Transform aimPivot; //child object that turns towards the mouse
    Camera cam; //cached main camera. so we do not look it up every frame
    Plane groundPlane; //invisible flat plane at floor level, used to find where mouse points
    void Start()
    {
        cam = Camera.main; //grabs the camera tagged main camera
        groundPlane = new Plane(Vector3.up, Vector3.zero); //a plane facing up at height 0, same as ground
    }


    void Update()
    {
        if (Time.timeScale == 0f)
            return;
        Ray ray = cam.ScreenPointToRay(Input.mousePosition); //a line shot from the camera through the mouse position on screen
        float distance; //will store how far along that line hits the floor
        if (groundPlane.Raycast(ray, out distance)) //true if the line hits the floor, and fills in distance
        {
            Vector3 hitPoint = ray.GetPoint(distance); //real world point on the floor under the mouse
            Vector3 aimDirection = hitPoint - transform.position; //direction from player to pointer
            aimDirection.y = 0f; //flatten it, so turns only left and right, not up down
            if (aimDirection.sqrMagnitude > 0.01f) //guard so we dont try to face a zero direction, throwing a warning
                aimPivot.rotation = Quaternion.LookRotation(aimDirection); //turn the pivot to face the mouse
        }
    }
}
