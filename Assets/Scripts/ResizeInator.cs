using UnityEngine;
using System.Collections;


public class ResizeInator : MonoBehaviour
{
    // Created by Google Gemini

    public void AnimateScale(Vector3 targetScale, float duration)
    {
        StopAllCoroutines();
        StartCoroutine(ScaleRoutine(targetScale, duration));
    }

    private IEnumerator ScaleRoutine(Vector3 targetScale, float duration)
    {
        Vector3 startScale = transform.localScale;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float percent = Mathf.Clamp01(elapsed / duration);
            
            // SmoothStep adds a natural ease-in and ease-out feel
            float smoothPercent = Mathf.SmoothStep(0f, 1f, percent);
            transform.localScale = Vector3.Lerp(startScale, targetScale, smoothPercent);
            
            yield return null;
        }

        transform.localScale = targetScale;
    }
}
