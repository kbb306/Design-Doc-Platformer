using System.Collections;
using UnityEngine;

public class FallingPlatform : MonoBehaviour
{
    [Header("Timing Settings")]
    [SerializeField] private float delayBeforeFall = 0.8f;
    [SerializeField] private float blinkInterval = 0.1f;
    [SerializeField] private float fallSpeed = 10f;
    [SerializeField] private float destroyDelay = 3f;

    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer spriteRenderer;
    private Collider2D col;
    private bool isTriggered = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isTriggered) return;

        // Trigger only if the Player lands on top of the platform (contact normal points down)
        if (collision.gameObject.CompareTag("Player") && collision.GetContact(0).normal.y < -0.5f)
        {
            isTriggered = true;
            StartCoroutine(FallRoutine());
        }
    }

    private IEnumerator FallRoutine()
    {
        // 1. Switch to the Off animation (propellers stop)
        if (anim != null)
        {
            anim.SetTrigger("Deactivate");
        }

        // 2. Blink visibility as a warning before dropping
        float elapsed = 0f;
        while (elapsed < delayBeforeFall)
        {
            spriteRenderer.enabled = !spriteRenderer.enabled;
            yield return new WaitForSeconds(blinkInterval);
            elapsed += blinkInterval;
        }

        // Ensure sprite is visible as it falls
        spriteRenderer.enabled = true;

        // 3. Disable solid collider so the player drops cleanly, then fall away
        if (col != null)
        {
            col.enabled = false;
        }

        float fallTimer = 0f;
        while (fallTimer < destroyDelay)
        {
            rb.MovePosition(rb.position + Vector2.down * fallSpeed * Time.fixedDeltaTime);
            fallTimer += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }

        Destroy(gameObject);
    }
}

