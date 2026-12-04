using UnityEngine;

public class Spawnable : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public virtual void Spawn(Vector3 point) {
        //Animation here
        transform.position = point;
        gameObject.SetActive(true);
    }
}
