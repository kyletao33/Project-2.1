using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    public int healAmount = 1;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Player playerHealth = collision.GetComponent<Player>();

            if (playerHealth != null)
            {
                bool healed = playerHealth.Heal(healAmount);

                if (healed)
                {
                    Debug.Log("Health Pickup Collected!");
                    Destroy(gameObject);
                }
            }
        }
    }
}
