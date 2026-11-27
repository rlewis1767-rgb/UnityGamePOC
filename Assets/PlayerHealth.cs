using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 5;
    [SerializeField] private float invulnerabilityTime = 1f;
    [SerializeField] private GameUI gameUI;

    private int currentHealth;
    private float invulnerabilityTimer;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    private void Start()
    {
        if (gameUI != null)
        {
            gameUI.UpdateHealth(currentHealth, maxHealth);
        }
    }

    private void Update()
    {
        if (invulnerabilityTimer > 0f)
        {
            invulnerabilityTimer -= Time.deltaTime;
        }
    }

    public void TakeDamage(int damage)
    {
        if (invulnerabilityTimer > 0f) return;

        currentHealth = Mathf.Max(currentHealth - damage, 0);
        invulnerabilityTimer = invulnerabilityTime;

        if (gameUI != null)
        {
            gameUI.UpdateHealth(currentHealth, maxHealth);
        }

        if (currentHealth <= 0)
        {
            if (gameUI != null)
            {
                gameUI.ShowGameOver();
            }
            gameObject.SetActive(false);
        }
    }
}
