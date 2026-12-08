using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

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

        public void LoadLevel(int levelIndex)
    {
        if (levelIndex < 0 ||
            levelIndex >= SceneManager.sceneCountInBuildSettings)
        {
            Debug.LogError("Invalid level index: " + levelIndex);
            return;
        }
        AudioManager.Instance.ResumeMusic();
        SceneManager.LoadScene(levelIndex);
    }

    public void NextLevel()
    {
        int nextLevel = SceneManager.GetActiveScene().buildIndex + 1;

        if (nextLevel >= SceneManager.sceneCountInBuildSettings)
        {
            Debug.Log("All levels completed!");
            return;
        }

        LoadLevel(nextLevel);
    }

    public void RestartLevel()
    {
        LoadLevel(SceneManager.GetActiveScene().buildIndex);
    }

    public void FirstLevel()
    {
        LoadLevel(0);
    }

    private bool gameOver = false;
    public bool levelComplete = false;

    public void GameOver()
    {
        gameOver = true;
        AudioManager.Instance.PlayGameOver();
        UIManager.Instance.gOUp();
    }

    public void lComplete()
    {
        levelComplete = true;
        AudioManager.Instance.PlayLevelClear();
        UIManager.Instance.lCUp();
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.sKey.wasPressedThisFrame)
        {
            if (gameOver)
            {
                gameOver = false;
                UIManager.Instance.goDown();
                RestartLevel();
            }
            else if (levelComplete)
            {
                levelComplete = false;
                UIManager.Instance.lCDown();
                NextLevel();
            }
        }
    }


    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Starter start = FindFirstObjectByType<Starter>();

        if (start != null)
        {
            start.Spawn();
        }
        else
        {
            Debug.LogError(
                "No Start object found in scene: " + scene.name
            );
        }
    }

}


