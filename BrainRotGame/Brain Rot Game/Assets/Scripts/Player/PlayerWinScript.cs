using UnityEngine;
using UnityEngine.SceneManagement;
public class PlayerWinScript : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("WinObject"))
        {
            SceneManager.LoadScene("WinScene");
        }
    }
    
}
