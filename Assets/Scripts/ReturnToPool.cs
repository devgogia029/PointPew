using UnityEngine;

public class ReturnToPool : MonoBehaviour
{
    private void OnParticleSystemStopped()
    {
        Pool.instance.Release(gameObject); //back to pool instead of destroy
    }
}
