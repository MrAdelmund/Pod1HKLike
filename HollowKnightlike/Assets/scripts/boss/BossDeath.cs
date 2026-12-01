using UnityEngine;

public class BossDeath : MonoBehaviour
{
    [Header("Scripts to Stop on Death")]
    [Tooltip("Drag your boss AI/attack script(s) here so they stop running when the boss dies")]
    public MonoBehaviour[] bossScriptsToDisable;

    [Header("Fall Off Stage Settings")]
    public float upwardPopForce = 6f;
    public float fallGravityScale = 3f;
    public float spinSpeed = 180f;
    public float destroyAfterSeconds = 4f;

    private bool isDead = false;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void TriggerDeath()
    {
        if (isDead) return;
        isDead = true;

        // 1. Stop all boss AI, movement, and attack scripts
        foreach (MonoBehaviour script in bossScriptsToDisable)
        {
            if (script != null)
            {
                script.enabled = false;
            }
        }

        // Stop animator if attached so it doesn't override the fall
        Animator anim = GetComponent<Animator>();
        if (anim != null)
        {
            anim.enabled = false;
        }

        // 2. Turn off all colliders so the boss falls through the floor and stops hurting the player
        foreach (Collider2D col in GetComponentsInChildren<Collider2D>())
        {
            col.enabled = false;
        }

        // 3. Pop upward and fall off the stage
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody2D>();
        }

        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = fallGravityScale;
        rb.constraints = RigidbodyConstraints2D.None;
        rb.linearVelocity = new Vector2(0f, upwardPopForce); // Change to rb.velocity if using Unity 2022 or older
        rb.angularVelocity = spinSpeed;

        // 4. Flip upside down
        Vector3 scale = transform.localScale;
        transform.localScale = new Vector3(scale.x, -Mathf.Abs(scale.y), scale.z);

        // 5. Destroy after falling off-screen
        Destroy(gameObject, destroyAfterSeconds);
    }
}