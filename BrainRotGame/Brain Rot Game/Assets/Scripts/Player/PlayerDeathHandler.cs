using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerDeathHandler : MonoBehaviour
{
    [SerializeField] private string[] jumpScareScenes;
    [SerializeField] private string enemyTag = "Enemy";
    private bool isDead = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead) return;

        if (collision.gameObject.CompareTag(enemyTag))
        {
            Die();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isDead) return;

        if (other.CompareTag(enemyTag))
        {
            Die();
        }
    }

    /**
    Collisions here are coded with the help of ChatGPT
    **/

    public void Die()
    {
        if (isDead) return;

        isDead = true;

        int randomIndex = Random.Range(0, jumpScareScenes.Length);
        string RandomJumpScare = jumpScareScenes[randomIndex];
        SceneManager.LoadScene(RandomJumpScare);
    }

}
