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
    private HashSet<int> populatedLevels = new HashSet<int>();
    public int availableFruit = 0;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }


    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (terrainTilemap != null && terrainTilemap.gameObject.scene != scene)
        {
            terrainTilemap = null;
        }

        if (terrainTilemap == null)
        {
            int groundLayer = LayerMask.NameToLayer("Ground");
            foreach (Tilemap tilemap in FindObjectsByType<Tilemap>(FindObjectsSortMode.None))
            {
                if (tilemap.gameObject.scene != scene ||
                    tilemap.gameObject.layer != groundLayer ||
                    tilemap.GetComponent<TilemapCollider2D>() == null)
                {
                    continue;
                }

                if (terrainTilemap != null)
                {
                    Debug.LogWarning("Multiple Ground tilemaps found in " + scene.name +
                        ". Assign Terrain Tilemap on FruitManager explicitly.", this);
                    terrainTilemap = null;
                    return;
                }

                terrainTilemap = tilemap;
            }
        }

        if (terrainTilemap == null)
        {
            Debug.LogWarning(
                "No Ground tilemap with a TilemapCollider2D found in scene: " + scene.name +
                ". Assign Terrain Tilemap on FruitManager explicitly.", this
            );
            return;
        }

        Spawner();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            Instance = null;
        }
    }


    public void AddFruit(int amount)
    {
        totalFruit += amount;
        if (UIManager.Instance == null)
        {
            Debug.LogWarning("Score updated, but no UIManager is available to display it.", this);
            return;
        }

        UIManager.Instance.UpdateScore(totalFruit);
    }

    public void Spawner()
    {
        int currentSceneNumber = SceneManager.GetActiveScene().buildIndex;
        if (populatedLevels.Contains(currentSceneNumber))
        {
            return;
        }

        if (terrainTilemap == null)
        {
            Debug.LogWarning("Cannot spawn fruit without a Terrain Tilemap.", this);
            return;
        }

        HashSet<Vector3> candidates = new HashSet<Vector3>();
        GameObject[] Fruits = Resources.LoadAll<GameObject>("Items/Fruits");
        if (Fruits.Length == 0)
        {
            Debug.LogWarning("No fruit prefabs found in Resources/Items/Fruits.", this);
            return;
        }

        BoundsInt spawnBounds = terrainTilemap.cellBounds;
        // The empty cells above the highest tiles are outside cellBounds.
        spawnBounds.size += Vector3Int.up;
        foreach (Vector3Int cell in spawnBounds.allPositionsWithin)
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
            
        }

        if (candidates.Count == 0)
        {
            Debug.LogWarning("No unblocked fruit spawn positions found above tiles in " +
                terrainTilemap.name + ". Check Terrain Tilemap and Spawn Obstacles.", this);
            return;
        }

        HashSet<GameObject> allowed = new HashSet<GameObject>();
        if (currentSceneNumber % 2 == 0)
        {
            allowed.UnionWith(Fruits.Where(fruit =>
                fruit.name == "Apple" ||
                fruit.name == "Bananas" ||
                fruit.name == "Cherries" ||
                fruit.name == "Kiwi"));
        }
        else
        {
            allowed.UnionWith(Fruits.Where(fruit =>
                fruit.name == "Strawberry" ||
                fruit.name == "Orange" ||
                fruit.name == "Pineapple" ||
                fruit.name == "Melon"));
        }

        if (currentSceneNumber < 3)
        {
            allowed.RemoveWhere(fruit => fruit.GetComponent<Fruit>().Points >= 5);
        }
        if (allowed.Count == 0)
        {
            Debug.LogWarning("No fruit prefabs qualify for this level's fruit and points rules.", this);
            return;
        }

        for (int i = 0; i < 10 && candidates.Count > 0 && allowed.Count > 0; i++)
        {
            Vector3 randSpot = candidates.ElementAt(Random.Range(0, candidates.Count));
            GameObject randFruit = allowed.ElementAt(Random.Range(0, allowed.Count));
            candidates.Remove(randSpot);
            GameObject spawnedFruit = Instantiate(
                randFruit,
                randSpot,
                Quaternion.identity
            );
            spawnedFruit.GetComponent<Fruit>().Spawn(randSpot);
            availableFruit += spawnedFruit.GetComponent<Fruit>().Points;
        }
        populatedLevels.Add(currentSceneNumber);
    }
}
