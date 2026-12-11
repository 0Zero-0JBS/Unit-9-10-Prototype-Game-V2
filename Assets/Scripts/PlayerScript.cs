using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerScript : MonoBehaviour
{
    [Header("Player Mechanics")]
    [SerializeField] private float movementSpeed = 10f;
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private int lives = 2;
    public float respawnTime = 2f;
    private bool isInvulnerable = false;
    public float moveData;
   
    private int currentHealth;
    private Vector3 spawnPosition;

    [Header("Attack Settings")]
    [SerializeField] private float attackDuration = 0.3f;
    [SerializeField] private float attackCooldown = 0.5f;
    public bool isAttacking;
    private bool canAttack = true;

    [Header("Dash Settings")]
    [SerializeField] private float dashSpeed = 25f;
    [SerializeField] private float dashDuration = 0.2f;
    [SerializeField] private float dashCooldown = 1f;
    public bool isDashing;
    private bool canDash = true;

    [Header("Touchscreen Settings")]
    [SerializeField] private InputActionReference moveActionToUse;
    [SerializeField] private InputActionReference attackActionToUse;
    [SerializeField] private InputActionReference dashActionToUse;
    [SerializeField] private float stickSpeed = 1f;

    private Rigidbody2D rb;
    public SpriteRenderer spriteRenderer;
    private Vector2 moveInput;
    public Animator anim;

    // Tracks the last direction the player moved (defaults to the right)
    public Vector2 LastMoveDirection { get; private set; } = Vector2.right;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();

        currentHealth = maxHealth;
        spawnPosition = transform.position;
    }

    // Enable and disable the InputAction so it properly listens for input
    private void OnEnable()
    {
        if (moveActionToUse != null)
            moveActionToUse.action.Enable();

        if (attackActionToUse != null)
        {
            attackActionToUse.action.Enable();
            attackActionToUse.action.performed += OnAttack;
        }

        if (dashActionToUse != null)
        {
            dashActionToUse.action.Enable();
            dashActionToUse.action.performed += OnDash;
        }
    }

    private void OnDisable()
    {
        if (moveActionToUse != null)
            moveActionToUse.action.Disable();

        if (attackActionToUse != null)
        {
            attackActionToUse.action.performed -= OnAttack;
            attackActionToUse.action.Disable();
        }

        if (dashActionToUse != null)
        {
            dashActionToUse.action.performed -= OnDash;
            dashActionToUse.action.Disable();
        }
    }

    // Update is called once per frame
    void Update()
    {
        // This reads input every frame
        if (moveActionToUse != null)
        {
            moveInput = moveActionToUse.action.ReadValue<Vector2>();

            // Updates facing direction whenever the joystick is moved
            if (moveInput.sqrMagnitude > 0.01f)
            {
                LastMoveDirection = moveInput.normalized;
            }
        }
    }

    void FixedUpdate()
    {
        // Stops normal movement from overriding dash velocity
        if (isDashing) return;

        // Applys physics-based movement in FixedUpdate
        PlayerMovement();
    }

    public void PlayerMovement()
    {
        rb.linearVelocity = moveInput * movementSpeed * stickSpeed;
    }

    public void PlayerSurvival()
    {
        lives--;

        if (lives > 0)
        {
            Debug.Log($"Player Respawned! Lives remaining: {lives}");
            currentHealth = maxHealth;
            transform.position = spawnPosition;
            rb.linearVelocity = Vector2.zero;
        }
        else
        {
            Debug.Log("Game Over!");
            GameManager.Instance.ShowGameOver();
            gameObject.SetActive(false);
        }
    }

    public void PlayerTakeDamage(int damageTaken)
    {
        if (isInvulnerable) return;
        currentHealth -= damageTaken;
        lives--;

        ScoreTimeManager.Instance.UpdateHUD(lives, false);

        if (currentHealth <= 0)
        {
            Debug.Log("Player Died!");
            PlayerSurvival();
        }
    }

    private void OnAttack(InputAction.CallbackContext ctx)
    {
        if (canAttack && !isAttacking && !isDashing)
        {
            StartCoroutine(AttackRoutine());
        }
    }

    private IEnumerator AttackRoutine()
    {
        canAttack = false;
        isAttacking = true;

        PlayerAttack();

        yield return new WaitForSeconds(attackDuration);

        isAttacking = false;

        yield return new WaitForSeconds(attackCooldown);
        canAttack = true;
    }

    private void OnDash(InputAction.CallbackContext ctx)
    {
        if (canDash && !isDashing)
        {
            StartCoroutine(DashRoutine());
        }
    }

    private IEnumerator DashRoutine()
    {
        canDash = false;
        isDashing = true;
        isInvulnerable = true;

        // Dashes in the last direction the player moved
        rb.linearVelocity = LastMoveDirection * dashSpeed;

        yield return new WaitForSeconds(dashDuration);

        isDashing = false;
        isInvulnerable = false;

        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }

    public void PlayerAttack()
    {
        // Trigger your animation or enable your weapon hitbox here
        // For example anim.SetTrigger("Attack");
        Debug.Log($"Attacking towards {LastMoveDirection}");
    }
}
