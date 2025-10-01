using UnityEngine;
using UnityEngine.SceneManagement;

public class InstructionsMenuController : MonoBehaviour
{
    public void OnPlayClick()
    {
        SceneManager.LoadScene("GameScene");


    }
    
    public void OnBackClick()
    {
        SceneManager.LoadScene("Start Menu");
    }
}
