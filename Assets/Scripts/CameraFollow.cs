using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target; //object to follow
    public Vector3 offset = new Vector3(0f, 16f, -7f); //fixed distance from the player
    public float smoothSpeed = 10f; //how fast the camera catches up

    void LateUpdate()
    {
        Vector3 desiredPosition = target.position + offset; //where the camera wants to be
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime); //glides the camera a fraction of the way there each frame
    }
}
