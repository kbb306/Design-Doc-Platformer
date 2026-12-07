using UnityEngine;

public class RockHeadTriggerZone : MonoBehaviour
{
    public RockHeadTrap.SlamDirection direction;
    private RockHeadTrap parentTrap;

    private void Awake()
    {
        parentTrap = GetComponentInParent<RockHeadTrap>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            parentTrap.TriggerSlam(direction);
        }
    }
}
