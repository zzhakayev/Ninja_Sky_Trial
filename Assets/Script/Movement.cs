using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Movement : MonoBehaviour
{
    public float force = 14f;
    public float jumpForce = 6f;
    public Animator exitAnimator;

    private Rigidbody rb;
    private Collider playerCollider;
    private Vector2 moveInput;
    private Animator ninjaAnimator;
    private Transform ninjaVisual;
    private MidtermLevel level;
    private int coins;
    private int coinsTotal;
    private bool wasAirborne;
    private Health playerHealth;
    private const float JumpBufferSeconds = .12f;
    private const float CoyoteSeconds = .09f;
    private float jumpRequestedUntil = float.NegativeInfinity;
    private float lastGroundTime = float.NegativeInfinity;
    private float jumpUnlockTime = float.NegativeInfinity;
    private bool jumpConsumed;
    private readonly RaycastHit[] groundHits = new RaycastHit[12];
    private Camera moveCamera;
    private Material locatorMaterial;
    private Mesh locatorMesh;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        playerCollider = GetComponent<Collider>();
        level = GetComponent<MidtermLevel>();
        playerHealth = GetComponent<Health>();
    }

    void Start()
    {
        coinsTotal = GameObject.FindGameObjectsWithTag("Coin").Length;
        moveCamera = Camera.main;
        if (level != null) CreateLocator();
    }

    public void ClearMotion()
    {
        moveInput = Vector2.zero;
        wasAirborne = false;
        jumpRequestedUntil = lastGroundTime = jumpUnlockTime = float.NegativeInfinity;
        jumpConsumed = false;
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }

    public void ConnectAnimator(Animator animator, Transform visual)
    {
        ninjaAnimator = animator;
        ninjaVisual = visual;
    }

    public bool IsGrounded()
    {
        if (playerCollider == null || rb == null || !playerCollider.enabled) return false;
        // A rising body is not grounded just because its feet are still near a platform.
        if (rb.linearVelocity.y > .5f) return false;
        Bounds bounds = playerCollider.bounds;
        float radius = Mathf.Clamp(Mathf.Min(bounds.extents.x, bounds.extents.z) * .55f, .08f, .32f);
        float distance = Mathf.Max(.05f, bounds.extents.y - radius + .16f);
        int count = Physics.SphereCastNonAlloc(bounds.center, radius, Vector3.down,
            groundHits, distance, ~0, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < count; i++)
        {
            var hit = groundHits[i];
            if (hit.collider == null || hit.collider.attachedRigidbody == rb ||
                hit.collider.transform.IsChildOf(transform)) continue;
            if (hit.normal.y >= .55f) return true;
        }
        return false;
    }

    void Update()
    {
        if (JuicePass.Transitioning || (level != null && level.ExitPending) ||
            (playerHealth != null && playerHealth.IsDead) || Time.timeScale == 0f)
        {
            jumpRequestedUntil = float.NegativeInfinity;
            return;
        }
        if (transform.position.y < -12f)
        {
            if (playerHealth != null) playerHealth.DieFromFall();
            else
            {
                GameAudio.PlayFailure();
                JuicePass.ChangeScene(SceneManager.GetActiveScene().name, JuicePass.Event.Death, transform.position);
            }
            return;
        }

        if (ninjaAnimator != null)
        {
            Vector3 velocity = rb.linearVelocity;
            velocity.y = 0f;
            ninjaAnimator.SetFloat("Speed", Mathf.Clamp01(velocity.magnitude / 2.5f));
            ninjaAnimator.SetBool("isGrounded", IsGrounded());

            if (ninjaVisual != null && velocity.sqrMagnitude > 0.15f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(velocity.normalized, Vector3.up);
                ninjaVisual.rotation = Quaternion.Slerp(ninjaVisual.rotation, targetRotation, Time.deltaTime * 12f);
            }
        }
    }

    public void OnMove(InputValue value)
    {
        moveInput = playerHealth != null && playerHealth.IsDead ? Vector2.zero : value.Get<Vector2>();
    }

    public void OnJump(InputValue value)
    {
        if (!value.isPressed || JuicePass.Transitioning || Time.timeScale == 0f ||
            (level != null && level.ExitPending) || (playerHealth != null && playerHealth.IsDead)) return;
        jumpRequestedUntil = Time.time + JumpBufferSeconds;
    }

    private void ExecuteJump()
    {
        jumpRequestedUntil = lastGroundTime = float.NegativeInfinity;
        jumpConsumed = true;
        jumpUnlockTime = Time.time + .14f;
        wasAirborne = true;
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        GameAudio.Play("Jump", 0.75f);
        if (playerCollider != null)
            JuicePass.Burst(JuicePass.Event.Jump, new Vector3(transform.position.x, playerCollider.bounds.min.y + .08f, transform.position.z));
    }

    void FixedUpdate()
    {
        if (JuicePass.Transitioning || (level != null && level.ExitPending) ||
            (playerHealth != null && playerHealth.IsDead)) return;
        bool grounded = IsGrounded() && Time.time >= jumpUnlockTime;
        if (grounded)
        {
            lastGroundTime = Time.time;
            jumpConsumed = false;
        }
        if (!grounded) wasAirborne = true;
        else if (wasAirborne)
        {
            wasAirborne = false;
            if (playerCollider != null)
                JuicePass.Burst(JuicePass.Event.Landing, new Vector3(transform.position.x, playerCollider.bounds.min.y + .08f, transform.position.z));
        }
        if (!jumpConsumed && Time.time <= jumpRequestedUntil &&
            (grounded || Time.time - lastGroundTime <= CoyoteSeconds)) ExecuteJump();
        Vector3 direction;
        if (moveCamera == null) moveCamera = Camera.main;
        Camera cam = moveCamera;
        if (cam != null)
        {
            Vector3 forward = cam.transform.forward;
            Vector3 right = cam.transform.right;
            forward.y = 0f;
            right.y = 0f;
            forward.Normalize();
            right.Normalize();
            direction = right * moveInput.x + forward * moveInput.y;
        }
        else direction = new Vector3(moveInput.x, 0f, moveInput.y);
        if (direction.sqrMagnitude > 1f) direction.Normalize();
        rb.AddForce(direction * force, ForceMode.Acceleration);
        Vector3 horizontal = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
        float maxSpeed = level != null ? 5f : 25f;
        if (horizontal.magnitude > maxSpeed)
        {
            Vector3 clamped = horizontal.normalized * maxSpeed;
            rb.linearVelocity = new Vector3(clamped.x, rb.linearVelocity.y, clamped.z);
        }
    }

    private void CreateLocator()
    {
        if (playerCollider == null) return;
        Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
        if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Unlit/Color");
        if (shader == null) return;
        var marker = new GameObject("Player Visibility Ring", typeof(MeshFilter), typeof(MeshRenderer));
        marker.transform.SetParent(transform, false);
        marker.transform.localPosition = new Vector3(0f, transform.InverseTransformPoint(playerCollider.bounds.center - Vector3.up * playerCollider.bounds.extents.y).y + .065f, 0f);
        const int segments = 40;
        var vertices = new Vector3[segments * 2];
        var indices = new int[segments * 6];
        for (int i = 0; i < segments; i++)
        {
            float a = i * Mathf.PI * 2f / segments;
            Vector3 direction = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            vertices[i * 2] = direction * .49f;
            vertices[i * 2 + 1] = direction * .57f;
            int next = ((i + 1) % segments) * 2;
            int k = i * 6;
            indices[k] = i * 2; indices[k + 1] = next + 1; indices[k + 2] = i * 2 + 1;
            indices[k + 3] = i * 2; indices[k + 4] = next; indices[k + 5] = next + 1;
        }
        locatorMesh = new Mesh { name = "Player locator ring" };
        locatorMesh.vertices = vertices; locatorMesh.triangles = indices;
        locatorMesh.RecalculateNormals(); locatorMesh.RecalculateBounds();
        marker.GetComponent<MeshFilter>().sharedMesh = locatorMesh;
        locatorMaterial = new Material(shader);
        locatorMaterial.color = new Color(1f, .83f, .32f);
        if (locatorMaterial.HasProperty("_BaseColor")) locatorMaterial.SetColor("_BaseColor", new Color(1f, .83f, .32f));
        var renderer = marker.GetComponent<MeshRenderer>();
        renderer.sharedMaterial = locatorMaterial;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows = false;
    }

    private void OnDestroy()
    {
        if (locatorMaterial != null) Destroy(locatorMaterial);
        if (locatorMesh != null) Destroy(locatorMesh);
    }

    void OnTriggerEnter(Collider other)
    {
        if (JuicePass.Transitioning || (playerHealth != null && playerHealth.IsDead)) return;
        if (other.CompareTag("Coin"))
        {
            JuicePass.Burst(JuicePass.Event.Pickup, other.transform.position);
            Destroy(other.gameObject);
            coins++;
            if (level != null) level.CollectCoin();
            GameAudio.Play("Pickup", 0.8f);
        }

        if (other.CompareTag("Exit"))
        {
            if (level != null) level.TryExit();
            else if (exitAnimator != null && exitAnimator.GetBool("Open")) Debug.Log("You win!");
        }
    }

    void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            Health health = GetComponent<Health>();
            if (health != null) health.TakeDamage(1);
        }
    }
}
