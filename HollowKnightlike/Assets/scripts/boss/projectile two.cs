
using UnityEngine;

public class SplitProjectile : MonoBehaviour
{
    public float speed = 6f;
    public float timeBeforeSplit = 0.8f;
    public float spreadAngle = 25f; // Angle between the 3 projectiles
    public GameObject subProjectilePrefab;

    void Start()
    {
        // Trigger the split after a set time
        Invoke(nameof(Split), timeBeforeSplit);
    }

    void Update()
    {
        // Move forward along its local right axis
        transform.Translate(Vector2.right * speed * Time.deltaTime);
    }

    void Split()
    {
        // Angles for the 3-way spread: Center (0), Left (+spread), Right (-spread)
        float[] angleOffsets = { 0f, spreadAngle, -spreadAngle };

        foreach (float offset in angleOffsets)
        {
            Quaternion newRotation = transform.rotation * Quaternion.Euler(0, 0, offset);
            Instantiate(subProjectilePrefab, transform.position, newRotation);
        }

        Destroy(gameObject);
    }
}