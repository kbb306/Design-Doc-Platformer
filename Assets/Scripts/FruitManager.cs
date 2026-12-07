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
        // Get the terrain belonging to the new level.
        terrainTilemap = FindObjectsByType<Tilemap>(
        FindObjectsSortMode.None
        ).FirstOrDefault(tilemap =>
            tilemap.gameObject.scene == scene &&
            tilemap.gameObject.layer == LayerMask.NameToLayer("Ground") &&
            tilemap.GetComponent<TilemapCollider2D>() != null
        );

        if (terrainTilemap == null)
        {
            Debug.LogWarning(
                "No Tilemap found in scene: " + scene.name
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
        // You will call UIManager.Instance here later to update the screen
    }

    public void Spawner()
    {
        //Call this when a new scene is loaded.

        HashSet<Vector3> candidates = new HashSet<Vector3>();
        GameObject[] Fruits = Resources.LoadAll<GameObject>("Items/Fruits");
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
            
        }

         HashSet<GameObject> allowed = new HashSet<GameObject>();
            int currentSceneNumber = SceneManager.GetActiveScene().buildIndex;
            bool firstTry = populatedLevels.Add(currentSceneNumber);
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
           
            for (int i = 0;
                i < 10 && candidates.Count > 0 && allowed.Count > 0;
                i++) {
                
                    Vector3 randSpot = candidates.ElementAt(Random.Range(0,candidates.Count));
                    GameObject randFruit = allowed.ElementAt(Random.Range(0,allowed.Count));
                    candidates.Remove(randSpot);
                    GameObject spawnedFruit = Instantiate(
                    randFruit,
                    randSpot,
                    Quaternion.identity
                    );
                    spawnedFruit.GetComponent<Fruit>().Spawn(randSpot);
                    if (firstTry) {
                    availableFruit += spawnedFruit.GetComponent<Fruit>().Points;
                    }
                }
            }
    }

