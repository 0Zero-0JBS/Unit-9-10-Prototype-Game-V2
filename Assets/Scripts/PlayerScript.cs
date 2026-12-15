using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerScript : MonoBehaviour
{
    [Header("Player Mechanics")]
    [SerializeField] private float movementSpeed = 10f;
    [SerializeField] private int maxHealth = 100;
    [SerializeField] public int lives = 2;
    [SerializeField] private float invulnerabilityTime = 1f;
    public float respawnTime = 2f;
    private bool isInvulnerable = false;
    public float moveData;
    private int currentHealth;
    private Vector3 spawnPosition;

    [Header("UI References")]
    [SerializeField] private Slider healthBarSlider;
    [SerializeField] private GameManager gameManager;

    [Header("Attack Settings")]
    [SerializeField] private WeaponScript weapon;
    [SerializeField] private Transform firePoint;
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

        if (weapon == null)
        {
            weapon = GetComponentInChildren<WeaponScript>();
        }
            
        currentHealth = maxHealth;
        spawnPosition = transform.position;

        if (healthBarSlider != null)
        {
            healthBarSlider.maxValue = maxHealth;
            healthBarSlider.value = currentHealth;
        }

        if (ScoreTimeManager.Instance != null)
        {
            ScoreTimeManager.Instance.UpdateHUD(lives, false);
        }
    }

    // Enable and disable the InputAction so it properly listens for input
    private void OnEnable()
    {
        if (moveActionToUse != null)
        {
            moveActionToUse.action.Enable();
        }
            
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
        {
            moveActionToUse.action.Disable();
        }
            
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
        if (isDashing) return;

        PlayerMovement();
    }

    public void PlayerMovement()
    {
        rb.linearVelocity = moveInput * movementSpeed * stickSpeed;
    }

    public void PlayerTakeDamage(int damageTaken)
    {
        if (isInvulnerable) return;
        currentHealth -= damageTaken;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        if (healthBarSlider != null)
        {
            healthBarSlider.value = currentHealth;
        }
            
        if (currentHealth <= 0)
        {
            Debug.Log("Player Died!");
            PlayerSurvival();
        }
        else
        {
            StartCoroutine(DamageInvulnerabilityRoutine());
        }
    }

    private IEnumerator DamageInvulnerabilityRoutine()
    {
        isInvulnerable = true;
        yield return new WaitForSeconds(invulnerabilityTime);
        isInvulnerable = false;
    }

    public void PlayerSurvival()
    {
        lives--;

        if (ScoreTimeManager.Instance != null)
        {
            ScoreTimeManager.Instance.UpdateHUD(lives, false);
        }
            
        if (lives > 0)
        {
            Debug.Log($"Player Respawned! Lives remaining: {lives}");
            currentHealth = maxHealth;

            if (healthBarSlider != null)
            {
                healthBarSlider.value = currentHealth;
            }

            transform.position = spawnPosition;
            rb.linearVelocity = Vector2.zero;
        }
        else
        {
            Debug.Log("Game Over!");

            if (gameManager != null)
            {
                gameManager.ShowGameOver();
            }

            gameObject.SetActive(false);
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

        if (AudioManager.Instance != null) AudioManager.Instance.PlayAttackSound();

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

        if (AudioManager.Instance != null) AudioManager.Instance.PlayDashSound();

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
        if (weapon != null)
        {
            // Spawn a fresh copy of the weapon prefab
            WeaponScript spawnedWeapon = Instantiate(weapon, transform.position, Quaternion.identity);

            // Tell the spawned projectile who fired it and which way to fly
            spawnedWeapon.SetDirection(LastMoveDirection);
        }
    }
}
