using System.Collections;
using UnityEngine;

public class RockHeadTrap : MonoBehaviour
{
    public enum SlamDirection { Down, Left, Right }

    [Header("Movement Settings")]
    [SerializeField] private float slamSpeed = 30f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Telegraph Settings")]
    [SerializeField] private float shakeDuration = 0.35f;
    [SerializeField] private float shakeMagnitude = 0.08f;

    [Header("Triggers")]
    [SerializeField] private GameObject[] aggroTriggers;
    [SerializeField] private GameObject proximityTrigger;

    private Rigidbody2D rb;
    private Animator anim;
    private bool hasTriggered = false;
    private bool isSlamming = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    public void TriggerSlam(SlamDirection direction)
    {
        // Ignore if already triggered or deactivated
        if (hasTriggered) return;

        hasTriggered = true;

        foreach (GameObject trigger in aggroTriggers)
        {
            if (trigger != null) trigger.SetActive(false);
        }

        if (proximityTrigger != null)
        {
            proximityTrigger.SetActive(false);
        }

        StartCoroutine(SlamAndDeactivate(direction));
    }

    private IEnumerator SlamAndDeactivate(SlamDirection direction)
    {
        Vector2 moveVector = direction switch
        {
            SlamDirection.Down => Vector2.down,
            SlamDirection.Left => Vector2.left,
            SlamDirection.Right => Vector2.right,
            _ => Vector2.zero
        };

        Vector2 startPos = rb.position;
        float elapsed = 0f;

        while (elapsed < shakeDuration)
        {
            Vector2 randomOffset = Random.insideUnitCircle * shakeMagnitude;
            rb.MovePosition(startPos + randomOffset);
            elapsed += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }

        rb.MovePosition(startPos);
        // Apply the reset before scheduling the first slam movement.
        yield return new WaitForFixedUpdate();

        isSlamming = true;
        BoxCollider2D col = GetComponent<BoxCollider2D>();

        while (true)
        {
            float stepDistance = slamSpeed * Time.fixedDeltaTime;
            RaycastHit2D hit = Physics2D.BoxCast(
                col.bounds.center,
                col.bounds.size,
                0f,
                moveVector,
                stepDistance,
                groundLayer
            );

            if (hit.collider != null)
            {
                rb.MovePosition(rb.position + moveVector * hit.distance);
                // MovePosition is applied during the next physics update.
                yield return new WaitForFixedUpdate();
                PlayHitAnimation(direction);
                break;
            }

            rb.MovePosition(rb.position + moveVector * stepDistance);
            yield return new WaitForFixedUpdate();
        }

        isSlamming = false;
        
        // Disable this script so the Rock Head stays permanently inactive as a solid block
        enabled = false;
    }

    private void PlayHitAnimation(SlamDirection direction)
    {
        if (anim == null)
        {
            Debug.LogError("Rock Head requires an Animator to play hit animations.", this);
            return;
        }

        string triggerName = direction switch
        {
            SlamDirection.Down => "BottomHit",
            SlamDirection.Left => "LeftHit",
            SlamDirection.Right => "RightHit",
            _ => "BottomHit"
        };

        anim.SetTrigger(triggerName);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Only damage the player while actively slamming, not after it becomes an inactive block
        if (isSlamming && collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Player hit by Rock Head!");
            collision.gameObject.GetComponent<PlatformerPlayer>().Die();
        }
    }
}
