using UnityEngine;

public class SimpleBoss : MonoBehaviour
{
    [Header("Target & Radius")]
    public Transform player;
    public float detectionRadius = 8f;
    public float stoppingDistance = 3f;
    public float moveSpeed = 3f;

    [Header("Sprite Orientation")]
    [Tooltip("Check this if your raw sprite image faces Left instead of Right")]
    public bool spriteFacesLeft = false;

    [Header("Attack Settings")]
    public GameObject splittingProjectilePrefab;
    public Transform firePoint;
    public float fireRate = 2.5f;

    private float fireTimer;
    private Vector3 initialScale;

    void Start()
    {
        initialScale = transform.localScale;

        // Auto-find the player if you forgot to drag them into the Inspector
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector2.Distance(transform.position, player.position);

        // Only act when player is inside the detection radius
        if (distance <= detectionRadius)
        {
            FacePlayer();

            // Move horizontally toward player until within stopping distance
            if (distance > stoppingDistance)
            {
                Vector2 targetPos = new Vector2(player.position.x, transform.position.y);
                transform.position = Vector2.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);
            }

            // Handle shooting cooldown
            fireTimer -= Time.deltaTime;
            if (fireTimer <= 0f)
            {
                Shoot();
                fireTimer = fireRate;
            }
        }
    }

    void FacePlayer()
    {
        float direction = player.position.x - transform.position.x;
        if (Mathf.Approximately(direction, 0f)) return;

        float sign = direction > 0 ? 1f : -1f;
        if (spriteFacesLeft) sign *= -1f;

        transform.localScale = new Vector3(Mathf.Abs(initialScale.x) * sign, initialScale.y, initialScale.z);
    }

    void Shoot()
    {
        if (splittingProjectilePrefab == null || firePoint == null) return;

        Vector2 dir = (player.position - firePoint.position).normalized;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        Instantiate(splittingProjectilePrefab, firePoint.position, Quaternion.Euler(0f, 0f, angle));
    }

    // Draws the detection and stopping radii in the Unity Scene view
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, stoppingDistance);
    }
}