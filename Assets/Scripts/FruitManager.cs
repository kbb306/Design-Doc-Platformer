using UnityEngine;

public class FruitManager : MonoBehaviour
{
    public static FruitManager Instance { get; private set; }
    public int totalFruit = 0;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void AddFruit(int amount)
    {
        totalFruit += amount;
        // You will call UIManager.Instance here later to update the screen
    }
}
