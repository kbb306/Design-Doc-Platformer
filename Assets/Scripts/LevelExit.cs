using UnityEngine;

public class LevelExit : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private bool activated = false;
    private Animator renderman;


    void Start()
    {
        renderman = GetComponent<Animator>();
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (activated) return;

        if (other.GetComponent<PlatformerPlayer>() != null &&
            GameManager.Instance != null)
        {
            activated = true;
            renderman.SetTrigger("touch");
        }
    }

    public void finishExit()
    {
        GameManager.Instance.lComplete();
    }
}
