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

    public void GameOver()
    {
        UIManager.Instance.gOUp();
        if (Keyboard.current.sKey.wasPressedThisFrame)
        {
            UIManager.Instance.goDown();
            RestartLevel();
        }
    }

    public void lComplete()
    {
        UIManager.Instance.lCUp();
        if (Keyboard.current.sKey.wasPressedThisFrame)
        {
            UIManager.Instance.lCDown();
            NextLevel();
        }
    }
}

