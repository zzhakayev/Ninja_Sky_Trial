using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Health : MonoBehaviour
{
    public int maxHP = 3;
    public AudioClip hurtClip;
    public AudioClip pickupClip;

    public int CurrentHP { get; private set; }
    private bool invincible;
    private Coroutine invincibilityRoutine;
    private readonly List<Renderer> blinking = new List<Renderer>();
    private Vector3 respawnPoint;
    private GameOverScreen gameOver;
    private MidtermLevel level;
    public bool IsDead => CurrentHP <= 0;

    void Start()
    {
        CurrentHP = maxHP;
        // MidtermLevel configures the actual spawn in Awake.
        respawnPoint = transform.position;
        level = GetComponent<MidtermLevel>();
        if (level != null)
            gameOver = gameObject.AddComponent<GameOverScreen>();
    }

    public void TakeDamage(int damage)
    {
        if (invincible || CurrentHP <= 0 || JuicePass.Transitioning || (level != null && level.ExitPending)) return;
        CurrentHP = Mathf.Max(0, CurrentHP - damage);
        if (damage > 0) SkyHaptics.Pulse();
        GameAudio.Play("Hit", 0.85f);
        JuicePass.Burst(JuicePass.Event.Hurt, transform.position + Vector3.up * .25f);
        if (CurrentHP <= 0)
        {
            FinishDeath(false);
            return;
        }
        JuicePass.Impact();
        invincibilityRoutine = StartCoroutine(Invincibility());
    }

    public void DieFromFall()
    {
        if (IsDead || JuicePass.Transitioning || (level != null && level.ExitPending)) return;
        CurrentHP = 0;
        FinishDeath(true);
    }

    private void FinishDeath(bool fell)
    {
        StopBlinking();
        GameAudio.PlayFailure();
        if (gameOver != null)
        {
            var movement = GetComponent<Movement>();
            if (movement != null) movement.ClearMotion();
            gameOver.Open(this, fell);
        }
        else
            JuicePass.ChangeScene(SceneManager.GetActiveScene().name, JuicePass.Event.Death, transform.position);
    }

    // Called only by GameOverScreen after the ad service confirms an earned reward.
    internal void RestoreAfterReward()
    {
        if (!IsDead) return;
        StopBlinking();
        var body = GetComponent<Rigidbody>();
        if (body != null)
        {
            body.position = respawnPoint;
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
        }
        transform.position = respawnPoint;
        var movement = GetComponent<Movement>();
        if (movement != null) movement.ClearMotion();
        Physics.SyncTransforms();
        CurrentHP = maxHP;
        invincibilityRoutine = StartCoroutine(Invincibility());
    }

    private void StopBlinking()
    {
        if (invincibilityRoutine != null) StopCoroutine(invincibilityRoutine);
        invincibilityRoutine = null;
        foreach (Renderer r in blinking) if (r != null) r.enabled = true;
        blinking.Clear();
        invincible = false;
    }

    public void Heal(int amount)
    {
        if (CurrentHP <= 0 || JuicePass.Transitioning) return;
        CurrentHP = Mathf.Min(maxHP, CurrentHP + amount);
        JuicePass.Burst(JuicePass.Event.Pickup, transform.position);
        GameAudio.Play("Pickup", 0.8f);
    }

    IEnumerator Invincibility()
    {
        invincible = true;
        blinking.Clear();
        foreach (Renderer r in GetComponentsInChildren<Renderer>())
        {
            if (r.enabled && r.gameObject.name != "Player Visibility Ring") blinking.Add(r);
        }
        for (int i = 0; i < 8; i++)
        {
            foreach (Renderer r in blinking) if (r != null) r.enabled = i % 2 == 0;
            yield return new WaitForSeconds(0.15f);
        }
        foreach (Renderer r in blinking) if (r != null) r.enabled = true;
        blinking.Clear();
        invincible = false;
        invincibilityRoutine = null;
    }
}
