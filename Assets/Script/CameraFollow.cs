
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Transform arenaCenter;
    public float referenceAspect = 16f / 9f;
    public float portraitZoomStrength = 0.6f;

    private Vector3 offset;
    private Camera cam;
    private Vector3 smoothedFocus, followVelocity;
    private bool focusInitialized;
    private const float SmoothTime = .105f;

    void Awake()
    {
        cam = GetComponent<Camera>();
    }

    void Start()
    {
        if (target != null)
        {
            offset = transform.position - target.position;
            smoothedFocus = target.position;
            focusInitialized = true;
        }
    }

    void LateUpdate()
    {
        if (target == null || cam == null)
            return;

        bool isPortrait = cam.aspect < 1f;

        Vector3 focus = target.position;

        if (isPortrait && arenaCenter != null)
        {
            focus = arenaCenter.position;
        }

        float ratio = referenceAspect / cam.aspect;

        float zoom = 1f + Mathf.Max(0f, ratio - 1f)
            * portraitZoomStrength;

        // Snap on respawn/large teleports, but smooth regular movement.
        if (!focusInitialized || (smoothedFocus - focus).sqrMagnitude > 25f)
        {
            smoothedFocus = focus;
            followVelocity = Vector3.zero;
            focusInitialized = true;
        }
        else if (Time.deltaTime > 0f)
            smoothedFocus = Vector3.SmoothDamp(smoothedFocus, focus, ref followVelocity,
                SmoothTime, Mathf.Infinity, Time.deltaTime);
        transform.position = smoothedFocus + offset * zoom + JuicePass.CameraOffset(transform);
    }
}
