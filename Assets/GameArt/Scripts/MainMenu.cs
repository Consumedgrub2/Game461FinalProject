
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject instructionsPanel;

    // Loads the gameplay scene.
    public void PlayGame()
    {
        SceneManager.LoadScene("ArtTest");
    }

    // Displays the instructions panel.
    public void HowToPlay()
    {
        instructionsPanel.SetActive(true);
    }

    // Closes the instructions panel.
    public void CloseInstructions()
    {
        instructionsPanel.SetActive(false);
    }

    // Exits the game.
    public void QuitGame()
    {
        Debug.Log("Quitting Gold Rush");
        Application.Quit();
    }
}
