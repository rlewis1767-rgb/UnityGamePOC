using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Enemy : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private int health = 3;
    [SerializeField] private int contactDamage = 1;

    // NEW: shooting settings
    [Header("Shooting")]
    [SerializeField] private GameObject enemyBulletPrefab;
    [SerializeField] private float fireInterval = 1.5f;

    private Rigidbody2D rb;
    private Transform player;
    private float fireTimer; // NEW

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }

        fireTimer = fireInterval; // NEW
    }

    // NEW: counts down and fires on a steady rhythm
    private void Update()
    {
        if (player == null || enemyBulletPrefab == null)
        {
            return;
        }

        fireTimer -= Time.deltaTime;
        if (fireTimer <= 0f)
        {
            Shoot();
            fireTimer = fireInterval;
        }
    }

    // NEW: fires one bullet straight at the player
    private void Shoot()
    {
        Vector2 direction = ((Vector2)player.position - rb.position).normalized;
        GameObject bulletObj = Instantiate(enemyBulletPrefab, rb.position, Quaternion.identity);

        if (bulletObj.TryGetComponent<EnemyBullet>(out EnemyBullet bullet))
        {
            bullet.Initialize(direction);
        }
    }

    private void FixedUpdate()
    {
        if (player == null)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 direction = ((Vector2)player.position - rb.position).normalized;
        rb.linearVelocity = direction * moveSpeed;
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent<PlayerHealth>(out PlayerHealth playerHealth))
        {
            playerHealth.TakeDamage(contactDamage);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent<Bullet>(out _))
        {
            TakeDamage(1);
        }
    }

    private void TakeDamage(int damage)
    {
        health -= damage;
        if (health <= 0)
        {
            if (FindObjectsByType<Enemy>().Length <= 1)
            {
                GameUI ui = FindAnyObjectByType<GameUI>();
                if (ui != null)
                {
                    ui.ShowWin();
                }
            }

            Destroy(gameObject);
        }
    }
}
