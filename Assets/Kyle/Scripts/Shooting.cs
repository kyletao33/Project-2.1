using UnityEngine;
using UnityEngine.InputSystem;

public class Shooting : MonoBehaviour
{
    [Header("Bullet Settings")]
    public GameObject bulletPrefab;
    public GameObject powerBulletPrefab;
    public Transform firePoint;

    [Header("Power Shot Settings")]
    public float powerDuration = 5f;
    public float powerCooldown = 10f;

    public float bulletSpeed = 10f;
    public float shootingCooldown = 0.5f;

    private float nextShootTime;
    private float powerTimer;
    private float nextPowerTime;
    private bool powerShotActive;

    public Player stateController;
    void Update()
    {
        AimAtMouse();

        ActivatePowerShot();

        if (Keyboard.current.spaceKey.isPressed && Time.time >= nextShootTime)
        {
            Shoot();
            nextShootTime = Time.time + shootingCooldown;
        }
    }
    void Shoot()
    {
        GameObject selectedBullet = powerShotActive ? powerBulletPrefab : bulletPrefab;

        GameObject bullet = Instantiate(selectedBullet, firePoint.position, firePoint.rotation);

        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();

        Vector2 direction = firePoint.right;

        rb.linearVelocity = direction * bulletSpeed;
    }

    void AimAtMouse()
    {
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

        Vector2 direction = mousePosition - firePoint.position;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        firePoint.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    void ActivatePowerShot()
    {
        if (Keyboard.current.qKey.isPressed && Time.time >= nextPowerTime && !powerShotActive)
        {
            powerShotActive = true;
            powerTimer = powerDuration;

            nextPowerTime = Time.time + powerCooldown;

            stateController.SetPowerShotActive(true);

            Debug.Log("Power Shot Activated!");
        }

        if (powerShotActive)
        {
            powerTimer -= Time.deltaTime;

            if (powerTimer <= 0f)
            {
                powerShotActive = false;

                stateController.SetPowerShotActive(false);

                Debug.Log("Power Shot Ended!");
            }
        }
    }
}
