using UnityEngine;

public class HealingPickup : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        Health health = other.GetComponent<Health>();
        if (health == null || health.IsDead || health.CurrentHP >= health.maxHP || JuicePass.Transitioning) return;
        health.Heal(1);
        Destroy(gameObject);
    }
}
