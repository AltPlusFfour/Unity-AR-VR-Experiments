using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class TapHandler : MonoBehaviour
{
    [SerializeField] ARRaycastManager raycastManager;
    [SerializeField] ARPlaneManager planeManager;
    [SerializeField] GameObject boardPrefab;
    [SerializeField] LayerMask moleLayer = ~0;

    static readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();
    Camera cam;
    GameObject board;

    void Awake()
    {
        cam = Camera.main;
        if (!boardPrefab) Debug.LogError("TapHandler: Board Prefab not assigned", this);
        if (!raycastManager) Debug.LogError("TapHandler: Raycast Manager not assigned", this);
    }

    void Update()
    {
        if (Input.touchCount == 0) return;
        Touch t = Input.GetTouch(0);
        if (t.phase != TouchPhase.Began) return;

        if (!board)
            TryPlaceBoard(t.position);
        else if (GameManager.Instance.Current == GameManager.State.Playing)
            TryHitMole(t.position);
    }

    void TryPlaceBoard(Vector2 screenPos)
    {
        // AR raycast: hits detected planes
        if (!raycastManager.Raycast(screenPos, hits, TrackableType.PlaneWithinPolygon)) return;

        Pose pose = hits[0].pose;
        board = Instantiate(boardPrefab, pose.position, Quaternion.Euler(0f, cam.transform.eulerAngles.y, 0f));

        // stop plane detection and hide plane visuals
        planeManager.enabled = false;
        foreach (var plane in planeManager.trackables) plane.gameObject.SetActive(false);

        GameManager.Instance.OnBoardPlaced(board.GetComponent<MoleSpawner>());
    }

    void TryHitMole(Vector2 screenPos)
    {
        // Physics raycast: hits mole colliders
        Ray ray = cam.ScreenPointToRay(screenPos);
        if (!Physics.Raycast(ray, out RaycastHit hit, 10f, moleLayer)) return;

        Mole mole = hit.collider.GetComponentInParent<Mole>();
        if (mole) mole.Hit();
    }
}