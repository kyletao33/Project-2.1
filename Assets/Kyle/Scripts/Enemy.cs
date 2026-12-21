using UnityEngine;
using TMPro;

public class Enemy : MonoBehaviour
{
    public enum EnemyState
    {
        Wander,
        Chase,
        Attack
    }
    public int maxHealth = 5;
    private int currentHealth;
    public TMP_Text healthText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthUI();
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Max(0, currentHealth);
        UpdateHealthUI();

        Debug.Log("Enemy Health: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void UpdateHealthUI()
    {
        if (healthText != null)
        {
            healthText.text =
                "Health: " + currentHealth + "/" + maxHealth;
        }
    }
    void Die()
    {
        Debug.Log("Enemy defeated!");
        Destroy(gameObject);
    }
}
