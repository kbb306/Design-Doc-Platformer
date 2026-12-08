using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(100)]
[RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D))]
public class SawControler : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private ActiveDirection activeDirection;
    [SerializeField] private BoxCollider2D leftAgroTrigger;
    [SerializeField] private BoxCollider2D rightAgroTrigger;
    [SerializeField] private LayerMask wallLayers;

    private enum ActiveDirection
    {
        Left,
        Right
    }

    private Rigidbody2D body;
    private CircleCollider2D sawCollider;
    private SpriteRenderer spriteRenderer;
    private Camera mainCamera;
    private ContactFilter2D wallFilter;
    private readonly List<RaycastHit2D> wallHits = new List<RaycastHit2D>();
    private readonly List<Collider2D> startingOverlaps = new List<Collider2D>();
    private readonly Plane[] cameraPlanes = new Plane[6];
    private bool hasTriggered;
    private bool isMoving;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        sawCollider = GetComponent<CircleCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        mainCamera = Camera.main;

        if (leftAgroTrigger == null || rightAgroTrigger == null ||
            leftAgroTrigger == rightAgroTrigger || spriteRenderer == null ||
            mainCamera == null || wallLayers.value == 0 || speed <= 0f)
        {
            Debug.LogError("SawControler requires distinct left/right aggro triggers, a SpriteRenderer, a MainCamera, wall layers, and positive speed.", this);
            enabled = false;
            return;
        }

        body.bodyType = RigidbodyType2D.Kinematic;
        sawCollider.isTrigger = true;
        wallFilter.SetLayerMask(wallLayers);
        wallFilter.useTriggers = false;
        ConfigureTriggers();
    }

    private void OnValidate()
    {
        ConfigureTriggers();
    }

    private void ConfigureTriggers()
    {
        if (leftAgroTrigger != null)
        {
            leftAgroTrigger.isTrigger = true;
            leftAgroTrigger.enabled = activeDirection == ActiveDirection.Left;
        }
        if (rightAgroTrigger != null)
        {
            rightAgroTrigger.isTrigger = true;
            rightAgroTrigger.enabled = activeDirection == ActiveDirection.Right;
        }
    }

    public void TriggerSaw()
    {
        if (!isActiveAndEnabled || hasTriggered) return;

        sawCollider.Overlap(wallFilter, startingOverlaps);
        hasTriggered = true;
        isMoving = true;
    }

    private void FixedUpdate()
    {
        if (!isMoving)
        {
            body.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 direction = activeDirection == ActiveDirection.Left ? Vector2.left : Vector2.right;
        float distance = speed * Time.fixedDeltaTime;
        for (int i = startingOverlaps.Count - 1; i >= 0; i--)
        {
            Collider2D terrain = startingOverlaps[i];
            if (terrain == null || !terrain.enabled || !terrain.gameObject.activeInHierarchy)
            {
                startingOverlaps.RemoveAt(i);
                continue;
            }

            ColliderDistance2D separation = sawCollider.Distance(terrain);
            if (!separation.isValid)
            {
                Debug.LogError("Cannot calculate the saw's separation from " + terrain.name, this);
                isMoving = false;
                body.linearVelocity = Vector2.zero;
                return;
            }
            if (separation.distance > 0f) startingOverlaps.RemoveAt(i);
        }

        sawCollider.Cast(direction, wallFilter, wallHits, distance);
        foreach (RaycastHit2D hit in wallHits)
        {
            // Only initial overlaps can be escaped; later hits on the same terrain still block.
            if (hit.distance == 0f && startingOverlaps.Contains(hit.collider))
            {
                continue;
            }

            if (Vector2.Dot(hit.normal, direction) < -0.5f)
            {
                distance = Mathf.Min(distance, hit.distance);
                isMoving = false;
            }
        }

        body.MovePosition(body.position + direction * distance);
    }

    private void LateUpdate()
    {
        if (!isMoving) return;

        GeometryUtility.CalculateFrustumPlanes(mainCamera, cameraPlanes);
        if (!GeometryUtility.TestPlanesAABB(cameraPlanes, spriteRenderer.bounds))
        {
            isMoving = false;
        }
    }
}
