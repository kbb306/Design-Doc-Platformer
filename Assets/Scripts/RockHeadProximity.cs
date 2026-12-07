using System.Collections;
using UnityEngine;

public class RockHeadProximity : MonoBehaviour
{
    [SerializeField] private float blinkInterval = 10f;

    private Animator anim;
    private Coroutine blinkRoutine;

    private void Awake()
    {
        anim = GetComponentInParent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && anim != null && blinkRoutine == null)
        {
            blinkRoutine = StartCoroutine(BlinkPeriodically());
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            StopBlinking();
        }
    }

    private void OnDisable()
    {
        StopBlinking();
    }

    private void StopBlinking()
    {
        if (blinkRoutine != null)
        {
            StopCoroutine(blinkRoutine);
            blinkRoutine = null;
        }
    }

    private IEnumerator BlinkPeriodically()
    {
        while (true)
        {
            anim.SetTrigger("Blink");
            yield return new WaitForSeconds(blinkInterval);
        }
    }
}
