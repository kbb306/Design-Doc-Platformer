using UnityEngine;

public class Starter : MonoBehaviour
{
    private Vector3 location;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        location = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

   public void Spawn()
    {
        GameObject Player = Instantiate(Resources.Load<GameObject>("Items/Main Characters/Ninja Frog"));
        Player.GetComponent<PlatformerPlayer>().Spawn(location);
    }
}
