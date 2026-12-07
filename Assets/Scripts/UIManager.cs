using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }
    [SerializeField] private GameObject gameOver;
    [SerializeField] private GameObject levelClear;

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
