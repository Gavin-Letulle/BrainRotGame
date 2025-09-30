using UnityEngine;
using UnityEngine.SceneManagement;

public class WinScreenController : MonoBehaviour
{
    public void Home()
    {
        SceneManager.LoadScene("Start Menu");
    }

    public void PlayAgain()
    {
        SceneManager.LoadScene("GameScene");
    }
    
   
}
