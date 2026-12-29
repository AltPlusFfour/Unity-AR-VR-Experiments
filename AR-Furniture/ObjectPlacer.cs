using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

[RequireComponent(typeof(ARRaycastManager))]
public class ObjectPlacer : MonoBehaviour
{
    public GameObject[] prefabs;
    public float minScale = 0.1f;
    public float maxScale = 5f;

    int index;
    GameObject spawned;
    ARRaycastManager rayManager;
    static readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();

    void Awake()
    {
        rayManager = GetComponent<ARRaycastManager>();
    }

    public void SelectPrefab(int i)
    {
        index = Mathf.Clamp(i, 0, prefabs.Length - 1);
        if (spawned != null)
        {
            Vector3 pos = spawned.transform.position;
            Quaternion rot = spawned.transform.rotation;
            Vector3 scl = spawned.transform.localScale;
            Destroy(spawned);
            spawned = Instantiate(prefabs[index], pos, rot);
            spawned.transform.localScale = scl;
        }
    }

    void Update()
    {
        if (Input.touchCount == 1) HandleSingleTouch();
        else if (Input.touchCount == 2 && spawned != null) HandleTwoTouch();
    }

    void HandleSingleTouch()
    {
        Touch t = Input.GetTouch(0);
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(t.fingerId)) return;
        if (!rayManager.Raycast(t.position, hits, TrackableType.PlaneWithinPolygon)) return;

        Pose pose = hits[0].pose;

        if (spawned == null)
        {
            if (t.phase == TouchPhase.Began)
                spawned = Instantiate(prefabs[index], pose.position, Quaternion.identity);
        }
        else if (t.phase == TouchPhase.Moved)
        {
            spawned.transform.position = pose.position;
        }
    }

    void HandleTwoTouch()
    {
        Touch a = Input.GetTouch(0);
        Touch b = Input.GetTouch(1);

        Vector2 prevA = a.position - a.deltaPosition;
        Vector2 prevB = b.position - b.deltaPosition;
        Vector2 prevVec = prevB - prevA;
        Vector2 curVec = b.position - a.position;

        float prevDist = prevVec.magnitude;
        float curDist = curVec.magnitude;
        if (prevDist > 0.01f)
        {
            float s = Mathf.Clamp(spawned.transform.localScale.x * (curDist / prevDist), minScale, maxScale);
            spawned.transform.localScale = Vector3.one * s;
        }

        float angle = Vector2.SignedAngle(prevVec, curVec);
        spawned.transform.Rotate(0f, -angle, 0f);
    }

    public void ClearObject()
    {
        if (spawned != null) Destroy(spawned);
        spawned = null;
    }
}