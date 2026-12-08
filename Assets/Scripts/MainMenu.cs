using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private string firstLevelSceneName = "Level1";
    [SerializeField] private string optionsSceneName = "Options";
    [SerializeField] private string uselessButtonSceneName = "UselessButton";

    public void PlayGame()
    {
        SceneManager.LoadScene(firstLevelSceneName);
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Quit Game triggered"); // Confirms it works inside the Unity Editor
    }

    public void Options()
    {
        // Implement options menu logic here
        Debug.Log("Options triggered");
        // Load the options scene
        //SceneManager.LoadScene(optionsSceneName);
    }

    public void activateUselessButton()
    {
        // Implement useless button logic here
        Debug.Log("Useless button activated");

        // Load the useless button scene
        //SceneManager.LoadScene(uselessButtonSceneName);
    }




}
