using UnityEngine;

public class Bullet : MonoBehaviour
{
    public int damage = 1;
    public float lifetime = 3f;
    private bool hasHit = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasHit)
            return;

        if (collision.CompareTag("Enemy"))
        {
            Enemy enemy = collision.GetComponent<Enemy>();

            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }
            DestroyBullet();
        }
        else if (collision.gameObject.layer == LayerMask.NameToLayer("Wall"))
        {
            DestroyBullet();
        }
    }
    void DestroyBullet()
    {
        hasHit = true;
        Destroy(gameObject);
    }
}
