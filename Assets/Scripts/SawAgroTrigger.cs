using UnityEngine;

public class SawAgroTrigger : MonoBehaviour
{
    private SawControler saw;

    private void Awake()
    {
        saw = GetComponentInParent<SawControler>();
        if (saw == null)
        {
            Debug.LogError("SawAgroTrigger requires a SawControler on its parent.", this);
            enabled = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isActiveAndEnabled && other.CompareTag("Player"))
        {
            saw.TriggerSaw();
        }
    }
}
