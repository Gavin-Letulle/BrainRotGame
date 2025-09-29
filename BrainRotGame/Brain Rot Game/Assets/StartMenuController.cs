using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenuController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void OnStartClick()
    {
        SceneManager.LoadScene("GameScene");
    }

    public void OnInstructionsClick()
    {
        SceneManager.LoadScene("InstructionsScene");
    }

    public void OnExitClick()
    {
        Debug.Log("Exiting Game");
        Application.Quit();
    }
}
