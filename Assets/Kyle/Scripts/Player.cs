using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class Player : MonoBehaviour
{
    public enum PlayerState
    {
        Idle,
        Moving,
        Shooting,
        PowerShot,
    }
    public PlayerState currentState;

    public SpriteRenderer playerSprite;

    public Color idleColor = Color.white;
    public Color movingColor = Color.green;
    public Color shootingColor = Color.red;
    public Color powerShotColor = Color.magenta;

    public float moveSpeed = 5f;
    public Vector2 lastMoveDirection = Vector2.up;
    public int maxHealth = 5;
    public TMP_Text healthText;
    public float shootingStateDuration = 0.2f;
    public GameObject DeathUi;

    private int currentHealth;
    private bool powerShotActive;
    private float shootingTimer = 0f;

    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (powerShotActive)
        {
            ChangeState(PlayerState.PowerShot);
        }

        currentHealth = maxHealth;
        UpdateHealthUI();
    }

    // Update is called once per frame
    void Update()
    {
        float moveX = 0f;
        float moveY = 0f;

        if (Keyboard.current.wKey.isPressed)
        {
            moveY = 1f;
        }
        if (Keyboard.current.sKey.isPressed)
        {
            moveY = -1f;
        }
        if (Keyboard.current.aKey.isPressed)
        {
            moveX = -1f;
        }
        if (Keyboard.current.dKey.isPressed)
        {
            moveX = 1f;
        }

        Vector2 movement = new Vector2(moveX, moveY);

        if (movement != Vector2.zero)
        {
            lastMoveDirection = movement.normalized;
        }

        transform.position += (Vector3)(movement.normalized * moveSpeed * Time.deltaTime);
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Max(0, currentHealth);
        UpdateHealthUI();

        Debug.Log("Player Health: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
     
    void Die()
        {
            Debug.Log("Player defeated!");
            Destroy(gameObject);
            DeathUi.SetActive(true);
        }
    }
    public bool Heal(int amount)
    {
        if (currentHealth >= maxHealth)
        {
            Debug.Log("Player health is already full!");
            return false;
        }

        currentHealth = Mathf.Min(currentHealth + amount,maxHealth);
        UpdateHealthUI();
        Debug.Log("Player healed! Health: " + currentHealth);
        return true;
    }

    void UpdateHealthUI()
    {
        if (healthText != null)
        {
            healthText.text = "Health: " + currentHealth + "/" + maxHealth;
        }
    }

    void ChangeState(PlayerState newState)
    {
        if (currentState == newState)
            return;

        currentState = newState;

        switch (currentState)
        {
         case PlayerState.PowerShot: playerSprite.color = powerShotColor;
                break;
        }

        Debug.Log("Player State: " + currentState);
    }

    public void SetPowerShotActive(bool active)
    {
        powerShotActive = active;
    }

    public void StartShooting()
    {
        shootingTimer = shootingStateDuration;
    }
}