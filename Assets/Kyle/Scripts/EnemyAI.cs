using UnityEngine;
using static Enemy;

public class EnemyAI : MonoBehaviour
{
    public EnemyState currentState;

    [Header("Player Detection")]
    public Transform player;
    public float detectionRange = 5f;
    public float attackRange = 1.2f;

    [Header("Movement")]
    public float wanderSpeed = 2f;
    public float chaseSpeed = 3f;
    public float wanderRadius = 3f;

    [Header("Attack")]
    public int attackDamage = 1;
    public float attackCooldown = 1f;

    private Rigidbody2D rb;
    private Vector2 startingPosition;
    private Vector2 wanderTarget;

    private float nextAttackTime;
    private float wanderWaitTimer;
    private bool waitingAtWanderPoint;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        startingPosition = transform.position;

        if (player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
                player = playerObject.transform;
        }

        PickWanderTarget();
        ChangeState(EnemyState.Wander);
    }

    // Update is called once per frame
    void Update()
    {
        if (player == null)
        {
            ChangeState(EnemyState.Wander);
            Wander();
            return;
        }

        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        if (distance <= attackRange)
        {
            ChangeState(EnemyState.Attack);
        }
        else if (distance <= detectionRange)
        {
            ChangeState(EnemyState.Chase);
        }
        else
        {
            ChangeState(EnemyState.Wander);
        }

        switch (currentState)
        {
            case EnemyState.Wander:
                Wander();
                break;

            case EnemyState.Chase:
                Chase();
                break;

            case EnemyState.Attack:
                Attack();
                break;
        }
    }
    void Wander()
    {
        if (waitingAtWanderPoint)
        {
            rb.linearVelocity = Vector2.zero;

            wanderWaitTimer -= Time.deltaTime;

            if (wanderWaitTimer <= 0f)
            {
                waitingAtWanderPoint = false;
                PickWanderTarget();
            }
            return;
        }

        MoveTowards(wanderTarget, wanderSpeed);

        if (Vector2.Distance(transform.position, wanderTarget) < 0.15f)
        {
            waitingAtWanderPoint = true;
            wanderWaitTimer = Random.Range(1f, 3f);
        }
    }

    void Chase()
    {
        MoveTowards(player.position, chaseSpeed);
    }

    void Attack()
    {
        rb.linearVelocity = Vector2.zero;

        if (Time.time >= nextAttackTime)
        {
            Player playerHealth = player.GetComponent<Player>();

            if (playerHealth != null)
            {
                playerHealth.TakeDamage(attackDamage);
            }

            Debug.Log("Enemy attacked the player!");

            nextAttackTime = Time.time + attackCooldown;
        }
    }

    void MoveTowards(Vector2 target, float speed)
    {
        Vector2 direction = (target - (Vector2)transform.position).normalized;

        rb.linearVelocity = direction * speed;
    }

    void PickWanderTarget()
    {
        Vector2 randomPosition = Random.insideUnitCircle * wanderRadius;

        wanderTarget = startingPosition + randomPosition;
    }

    void ChangeState(EnemyState newState)
    {
        if (currentState == newState)
            return;
        currentState = newState;
        Debug.Log("Enemy State: " + currentState);
    }
}
