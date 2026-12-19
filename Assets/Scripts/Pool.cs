using UnityEngine;
using System.Collections.Generic; //Dictionary and Queue

public class Pool : MonoBehaviour
{

    public static Pool instance; //for all scripts to reach
    Dictionary<GameObject, Queue<GameObject>> spare = new Dictionary<GameObject, Queue<GameObject>>(); // per prefab: switched off copies waiting to be reused
    Dictionary<GameObject, GameObject> prefab0f = new Dictionary<GameObject, GameObject>(); //per copy: which prefab it came from, so goes back to right queue\

    void Awake()
    {
        instance = this; //register this object
    }

    public GameObject Get(GameObject prefab, Vector3 position, Quaternion rotation) //using this instead of Instantiate
    {
        if (!spare.ContainsKey(prefab)) //first time anyone asks for this prefab?
            spare[prefab] = new Queue<GameObject>(); //make empty queue for it
        if (spare[prefab].Count > 0) //switched off copy is waiting
        {
            GameObject obj = spare[prefab].Dequeue(); //take out of queue
            obj.transform.SetPositionAndRotation(position, rotation); // move it before switching on, so OnEnable sees the right spot and direction
            obj.SetActive(true); //switch it on, which runs its OnEnable
            return obj; //reused, nothing new created
        }
        GameObject fresh = Instantiate(prefab, position, rotation, transform); //none spare, so make new one, pretend under pool to keep hierarchy tidy
        prefab0f[fresh] = prefab; //remember where it came from
        return fresh; //brand new copy
    }

    public void Release(GameObject obj) //use this instead of Destroy
    {
        if (!obj.activeSelf)
            return; //already released, eg two hits in one frame, so dont queue it twice
        obj.SetActive(false); //switch it off, so it vanished and stops running
        if (prefab0f.TryGetValue(obj, out GameObject prefab)) //did it come from pool?
            spare[prefab].Enqueue(obj); //yes, put it back in line
        else
            Destroy(obj); // not ours, so just destroy it like before
    }
}
