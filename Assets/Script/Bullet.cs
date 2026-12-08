using UnityEngine;
using UnityEngine.Pool;

public class Bullet : MonoBehaviour
{
    public float speed = 12f;
    private const float Lifetime = 3f;
    private Rigidbody body;
    private ObjectPool<Bullet> pool;
    private float expiresAt;
    private bool spent;

    internal void SetPool(ObjectPool<Bullet> owner) => pool = owner;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        if (body != null) body.useGravity = false;
    }

    internal void Launch(Vector3 position, Quaternion rotation)
    {
        transform.SetPositionAndRotation(position, rotation);
        gameObject.SetActive(true);
    }

    // Reset on EVERY activation, not just the first Start.
    void OnEnable()
    {
        spent = false;
        expiresAt = Time.time + Lifetime;
        if (body != null)
        {
            body.position = transform.position;
            body.rotation = transform.rotation;
            body.angularVelocity = Vector3.zero;
            body.linearVelocity = transform.forward * speed;
            body.WakeUp();
        }
    }

    void Update()
    {
        if (!spent && Time.time >= expiresAt) ReturnToPool();
    }

    void OnTriggerEnter(Collider other)
    {
        if (spent || JuicePass.Transitioning || GameOverScreen.IsOpen) return;
        BossEnemy boss = other.GetComponentInParent<BossEnemy>();
        if (boss != null)
        {
            ReturnToPool();
            boss.TakeHit();
        }
    }

    private void ReturnToPool()
    {
        if (spent) return;
        spent = true;
        if (body != null)
        {
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
        }
        if (pool != null) pool.Release(this);
        else Destroy(gameObject); // compatibility for standalone bullets
    }
}
