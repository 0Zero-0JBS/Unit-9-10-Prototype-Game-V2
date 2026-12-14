using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyScript : MonoBehaviour
{
    [Header("Enemy Mechanics")]
    [SerializeField] private float enemySpeed = 7f;
    [SerializeField] private int enemyMaxHealth = 35;
    [SerializeField] private int enemyDamage = 10;
    public int scoreValue = 100;
    private int enemyCurrentHealth;

    private Transform playerTransform;
    private Rigidbody2D rb;
    private float direction = 1f;
    private Vector3 spawnPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spawnPosition = transform.position;
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) playerTransform = playerObj.transform;
        EnemySpawn();
    }

    // Update is called once per frame
    private void Update()
    {
        
    }

    private void FixedUpdate()
    {
        EnemyMovement();
    }

    public void EnemySpawn()
    {
        enemyCurrentHealth = enemyMaxHealth;
        transform.position = spawnPosition;
        gameObject.SetActive(true);
    }

    public void EnemyMovement()
    {
        if (playerTransform == null) return;
        Vector2 moveDir = (playerTransform.position - transform.position).normalized;
        rb.linearVelocity = moveDir * enemySpeed;
    }

    public void EnemyTakeDamage(int damageTaken)
    {
        enemyCurrentHealth -= damageTaken;

        if (enemyCurrentHealth <= 0)
        {
            ScoreTimeManager.Instance.AddScore(scoreValue);
            Destroy(gameObject); // Change to gameObject.SetActive(false) if later using pooling/respawning
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Deal damage if colliding with the Player
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerScript player = collision.gameObject.GetComponent<PlayerScript>();
            if (player != null)
            {
                player.PlayerTakeDamage(enemyDamage);
            }
        }
        // Flip patrol direction when hitting walls or obstacles
        else if (collision.gameObject.CompareTag("Wall"))
        {
            FlipDirection();
        }
    }

    private void FlipDirection()
    {
        direction *= -1f;
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * direction;
        transform.localScale = scale;
    }
}
