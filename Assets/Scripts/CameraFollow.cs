using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target; //object to follow
    public Vector3 offset = new Vector3(0f, 16f, -7f); //fixed distance from the player
    public float smoothSpeed = 10f; //how fast the camera catches up
    Vector3 smoothPosition; //where the camera would be without shake
    float shakeTime; //seconds of shake left
    float shakeStrength; //how far it jitters

    void Start()
    {
        smoothPosition = transform.position; //start from where the camera already is
    }

    void LateUpdate()
    {
        Vector3 desiredPosition = target.position + offset; //where the camera wants to be
        smoothPosition = Vector3.Lerp(smoothPosition, desiredPosition, smoothSpeed * Time.deltaTime); //same glide
        Vector3 shakeOffset = Vector3.zero; //no shake by default
        if (shakeTime > 0f && Time.timeScale > 0f) //shaking right now?
        {
            shakeTime -= Time.deltaTime; //count it down
            shakeOffset = Random.insideUnitSphere * shakeStrength; //random jitter this frame
        }
        transform.position = smoothPosition + shakeOffset; //smooth pos plus jitter
    }

    public void Shake (float strength, float duration)
    {
        if (shakeTime <= 0f || strength > shakeStrength)
            shakeStrength = strength; //big shake overrides smaller one
        shakeTime = Mathf.Max(shakeTime, duration); //never cut an ongoing shake short
    }
}
