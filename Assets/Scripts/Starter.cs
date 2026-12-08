
using UnityEngine;

public class Starter : MonoBehaviour
{
    private Animator anim;
    void Start()
    {
        anim = GetComponent<Animator>();
    }
    public void Spawn()
    {
        GameObject prefab = Resources.Load<GameObject>(
            "Main Characters/Ninja Frog/Player"
        );

        if (prefab == null)
        {
            Debug.LogError("Player prefab not found!");
            return;
        }

        GameObject player = Instantiate(
            prefab,
            transform.position,
            Quaternion.identity
        );

        anim.SetTrigger("gamestart");

        player.GetComponent<PlatformerPlayer>()
            .Spawn(transform.position);
    }
}
