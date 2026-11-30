using UnityEngine;

public class FishHead : MonoBehaviour
{
    //public Vector3 lookAtFix = new Vector3(0, 0, 0);
    // Update is called once per frame
    void Update()
    {
        transform.LookAt(Camera.main.transform);
    }
}
