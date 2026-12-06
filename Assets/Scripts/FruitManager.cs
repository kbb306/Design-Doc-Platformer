using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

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
            int currentSceneNumber = SceneManager.GetActiveScene().buildIndex;
            // Get prefabs from "fruit" folder and use algorithm to determine which fruits to spawn based on level number.

        }
    }
}
