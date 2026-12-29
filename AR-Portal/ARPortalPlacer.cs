using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ARPortalPlacer : MonoBehaviour
{
    [SerializeField] ARRaycastManager raycastManager;
    [SerializeField] GameObject portalPrefab;

    static readonly List<ARRaycastHit> hits = new();
    GameObject portal;

    void Update()
    {
        void Awake()
        {
            if (!portalPrefab) Debug.LogError("ARPortalPlacer: Portal Prefab not assigned", this);
            if (!raycastManager) Debug.LogError("ARPortalPlacer: Raycast Manager not assigned", this);
        }
        if (Input.touchCount == 0) return;
        Touch t = Input.GetTouch(0);
        if (t.phase != TouchPhase.Began) return;

        if (!raycastManager.Raycast(t.position, hits, TrackableType.PlaneWithinPolygon)) return;
        Pose pose = hits[0].pose;

        Vector3 away = pose.position - Camera.main.transform.position;
        away.y = 0f;
        Quaternion rot = Quaternion.LookRotation(away.normalized, Vector3.up);

        if (!portal) portal = Instantiate(portalPrefab, pose.position, rot);
        else portal.transform.SetPositionAndRotation(pose.position, rot);
    }
}