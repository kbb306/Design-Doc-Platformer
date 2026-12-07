using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(100)]
[RequireComponent(typeof(SpriteRenderer))]
public class ParallaxLayer : MonoBehaviour
{
    [Tooltip("0 = moves with camera (very far away), 1 = stays fixed in world (foreground)")]
    [Range(0f, 1f)]
    [SerializeField] private float parallaxEffect = 0.5f;

    [Tooltip("Repeat sprite copies horizontally to cover the camera")]
    [SerializeField] private bool infiniteHorizontal = true;

    [Tooltip("Percentage of each sprite's width that overlaps its neighbor")]
    [Range(0f, 99f)]
    [SerializeField] private float overlapPercent = 5f;

    private Transform cameraTransform;
    private Camera parallaxCamera;
    private SpriteRenderer spriteRenderer;
    private Vector3 lastCameraPosition;
    private readonly List<SpriteRenderer> tileCopies = new List<SpriteRenderer>();

    private void Start()
    {
        parallaxCamera = Camera.main;
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (parallaxCamera == null || spriteRenderer.sprite == null)
        {
            Debug.LogError("ParallaxLayer requires a MainCamera and an assigned sprite.", this);
            enabled = false;
            return;
        }

        cameraTransform = parallaxCamera.transform;
        lastCameraPosition = cameraTransform.position;

        if (infiniteHorizontal)
        {
            if (!parallaxCamera.orthographic)
            {
                Debug.LogError("Infinite parallax requires an orthographic camera.", this);
                enabled = false;
                return;
            }

            UpdateHorizontalCopies();
        }
    }

    private void LateUpdate()
    {
        Vector3 deltaMovement = cameraTransform.position - lastCameraPosition;

        // Move the background by a fraction of the camera's movement
        transform.position += new Vector3(
            deltaMovement.x * (1f - parallaxEffect),
            deltaMovement.y * (1f - parallaxEffect),
            0f
        );

        lastCameraPosition = cameraTransform.position;

        if (infiniteHorizontal)
        {
            UpdateHorizontalCopies();
        }
    }

    private void UpdateHorizontalCopies()
    {
        float scaleX = Mathf.Abs(transform.lossyScale.x);
        float tileWidth = spriteRenderer.sprite.rect.width / spriteRenderer.sprite.pixelsPerUnit;
        if (Mathf.Approximately(scaleX, 0f) || overlapPercent < 0f || overlapPercent >= 100f)
        {
            Debug.LogError("ParallaxLayer requires a nonzero horizontal scale and overlap from 0 to less than 100 percent.", this);
            enabled = false;
            return;
        }

        spriteRenderer.drawMode = SpriteDrawMode.Simple;
        float localSpacing = tileWidth * (1f - overlapPercent / 100f);
        float worldSpacing = localSpacing * scaleX;
        float cameraWidth = parallaxCamera.orthographicSize * 2f * parallaxCamera.aspect;

        // Wrap by the repeat spacing, not the full width, to preserve the overlap.
        float tileOffset = Mathf.Round(
            (cameraTransform.position.x - spriteRenderer.bounds.center.x) / worldSpacing
        );
        transform.position += Vector3.right * (tileOffset * worldSpacing);

        int pairsNeeded = Mathf.CeilToInt(cameraWidth / (2f * worldSpacing)) + 1;
        while (tileCopies.Count < pairsNeeded * 2)
        {
            GameObject copy = new GameObject("Parallax Tile", typeof(SpriteRenderer));
            copy.layer = gameObject.layer;
            copy.transform.SetParent(transform, false);
            tileCopies.Add(copy.GetComponent<SpriteRenderer>());
        }

        for (int i = 0; i < tileCopies.Count; i++)
        {
            SpriteRenderer copy = tileCopies[i];
            bool needed = i < pairsNeeded * 2;
            copy.gameObject.SetActive(needed);
            if (!needed) continue;

            int tileIndex = (i / 2 + 1) * (i % 2 == 0 ? -1 : 1);
            copy.transform.localPosition = Vector3.right * (tileIndex * localSpacing);
            copy.sprite = spriteRenderer.sprite;
            copy.sharedMaterials = spriteRenderer.sharedMaterials;
            copy.color = spriteRenderer.color;
            copy.flipX = spriteRenderer.flipX;
            copy.flipY = spriteRenderer.flipY;
            copy.sortingLayerID = spriteRenderer.sortingLayerID;
            copy.sortingOrder = spriteRenderer.sortingOrder;
            copy.maskInteraction = spriteRenderer.maskInteraction;
            copy.spriteSortPoint = spriteRenderer.spriteSortPoint;
            copy.enabled = spriteRenderer.enabled;
        }
    }

    private void OnDestroy()
    {
        foreach (SpriteRenderer copy in tileCopies)
        {
            if (copy != null)
            {
                Destroy(copy.gameObject);
            }
        }
    }
}
