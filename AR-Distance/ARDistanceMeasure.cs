using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.Collections.Generic;
using TMPro;

[RequireComponent(typeof(ARRaycastManager))]
public class ARDistanceMeasure : MonoBehaviour
{
    public ARRaycastManager raycastManager;
    public ARPlaneManager planeManager;
    public GameObject markerPrefab;
    public LineRenderer lineRenderer;
    public TextMeshProUGUI distanceText;

    private List<ARRaycastHit> hits = new List<ARRaycastHit>();
    private Vector3? pointA;
    private Vector3? pointB;
    private GameObject markerA;
    private GameObject markerB;

    void Awake()
    {
        lineRenderer.positionCount = 0;
        lineRenderer.useWorldSpace = true;
        distanceText.text = "";
    }

    void Update()
    {
        if (Input.touchCount == 0) return;
        Touch touch = Input.GetTouch(0);
        if (touch.phase != TouchPhase.Began) return;
        if (IsOverUI(touch.position)) return;

        if (raycastManager.Raycast(touch.position, hits, TrackableType.PlaneWithinPolygon))
        {
            PlacePoint(hits[0].pose.position);
        }
    }

    bool IsOverUI(Vector2 screenPos)
    {
        if (UnityEngine.EventSystems.EventSystem.current == null) return false;
        return UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject(0);
    }

    void PlacePoint(Vector3 pos)
    {
        if (pointA == null)
        {
            pointA = pos;
            markerA = Instantiate(markerPrefab, pos, Quaternion.identity);
            lineRenderer.positionCount = 0;
            distanceText.text = "";
        }
        else if (pointB == null)
        {
            pointB = pos;
            markerB = Instantiate(markerPrefab, pos, Quaternion.identity);
            DrawLine();
            ShowDistance();
            SetPlanesVisible(false);
        }
        else
        {
            Destroy(markerA);
            Destroy(markerB);
            pointA = pos;
            pointB = null;
            markerA = Instantiate(markerPrefab, pos, Quaternion.identity);
            lineRenderer.positionCount = 0;
            distanceText.text = "";
            SetPlanesVisible(true);
        }
    }

    void SetPlanesVisible(bool visible)
    {
        foreach (var plane in planeManager.trackables)
        {
            plane.gameObject.SetActive(visible);
        }
    }

    void DrawLine()
    {
        lineRenderer.positionCount = 2;
        lineRenderer.SetPosition(0, pointA.Value);
        lineRenderer.SetPosition(1, pointB.Value);
    }

    void ShowDistance()
    {
        float dist = Vector3.Distance(pointA.Value, pointB.Value);
        distanceText.text = dist.ToString("F2") + " m";
    }
}