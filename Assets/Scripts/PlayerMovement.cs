using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(Animator), typeof(SpriteRenderer))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 5f;
    public float jumpSpeed = 12f;
    public float fallMultiplier = 2.5f;
    public float lowJumpMultiplier = 2f;
    public float coyoteTime = 0.1f;
    public float jumpBufferTime = 0.1f;

    [Header("Camera")]
    public float cameraSmoothX = 0.12f;
    public float cameraSmoothY = 0.08f;
    public float cameraMaxLagY = 1.5f;

    [Header("Respawn")]
    public float fallLimit = -10f;
    public float respawnSoundDelay = 0.5f;
    Rigidbody2D rb;
    Animator anim;
    SpriteRenderer sr;
    Vector3 startPos;
    bool isGrounded;
    float lastGroundedTime = float.NegativeInfinity;
    float lastJumpPressTime = float.NegativeInfinity;

    Transform cam;
    Vector3 camOffset;
    Vector2 camVelocity;

    InputAction moveAction;
    InputAction jumpAction;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        startPos = transform.position;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        anim.updateMode = AnimatorUpdateMode.Normal;
        GetComponent<Collider2D>().sharedMaterial = new PhysicsMaterial2D { friction = 0f, bounciness = 0f };

        moveAction = new InputAction("Move", InputActionType.Value);
        moveAction.AddCompositeBinding("1DAxis")
            .With("Negative", "<Keyboard>/a")
            .With("Positive", "<Keyboard>/d");
        moveAction.AddCompositeBinding("1DAxis")
            .With("Negative", "<Keyboard>/leftArrow")
            .With("Positive", "<Keyboard>/rightArrow");
        moveAction.AddBinding("<Gamepad>/leftStick/x");

        jumpAction = new InputAction("Jump", InputActionType.Button);
        jumpAction.AddBinding("<Keyboard>/space");
        jumpAction.AddBinding("<Gamepad>/buttonSouth");
    }

    void OnEnable()
    {
        moveAction.Enable();
        jumpAction.Enable();
    }

    void OnDisable()
    {
        moveAction.Disable();
        jumpAction.Disable();
    }

    void OnDestroy()
    {
        moveAction.Dispose();
        jumpAction.Dispose();
    }

    void Start()
    {
        AudioManager.Play(Sfx.Spawn);
        SetUpCamera();
    }

    void SetUpCamera()
    {
        if (Camera.main == null) return;

        cam = Camera.main.transform;
        camOffset = cam.position - transform.position;
        cam.SetParent(null, true);

        foreach (Canvas canvas in GetComponentsInChildren<Canvas>())
            canvas.transform.SetParent(cam, true);
    }

    void Update()
    {
        Jump();
        UpdateAnimator();
        CheckFall();
    }

    void LateUpdate()
    {
        if (cam == null) return;

        Vector3 target = transform.position + camOffset;
        Vector3 p = cam.position;
        p.x = Mathf.SmoothDamp(p.x, target.x, ref camVelocity.x, cameraSmoothX);
        p.y = Mathf.SmoothDamp(p.y, target.y, ref camVelocity.y, cameraSmoothY);
        p.y = Mathf.Clamp(p.y, target.y - cameraMaxLagY, target.y + cameraMaxLagY);
        cam.position = p;
    }

    void FixedUpdate()
    {
        float x = moveAction.ReadValue<float>();
        Vector2 v = rb.linearVelocity;
        v.x = x * speed;

        float g = Physics2D.gravity.y * rb.gravityScale * Time.fixedDeltaTime;
        if (v.y < 0) v.y += g * (fallMultiplier - 1f);
        else if (v.y > 0 && !jumpAction.IsPressed()) v.y += g * (lowJumpMultiplier - 1f);

        rb.linearVelocity = v;

        isGrounded = false;
    }

    void Jump()
    {
        if (isGrounded && rb.linearVelocity.y <= 0.1f) lastGroundedTime = Time.time;
        if (jumpAction.WasPressedThisFrame()) lastJumpPressTime = Time.time;

        if (Time.time - lastJumpPressTime > jumpBufferTime) return;
        if (Time.time - lastGroundedTime > coyoteTime) return;

        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpSpeed);
        isGrounded = false;
        lastJumpPressTime = lastGroundedTime = float.NegativeInfinity;
        AudioManager.Play(Sfx.Whoosh);
    }

    void UpdateAnimator()
    {
        float x = moveAction.ReadValue<float>() * speed;
        anim.SetFloat("Speed", Mathf.Abs(x));
        anim.SetFloat("YVelocity", rb.linearVelocity.y);
        anim.SetBool("IsGrounded", isGrounded && rb.linearVelocity.y <= 0.1f);
        if (Mathf.Abs(x) > 0.1f) sr.flipX = x < 0;
    }

    void CheckFall()
    {
        if (transform.position.y >= fallLimit) return;

        AudioManager.Play(Sfx.DeathVoice);
        AudioManager.Play(Sfx.Respawn, respawnSoundDelay);

        rb.position = startPos;
        transform.position = startPos;
        rb.linearVelocity = Vector2.zero;
        lastJumpPressTime = lastGroundedTime = float.NegativeInfinity;

        if (cam == null) return;
        cam.position = startPos + camOffset;
        camVelocity = Vector2.zero;
    }

    void OnCollisionStay2D(Collision2D col)
    {
        foreach (ContactPoint2D contact in col.contacts)
            if (contact.normal.y > 0.5f) isGrounded = true;
    }
}