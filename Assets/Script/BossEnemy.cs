using System.Collections;
using UnityEngine;
using UnityEngine.Pool;
using Unity.Profiling;

public class BossEnemy : MonoBehaviour
{
    public int maxHP = 8;
    public int CurrentHP { get; private set; }
    public Transform target;
    public MidtermLevel level;
    private Renderer bossRenderer;
    private GameObject activeWarning;
    private bool defeated;
    // Phase two: 3 shots per ~1.6 seconds; 7 seconds lifetime.
    private const int PoolCapacity = 24;
    private ObjectPool<BossProjectile> projectilePool;
    private Transform poolRoot;
    private MaterialPropertyBlock projectileColor;
    private static readonly ProfilerMarker RentMarker = new ProfilerMarker("Ninja.BossProjectile.Get");

    void Start()
    {
        CurrentHP = maxHP;
        EnemyVisualRig visualRig = GetComponent<EnemyVisualRig>();
        bossRenderer = visualRig != null ? visualRig.PrimaryRenderer : GetComponent<Renderer>();
        if (bossRenderer != null && bossRenderer.GetComponent<JuiceHitFlash>() == null)
            bossRenderer.gameObject.AddComponent<JuiceHitFlash>();
        WarmProjectilePool();
        StartCoroutine(AttackRoutine());
    }

    void Update()
    {
        if (target == null || defeated) return;
        Vector3 direction = target.position - transform.position;
        direction.y = 0;
        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion look = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, look, Time.deltaTime * 2f);
        }
        transform.localScale = Vector3.one * (1.55f + Mathf.Sin(Time.time * 3f) * 0.04f);
    }

    public void TakeHit()
    {
        if (defeated || CurrentHP <= 0 || JuicePass.Transitioning) return;
        CurrentHP--;
        GameAudio.EnemySound("BossHit", transform.position, 0.85f);
        JuicePass.StrongHit(transform.position + Vector3.up * .15f, bossRenderer);
        if (CurrentHP <= 0)
        {
            defeated = true;
            GameAudio.Play("Death", 0.8f);
            JuicePass.Burst(JuicePass.Event.Death, transform.position);
            if (activeWarning != null) Destroy(activeWarning);
            if (level != null) level.OnBossDefeated();
            Destroy(gameObject);
            return;
        }
    }

    IEnumerator AttackRoutine()
    {
        yield return new WaitForSeconds(2f);
        while (!defeated && target != null)
        {
            bool secondPhase = CurrentHP <= maxHP / 2;
            GameAudio.EnemySound("BossWarn", transform.position);
            Vector3 mark = target.position;
            GameObject warning = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            warning.name = "Guardian Warning Marker";
            activeWarning = warning;
            warning.transform.position = new Vector3(mark.x, Mathf.Max(0.08f, mark.y - 0.53f), mark.z);
            warning.transform.localScale = new Vector3(1.4f, 0.035f, 1.4f);
            Renderer markRenderer = warning.GetComponent<Renderer>();
            if (markRenderer != null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null) shader = Shader.Find("Standard");
                if (shader != null)
                {
                    markRenderer.material = new Material(shader);
                    markRenderer.material.color = new Color(1f, 0.18f, 0.23f);
                }
            }
            Collider markerCollider = warning.GetComponent<Collider>();
            if (markerCollider != null) Destroy(markerCollider);
            yield return new WaitForSeconds(secondPhase ? 0.45f : 0.72f);
            if (warning != null) Destroy(warning);
            activeWarning = null;
            if (target == null || defeated) yield break;
            Vector3 direction = (target.position + Vector3.up * 0.2f - transform.position).normalized;
            GameAudio.EnemySound("EnemyAttack", transform.position, 0.85f);
            int count = secondPhase ? 3 : 1;
            for (int i = 0; i < count; i++)
            {
                float angle = secondPhase ? (i - 1) * 13f : 0f;
                SpawnShot(Quaternion.Euler(0f, angle, 0f) * direction, secondPhase ? 6f : 5.2f);
            }
            yield return new WaitForSeconds(secondPhase ? 1.15f : 1.75f);
        }
    }

    private void WarmProjectilePool()
    {
        // Scene-local root allows existing shots to expire even after boss defeat.
        poolRoot = new GameObject("Guardian Projectile Pool").transform;
        projectileColor = new MaterialPropertyBlock();
        Color red = new Color(1f, 0.22f, 0.25f);
        projectileColor.SetColor("_BaseColor", red);
        projectileColor.SetColor("_Color", red);
        projectilePool = new ObjectPool<BossProjectile>(CreateProjectile, null,
            shot => shot.gameObject.SetActive(false),
            shot => Destroy(shot.gameObject), true, PoolCapacity, PoolCapacity);
        var warmup = new BossProjectile[PoolCapacity];
        for (int i = 0; i < warmup.Length; i++) warmup[i] = projectilePool.Get();
        for (int i = 0; i < warmup.Length; i++) projectilePool.Release(warmup[i]);
    }

    private BossProjectile CreateProjectile()
    {
        GameObject shot = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        shot.name = "Boss Projectile";
        shot.SetActive(false);
        shot.transform.SetParent(poolRoot, false);
        shot.transform.localScale = Vector3.one * 0.48f;
        shot.GetComponent<Collider>().isTrigger = true;
        Rigidbody rb = shot.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
        Renderer renderer = shot.GetComponent<Renderer>();
        if (renderer != null) renderer.SetPropertyBlock(projectileColor);
        BossProjectile projectile = shot.AddComponent<BossProjectile>();
        projectile.SetPool(projectilePool);
        return projectile;
    }

    void SpawnShot(Vector3 direction, float speed)
    {
        if (projectilePool == null || projectilePool.CountInactive == 0) return;
        using (RentMarker.Auto())
        {
            BossProjectile projectile = projectilePool.Get();
            projectile.Launch(transform.position + direction * 1.25f, direction, speed);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Health health = collision.gameObject.GetComponent<Health>();
            if (health != null) health.TakeDamage(1);
        }
    }
}
