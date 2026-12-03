using System.Collections;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider2D))]
public class SawHazard : MonoBehaviour
{
    [Header("Damage Settings")]
    public int damageAmount = 1;

    [Header("Pushback & Stun")]
    public bool applyKnockback = true;
    public float knockbackForceX = 8f;
    public float knockbackForceY = 6f;
    [Tooltip("Briefly pauses player movement input during knockback so your movement script doesn't cancel the pushback")]
    public float knockbackStunDuration = 0.2f;

    [Header("Hit Visual Feedback")]
    public Color hitFlashColor = new Color(1f, 0.3f, 0.3f, 1f);
    public float hitFlashDuration = 0.15f;

    [Header("Audio & Events (Optional)")]
    public AudioSource audioSource;
    public AudioClip hitClip;
    public UnityEvent onPlayerHit;

    private float nextKnockbackTime = 0f;

    private void Reset()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other) => TryDamagePlayer(other.gameObject);
    private void OnTriggerStay2D(Collider2D other) => TryDamagePlayer(other.gameObject);
    private void OnCollisionEnter2D(Collision2D collision) => TryDamagePlayer(collision.gameObject);

    private void TryDamagePlayer(GameObject target)
    {
        if (!target.CompareTag("Player")) return;

        PlayerHealth playerHealth = target.GetComponent<PlayerHealth>();
        if (playerHealth == null || playerHealth.isDead) return;

        int healthBefore = playerHealth.currentHealth;
        playerHealth.TakeDamage(damageAmount);

        if (playerHealth.currentHealth < healthBefore && Time.time >= nextKnockbackTime)
        {
            nextKnockbackTime = Time.time + playerHealth.invincibilityDuration;

            if (applyKnockback)
            {
                StartCoroutine(KnockbackAndFlashRoutine(target));
            }

            if (audioSource != null && hitClip != null)
            {
                audioSource.PlayOneShot(hitClip);
            }

            onPlayerHit?.Invoke();
        }
    }

    private IEnumerator KnockbackAndFlashRoutine(GameObject player)
    {
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        SpriteRenderer sr = player.GetComponent<SpriteRenderer>();

        // Push opposite to where the player is facing/moving (or away from saw center if standing still)
        float pushDir = -Mathf.Sign(player.transform.localScale.x);
        if (rb != null && Mathf.Abs(rb.linearVelocity.x) > 0.1f)
        {
            pushDir = -Mathf.Sign(rb.linearVelocity.x);
        }

        // Briefly disable movement scripts so they don't overwrite the knockback velocity on frame 1
        MonoBehaviour[] scripts = player.GetComponents<MonoBehaviour>();
        foreach (var s in scripts)
        {
            if (s != null && !(s is PlayerHealth))
            {
                s.enabled = false;
            }
        }

        if (rb != null)
        {
            rb.linearVelocity = new Vector2(pushDir * knockbackForceX, knockbackForceY);
        }

        if (sr != null) sr.color = hitFlashColor;

        yield return new WaitForSeconds(hitFlashDuration);
        if (sr != null) sr.color = Color.white;

        float remainingStun = Mathf.Max(0f, knockbackStunDuration - hitFlashDuration);
        if (remainingStun > 0f)
        {
            yield return new WaitForSeconds(remainingStun);
        }

        foreach (var s in scripts)
        {
            if (s != null && !(s is PlayerHealth))
            {
                s.enabled = true;
            }
        }
    }
}