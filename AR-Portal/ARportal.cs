using UnityEngine;

public class ARPortal : MonoBehaviour
{
    [Header("References")]
    [SerializeField] Transform arCamera;
    [SerializeField] Transform maskQuad;      // child Quad, uses PortalMask material
    [SerializeField] Renderer panoramaSphere; // child Sphere, uses PortalPanorama material

    [Header("Portal")]
    [SerializeField] float width = 1.2f;
    [SerializeField] float height = 2.2f;
    [SerializeField] float sphereRadius = 5f;
    [SerializeField] float yawOffset = 0f;

    const int Equal = 3, Always = 8;
    Material mat;
    bool inside;
    float prevZ;

    void Awake()
    {
        if (!arCamera) arCamera = Camera.main.transform;
        mat = panoramaSphere.material; // instance

        maskQuad.localScale = new Vector3(width, height, 1f);
        maskQuad.localPosition = new Vector3(0f, height * 0.5f, 0f);

        panoramaSphere.transform.localScale = Vector3.one * sphereRadius * 2f;
        panoramaSphere.transform.SetParent(null, true); // world-space, follows camera

        prevZ = transform.InverseTransformPoint(arCamera.position).z;
        Apply();
    }

    void OnDestroy()
    {
        if (panoramaSphere) Destroy(panoramaSphere.gameObject);
    }

    void LateUpdate()
    {
        panoramaSphere.transform.position = arCamera.position;

        Vector3 lp = transform.InverseTransformPoint(arCamera.position);
        bool inBounds = Mathf.Abs(lp.x) < width * 0.5f && lp.y > 0f && lp.y < height;

        // -z = in front of the portal, +z = past it
        if (inBounds)
        {
            if (prevZ < 0f && lp.z >= 0f) inside = true;
            else if (prevZ >= 0f && lp.z < 0f) inside = false;
        }
        prevZ = lp.z;

        Apply();
    }

    void Apply()
    {
        mat.SetInt("_StencilComp", inside ? Always : Equal);
        mat.SetFloat("_Rotation", Mathf.Repeat(transform.eulerAngles.y + yawOffset, 360f));
    }
}