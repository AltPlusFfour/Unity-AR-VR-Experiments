using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class Taptoplace : MonoBehaviour
{
    // AR Raycast Manager from XR Origin
    public ARRaycastManager raycastManager;

    // 3D object/prefab that we want to place
    public GameObject objectPrefab;

    // Stores AR raycast results
    private static List<ARRaycastHit> hits = new List<ARRaycastHit>();

    void Update()
    {
        // Check if user touched the screen
        if (Input.touchCount == 0)
            return;

        // Get first touch
        Touch touch = Input.GetTouch(0);

        // Only place object when finger first touches screen
        if (touch.phase != TouchPhase.Began)
            return;

        // Check whether touch hits a detected AR plane
        if (raycastManager.Raycast(
            touch.position,
            hits,
            TrackableType.PlaneWithinPolygon))
        {
            // Get position + rotation of hit point
            Pose hitPose = hits[0].pose;

            // Create the 3D object at that location
            Instantiate(
                objectPrefab,
                hitPose.position,
                hitPose.rotation
            );
        }
    }
}