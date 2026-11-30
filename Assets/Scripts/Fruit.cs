using UnityEngine;

public class Fruit : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider C) {
        if (C.gameObject.tag == "Player") {
            gameObject.SetActive(false);
            PlatformerPlayer.Inv.Add(this);
        }
    }
    private void OnTriggerExit(Collider C) {
        if (C.gameObject.tag == "Player") {
        }
    } 
}
