using System.Collections;
using System.Collections.Generic;
//using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(Camera))]
public class MultipleTargetCamera : MonoBehaviour
{
    public List<Transform> targets;
    public Vector3 offset;
    public float smoothTime = 0.5f;
    //public float minZoom = 40f;
    //public float maxZoom = 10f;
    //public float zoomLimiter = 1f;
    public float normalMult = 2f;
    private Vector3 velocity;
    private Camera cam;
    private void Start()
    {
        cam = GetComponent<Camera>();
    }
    //called after player movement and other update funcs
    private void LateUpdate()
    {
        if (targets.Count == 0)
        {
            return;
        }
        Move();
        //Zoom();
    }
    void Move()
    {
        //Vector3 centerPoint = GetCenterPoint();
        //centerPoint.y = -centerPoint.y;
        Vector3 newPosition = offset + targets[0].position + ((targets[0].position - targets[1].position).normalized * normalMult);

        //Vector3 newPosition = centerPoint * 2.5f;//targets[0].position - (centerPoint.normalized * 2);


        if (newPosition.y < 0)
        {
            newPosition.y = 0;
        }
        //smoothing
        transform.position = Vector3.SmoothDamp(transform.position, newPosition, ref velocity, smoothTime);
        //look at boss
        transform.LookAt(targets[1]);
        //transform.rotation = Quaternion.LookRotation(centerPoint);
    }
    /*void Zoom()
    {
        float newZoom = Mathf.Lerp(maxZoom, minZoom, GetGreatestDistance() / zoomLimiter);
        cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, newZoom, Time.deltaTime);
    }
    float GetGreatestDistance()
    {
        var camBounds = new Bounds(targets[0].position, Vector3.zero);
        for (int i = 0; i < targets.Count; i++)
        {
            camBounds.Encapsulate(targets[i].position);
        }
        return camBounds.size.x;
    }*/
    Vector3 GetCenterPoint()
    {
        if (targets.Count == 1)
        {
            return targets[0].position;
        }
        // bounds is a class in unity that can encapsulate multiple objects
        // basically drawing a square around all our objects we want
        var camBounds = new Bounds(targets[0].position, Vector3.zero);
        for (int i = 0; i < targets.Count; i++)
        {
            camBounds.Encapsulate(targets[i].position);
        }
        return camBounds.center;
    }
}
