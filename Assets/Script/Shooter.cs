using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Pool;
using Unity.Profiling;

public class Shooter : MonoBehaviour
{
    public GameObject bulletPrefab;
    public AudioClip shootClip;
    public float cooldown = 0.3f;

    // 3 seconds lifetime / 0.3 seconds cooldown = at most about 11 live bullets.
    private const int PoolCapacity = 16;
    private ObjectPool<Bullet> bulletPool;
    private Transform poolRoot;
    private static readonly ProfilerMarker RentMarker = new ProfilerMarker("Ninja.PlayerProjectile.Get");

    private void Start()
    {
        if (bulletPrefab == null) return;
        if (bulletPrefab.GetComponent<Bullet>() == null)
        {
            Debug.LogError("Player bullet prefab needs a Bullet component.");
            return;
        }
        // Keep pooled objects in the level scene, not under the moving player.
        poolRoot = new GameObject("Player Projectile Pool").transform;
        poolRoot.gameObject.SetActive(false);
        bulletPool = new ObjectPool<Bullet>(CreateBullet, null,
            bullet => bullet.gameObject.SetActive(false),
            bullet => Destroy(bullet.gameObject), true, PoolCapacity, PoolCapacity);

        // Hold all rentals until the pool is fully prewarmed.
        var warmup = new Bullet[PoolCapacity];
        for (int i = 0; i < warmup.Length; i++) warmup[i] = bulletPool.Get();
        for (int i = 0; i < warmup.Length; i++) bulletPool.Release(warmup[i]);
        poolRoot.gameObject.SetActive(true);
    }

    private Bullet CreateBullet()
    {
        GameObject instance = Instantiate(bulletPrefab, poolRoot);
        instance.SetActive(false);
        Bullet bullet = instance.GetComponent<Bullet>();
        bullet.SetPool(bulletPool);
        return bullet;
    }

    private float nextShot;
    private Vector3 shootDirection = Vector3.forward;

    public void OnMove(InputValue value)
    {
        Vector2 move = value.Get<Vector2>();

        Vector3 direction = new Vector3(
            move.x,
            0f,
            move.y
        );

        if (direction.magnitude > 0.1f)
        {
            shootDirection = direction.normalized;
        }
    }

    public void OnFire(InputValue value)
    {
        if (value.isPressed)
        {
            Shoot();
        }
    }

    public void Shoot()
    {
        if (Time.timeScale == 0f || JuicePass.Transitioning || GameOverScreen.IsOpen ||
            Time.time < nextShot || bulletPool == null || bulletPool.CountInactive == 0)
            return;

        nextShot = Time.time + cooldown;

        Vector3 spawnPosition =
            transform.position + shootDirection * 0.9f;

        using (RentMarker.Auto())
        {
            Bullet bullet = bulletPool.Get();
            bullet.Launch(spawnPosition, Quaternion.LookRotation(shootDirection));
        }

        GameAudio.Play("Fire", 0.65f);
    }
}
