using UnityEngine;

public class Fruit : Spawnable
{
    [SerializeField] private int points;
    private Vector3 spawnPoint;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnPoint = transform.position; // Temporary?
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

    private override void Spawn(Vector3 point) {
        base.Spawn(point);
    }
}
