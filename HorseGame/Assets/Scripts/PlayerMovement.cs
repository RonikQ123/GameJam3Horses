using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 8f;
    public float jumpForce = 12f;
    public Transform groundCheck;
    public float groundCheckRadius = 0.12f;
    public LayerMask groundLayer;
    private Rigidbody2D rb;
    private InputSystem_Actions controls;
    private Vector2 moveInput;

    private bool isGrounded;
    private bool jumpHeldLastFrame;
    private int jumpsUsed;
    public int maxJumps = 2;
    public AudioSource audioSource;
    public AudioClip jumpClip;
    public AudioClip boostClip;
    public AudioClip bonusPoints;

    [SerializeField] private Animator animator;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        controls = new InputSystem_Actions();
        if (animator == null) animator = GetComponent<Animator>();
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }
    void OnEnable() => controls.Enable();
    void OnDisable() => controls.Disable();
    void Update()
    {
        moveInput = controls.Player.Move.ReadValue<Vector2>();
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        if (isGrounded) jumpsUsed = 0;
        bool jumpHeld = moveInput.y > 0.5f;
        bool jumpPressedThisFrame = jumpHeld && !jumpHeldLastFrame;
        jumpHeldLastFrame = jumpHeld;

        if (jumpPressedThisFrame && jumpsUsed < maxJumps)
        {
            Jump();
            jumpsUsed++;
        }

        float x = moveInput.x;

        if (animator != null)
        {
            bool moving = Mathf.Abs(x) > 0.1f;
            animator.SetBool("isMoving", moving);

            if (x > 0.1f) animator.SetFloat("moveX", 1f);
            else if (x < -0.1f) animator.SetFloat("moveX", -1f);
        }
    }
    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, rb.linearVelocity.y);
    }
    void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        if (audioSource && jumpClip)
            audioSource.PlayOneShot(jumpClip);
    }
    public void Boost(float boostVelocity)
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, boostVelocity);
        if (audioSource && boostClip)
            audioSource.PlayOneShot(boostClip);
    }
    public void PlayBonusSound()
    {
        if (audioSource && bonusPoints)
            audioSource.PlayOneShot(bonusPoints);
    }
    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}