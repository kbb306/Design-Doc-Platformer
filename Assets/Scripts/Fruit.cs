using UnityEngine;

public class Fruit : Spawnable
{
    [SerializeField] private int points;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D C) {
        if (C.gameObject.tag == "Player") {
            FruitManager.Instance.AddFruit(points);
            Destroy(gameObject);
        }
    }
    private void OnTriggerExit2D(Collider2D C) {
        if (C.gameObject.tag == "Player") {
        }
    } 
}
