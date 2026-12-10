using UnityEngine;

[RequireComponent(typeof(Animation))]
public class PlatformClipMotion : MonoBehaviour
{
    public float distance = 1.5f;
    public float duration = 4f;
    public bool useRelativeClip;
    public bool moveForward;
    private AnimationClip generatedClip;

    void Start()
    {
        Animation motion = GetComponent<Animation>();
        motion.animatePhysics = true;
        AnimationClip clip = useRelativeClip ? null : Resources.Load<AnimationClip>("PlatformMotion");
        if (clip == null)
        {
            Vector3 origin = transform.localPosition;
            clip = new AnimationClip();
            clip.legacy = true;
            clip.wrapMode = WrapMode.Loop;
            float cycle = Mathf.Max(1f, duration);
            AnimationCurve x = new AnimationCurve(
                new Keyframe(0f, origin.x),
                new Keyframe(cycle * 0.25f, origin.x + distance),
                new Keyframe(cycle * 0.75f, origin.x - distance),
                new Keyframe(cycle, origin.x));
            if (useRelativeClip)
            {
                float middle = moveForward ? origin.z : origin.x;
                x = new AnimationCurve(new Keyframe(0f, middle),
                    new Keyframe(cycle * .25f, middle + distance),
                    new Keyframe(cycle * .75f, middle - distance), new Keyframe(cycle, middle));
                for (int i = 0; i < x.length; i++) x.SmoothTangents(i, 0f);
                // Explicit constant curves preserve the other coordinates of each platform.
                clip.SetCurve("", typeof(Transform), "localPosition.x", moveForward ? AnimationCurve.Constant(0f, cycle, origin.x) : x);
                clip.SetCurve("", typeof(Transform), "localPosition.y", AnimationCurve.Constant(0f, cycle, origin.y));
                clip.SetCurve("", typeof(Transform), "localPosition.z", moveForward ? x : AnimationCurve.Constant(0f, cycle, origin.z));
            }
            else clip.SetCurve("", typeof(Transform), "localPosition.x", x);
            generatedClip = clip;
        }
        motion.AddClip(clip, "PlatformMotion");
        motion.clip = clip;
        motion.Play("PlatformMotion");
    }
    private void OnDestroy()
    {
        if (generatedClip != null) Destroy(generatedClip);
    }
}
