using UnityEngine;

public class Bosstwo : MonoBehaviour
{
    [Header("Scouting (Patrol)")]
    public Transform[] patrolPoints;
    public float moveSpeed = 3f;
    private int currentPointIndex = 0;

    [Header("Combat & Detection")]
    public Transform player;
    public float detectionRange = 8f;
    public float attackCooldown = 2.5f;
    private float cooldownTimer = 0f;

    [Header("Projectile Settings")]
    public GameObject mainProjectilePrefab;
    public Transform firePoint;

    private Vector3 initialScale; // Stores your enlarged scale

    void Start()
    {
        // Save the scale you set in the Inspector before the game starts moving the boss
        initialScale = transform.localScale;
    }

    void Update()
    {
        cooldownTimer -= Time.deltaTime;
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (distanceToPlayer <= detectionRange)
        {
            FaceTarget(player.position);

            if (cooldownTimer <= 0f)
            {
                Attack();
                cooldownTimer = attackCooldown;
            }
        }
        else
        {
            Scout();
        }
    }

    void Scout()
    {
        if (patrolPoints.Length == 0) return;

        Transform targetPoint = patrolPoints[currentPointIndex];
        transform.position = Vector2.MoveTowards(transform.position, targetPoint.position, moveSpeed * Time.deltaTime);
        FaceTarget(targetPoint.position);

        // Switch to the next patrol point when reached
        if (Vector2.Distance(transform.position, targetPoint.position) < 0.2f)
        {
            currentPointIndex = (currentPointIndex + 1) % patrolPoints.Length;
        }
    }

    void Attack()
    {
        // Calculate direction toward the player
        Vector2 direction = (player.position - firePoint.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // Spawn the main projectile rotated toward the player
        Instantiate(mainProjectilePrefab, firePoint.position, Quaternion.Euler(0, 0, angle));
    }

    void FaceTarget(Vector3 target)
    {
        if (target.x > transform.position.x)
            transform.localScale = new Vector3(Mathf.Abs(initialScale.x), initialScale.y, initialScale.z);
        else
            transform.localScale = new Vector3(-Mathf.Abs(initialScale.x), initialScale.y, initialScale.z);
    }
}