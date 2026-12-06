using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using System.Linq;

public class FruitManager : MonoBehaviour
{
    public static FruitManager Instance { get; private set; }
    public int totalFruit = 0;
    [SerializeField] private Tilemap terrainTilemap;
    [SerializeField] private LayerMask spawnObstacles;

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

    public void Spawner()
    {
        HashSet<Vector3> candidates = new HashSet<Vector3>();
        GameObject[] Fruits = Resources.LoadAll<GameObject>("Items/Fruit");
        foreach (Vector3Int cell in terrainTilemap.cellBounds.allPositionsWithin)
        {
            Vector3Int below = cell + Vector3Int.down;

            Vector3 center = terrainTilemap.GetCellCenterWorld(cell);

            bool occupied = Physics2D.OverlapBox(
                center,
                (Vector2)terrainTilemap.cellSize * 0.9f,
                0f,
                spawnObstacles
            ) != null;

            if (!terrainTilemap.HasTile(cell) &&
                terrainTilemap.HasTile(below) &&
                !occupied)
            {
                candidates.Add(center);
            }
            HashSet<GameObject> allowed = new HashSet<GameObject>();
            int currentSceneNumber = SceneManager.GetActiveScene().buildIndex;
            if (currentSceneNumber % 2 == 0)
            {
                //Apple, Bannanas, Cherry, Kiwi
            }

            else
            {
                //Strawberry, Orange, Pineapple, Melon 
            }

            if (currentSceneNumber < 3)
            {
                //allowed.RemoveWhere(gameObject.GetComponent<Fruit>.points >= 5); What?
            }
            
            for (int i = 0; i < 10; i++) {
            
            Vector3 randSpot = candidates.ElementAt(Random.Range(0,candidates.Count));
            GameObject randFruit = allowed.ElementAt(Random.Range(0,allowed.Count));
            candidates.Remove(randSpot);
            }
            
        }
    }
}
