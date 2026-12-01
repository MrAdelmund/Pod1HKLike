using UnityEngine;

public class SplittingProjectile : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 7f;

    [Header("Split Settings")]
    public GameObject smallProjectilePrefab;
    public float timeBeforeSplit = 0.8f;
    public float spreadAngle = 25f; // Angle difference for the top and bottom split shots

    private float timer;

    void Start()
    {
        timer = timeBeforeSplit;
    }

    void Update()
    {
        // Move forward along the projectile's local right (+X) axis
        transform.Translate(Vector2.right * speed * Time.deltaTime);

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            Split();
        }
    }

    void Split()
    {
        if (smallProjectilePrefab != null)
        {
            float baseAngle = transform.eulerAngles.z;

            // Spawn 3 projectiles: straight, angled up, and angled down
            Instantiate(smallProjectilePrefab, transform.position, Quaternion.Euler(0f, 0f, baseAngle));
            Instantiate(smallProjectilePrefab, transform.position, Quaternion.Euler(0f, 0f, baseAngle + spreadAngle));
            Instantiate(smallProjectilePrefab, transform.position, Quaternion.Euler(0f, 0f, baseAngle - spreadAngle));
        }

        Destroy(gameObject);
    }
} 