using UnityEngine;

public class Fruit : Spawnable
{
    [SerializeField] private int points;
    public int Points => points;
    [SerializeField] private Vector3 normalScale = Vector3.one;
    [SerializeField] private float spawnDuration = 2.5833333f;
    [SerializeField] private float despawnDuration = 0.4166667f;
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
    if (C.gameObject.tag == "Player" &&
        GetComponent<Collider2D>().enabled) {

        GetComponent<Collider2D>().enabled = false;

        FruitManager.Instance.AddFruit(points);
        AudioManager.Instance?.PlayPickup();

        GetComponent<Animator>().SetTrigger("despawn");

        GetComponent<ResizeInator>().AnimateScale(
            Vector3.zero, despawnDuration
        );
    }
}
    private void OnTriggerExit2D(Collider2D C) {
        if (C.gameObject.tag == "Player") {
        }
    } 

    public override void Spawn(Vector3 point) {
    GetComponent<Collider2D>().enabled = false;

    transform.localScale = Vector3.zero;

    base.Spawn(point);

    GetComponent<Animator>().SetTrigger("spawn");

    GetComponent<ResizeInator>().AnimateScale(
        normalScale, spawnDuration
    );
}

public void FinishSpawn() {
    GetComponent<Collider2D>().enabled = true;
}

public void FinishDespawn() {
    Destroy(gameObject);
}
}
