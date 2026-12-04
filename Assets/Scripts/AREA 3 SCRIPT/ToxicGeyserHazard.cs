using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class ToxicGeyserHazard : MonoBehaviour
{
    [Header("Damage Settings")]
    public int damageAmount = 1;
    
    [Tooltip("Prevents draining all health in a single second while standing in the hazard")]
    public float damageCooldown = 1.0f;

    [Header("Optional Knockback")]
    public float knockbackForce = 6f;

    private float nextDamageTime = 0f;

    private void Awake()
    {
        // Make sure the collider is set as a Trigger so the player doesn't get stuck on top of it
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (Time.time < nextDamageTime) return;

        // Replace 'PlayerHealth' and 'TakeDamage' if your health script uses different names
        PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(damageAmount);
            nextDamageTime = Time.time + damageCooldown;

            // Optional: push the player slightly away/upward so they don't stay stuck inside
            Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
            if (rb != null && knockbackForce > 0f)
            {
                Vector2 pushDir = (other.transform.position - transform.position).normalized;
                pushDir.y = 0.6f; // Slight upward pop
                rb.linearVelocity = pushDir.normalized * knockbackForce;
            }
        }
    }
}