using UnityEngine;
using UnityEngine.SceneManagement;

public class JumpScareController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void OnPlayAgainClick()
    {
        SceneManager.LoadScene("GameScene");


    }
    
    public void OnExitClick()
    {
        Debug.Log("Exiting Game");
        Application.Quit();
    }
}
