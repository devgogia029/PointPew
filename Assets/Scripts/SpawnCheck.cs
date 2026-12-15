using UnityEngine;


public static class SpawnCheck //static class, no object needed, any script calls it
{
    public static bool IsBlocked(Vector3 position, float radius)
    {
        Collider[] hits = Physics.OverlapSphere(position, radius); //every collider inside an invisible ball at that point
        foreach (Collider hit in hits) //look at each one
            if (hit.CompareTag("Wall")) //wall or obstacle?
                return true; //yes, so this spot is blocked
        return false; //nothing solid nearby, so its safe
    }

    public static bool WallBetween(Vector3 from, Vector3 to) //if true any wall tagged collider sits on the straight line from - to
    {
        from.y = 1f; //check at knife height, so line doesnt skim the ground
        to.y = 1f; //same on target end
        Vector3 direction = to - from; //arrow from you to target
        RaycastHit[] hits = Physics.RaycastAll(from, direction.normalized, direction.magnitude); //everything the line touches, stopping at target
        foreach (RaycastHit hit in hits) //look at each thing the line touched
            if (hit.collider.CompareTag("Wall")) //a wall, rock or barrier is in the way
                return true; //blocked
        return false; //clear line of sight
    }
}