using System.Collections;
using UnityEngine;

// Guardian uses a real URP Lit Shader Graph, with no material allocated per hit.
public sealed class JuiceHitFlash : MonoBehaviour
{
    static readonly int FlashId = Shader.PropertyToID("_FlashAmount");
    static readonly int BaseId = Shader.PropertyToID("_BaseColor");
    private Renderer target;
    private MaterialPropertyBlock block;
    private Material original;
    private Coroutine routine;
    private bool ready;

    void Awake()
    {
        target = GetComponent<Renderer>();
        var graphMaterial = Resources.Load<Material>("Week13/HitFlash");
        if (target == null || graphMaterial == null || !graphMaterial.HasProperty(FlashId) || !graphMaterial.HasProperty(BaseId))
        {
            Debug.LogError("Week13: use Tools > Ninja Week 13 > Create Hit Flash Shader Graph before building.");
            return;
        }
        original = target.sharedMaterial;
        Color color = original != null && original.HasProperty(BaseId) ? original.GetColor(BaseId) : Color.magenta;
        target.sharedMaterial = graphMaterial;
        block = new MaterialPropertyBlock();
        target.GetPropertyBlock(block);
        block.SetColor(BaseId, color);
        block.SetFloat(FlashId, 0);
        target.SetPropertyBlock(block);
        ready = true;
    }

    public void Flash()
    {
        if (!ready || !JuicePass.EffectsOn) return;
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(FlashRoutine());
    }
    IEnumerator FlashRoutine()
    {
        Set(1f);
        yield return new WaitForSeconds(.08f);
        for (float a = 1f; a > 0; a -= Time.deltaTime / .05f) { Set(a); yield return null; }
        Set(0);
        routine = null;
    }
    void Set(float value)
    {
        if (!ready || target == null) return;
        target.GetPropertyBlock(block);
        block.SetFloat(FlashId, value);
        target.SetPropertyBlock(block);
    }
    public void Clear() { if (routine != null) StopCoroutine(routine); routine = null; Set(0); }
    void OnDisable() { Clear(); }
}
