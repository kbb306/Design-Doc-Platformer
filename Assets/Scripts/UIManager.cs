using UnityEngine;
using TMPro; // Required for TextMeshPro

public class UIManager : MonoBehaviour
{
    // Singleton instance so other managers can easily reach it
    public static UIManager Instance { get; private set; }
    [SerializeField] private GameObject gameOver;
    [SerializeField] private GameObject levelClear;

    [Header("UI Text References")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text livesText;

    private void Awake()
    {
        // Set up the Singleton
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        if (FruitManager.Instance == null)
        {
            Debug.LogWarning("Cannot initialize the score display without a FruitManager.", this);
            return;
        }

        UpdateScore(FruitManager.Instance.totalFruit);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void UpdateScore(int newScore)
    {
        if (scoreText == null)
        {
            Debug.LogError("Assign the Score Text reference on UIManager.", this);
            return;
        }

        scoreText.text = "Score: " + newScore;
    }

    public void UpdateLives(int currentLives)
    {
        if (livesText != null)
        {
            livesText.text = "Lives: " + currentLives;
        }
    }

    public void gOUp()
    {
        gameOver.SetActive(true);
    }

    public void goDown()
    {
        gameOver.SetActive(false);
    }

    public void lCUp()
    {
        levelClear.SetActive(true);
    }

    public void lCDown()
    {
        levelClear.SetActive(false);
    }
    
}
