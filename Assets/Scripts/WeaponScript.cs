using UnityEngine;

public class WeaponScript : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerScript player;

    [Header("Weapon Mechanics")]
    [SerializeField] private int weaponDamage = 12;
    [SerializeField] private int weaponRange = 30;
    [SerializeField] private int weaponTravelSpeed = 5;
    [SerializeField] private float attackCooldown = 0.5f;
    [SerializeField] private float timeTillDestroy = 5f;

    private float nextAttackTime = 0f;
    private Vector3 localStartPosition;
    private Vector3 fireOrigin;
    private Vector2 fireDirection;
    private bool isFiring = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (player == null)
        {
            player = GetComponentInParent<PlayerScript>();
        }
            
        // Records where weapon is spawned to track its range.
        localStartPosition = transform.localPosition;
    }

    // Update is called once per frame
    void Update()
    {
        if (isFiring)
        {
            WeaponTravel();
            WeaponRange();
        }
    }

    public void FireWeapon()
    {
        // Prevents firing if already mid-flight or on cooldown
        if (isFiring || Time.time < nextAttackTime)
        {
            return;
        }
            
        fireOrigin = transform.position;
        fireDirection = (player != null) ? player.LastMoveDirection : Vector2.right;
        isFiring = true;
        nextAttackTime = Time.time + attackCooldown;

        Destroy(gameObject, timeTillDestroy);
    }

    // Call this when hitting an enemy for example via trigger collider or attack hitbox.
    public void WeaponDealDamage(EnemyScript targetEnemy)
    {
        if (targetEnemy != null)
        {
            targetEnemy.EnemyTakeDamage(weaponDamage);
            ResetWeapon();
        }
    }

    public void WeaponRange()
    {
        // Calculate distance traveled from the spawn point
        float distanceTraveled = Vector3.Distance(fireOrigin, transform.position);

        if (distanceTraveled >= weaponRange)
        {
            ResetWeapon();
        }
    }

    public void WeaponTravel()
    {
        // Moves in world space along the direction the player was aiming when fired
        transform.Translate(fireDirection * weaponTravelSpeed * Time.deltaTime, Space.World);
    }

    private void ResetWeapon()
    {
        Destroy(gameObject);
    }

    // Automatically deals damage if the weapon uses a 2D Trigger Collider
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Only deals damage while actively fired
        if (isFiring && collision.CompareTag("Enemy"))
        {
            EnemyScript enemy = collision.GetComponent<EnemyScript>();
            WeaponDealDamage(enemy);
        }
        else if (isFiring && collision.CompareTag("Wall"))
        {
            ResetWeapon();
        }
    }

    public void SetDirection(Vector2 direction)
    {
        fireDirection = direction;
        fireOrigin = transform.position;
        isFiring = true;

        Destroy(gameObject, timeTillDestroy);
    }
}
