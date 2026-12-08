using UnityEngine;
using UnityEngine.Pool;

public class BossProjectile : MonoBehaviour
{
    public Vector3 direction;
    public float speed = 5f;
    private const float Lifetime = 7f;
    private ObjectPool<BossProjectile> pool;
    private float expiresAt;
    private bool spent;

    internal void SetPool(ObjectPool<BossProjectile> owner) => pool = owner;

    internal void Launch(Vector3 position, Vector3 heading, float shotSpeed)
    {
        direction = heading;
        speed = shotSpeed;
        transform.position = position;
        gameObject.SetActive(true);
    }

    void OnEnable()
    {
        spent = false;
        expiresAt = Time.time + Lifetime;
    }

    void Update()
    {
        if (spent) return;
        if (Time.time >= expiresAt)
        {
            ReturnToPool();
            return;
        }
        transform.position += direction * speed * Time.deltaTime;
    }

    void OnTriggerEnter(Collider other)
    {
        if (spent || JuicePass.Transitioning || GameOverScreen.IsOpen || !other.CompareTag("Player")) return;
        Health health = other.GetComponent<Health>();
        ReturnToPool();
        if (health != null) health.TakeDamage(1);
    }

    private void ReturnToPool()
    {
        if (spent) return;
        spent = true;
        if (pool != null) pool.Release(this);
        else Destroy(gameObject);
    }
}
