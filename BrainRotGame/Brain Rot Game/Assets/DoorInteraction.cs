using UnityEngine;
using TMPro; 

public class DoorInteraction : MonoBehaviour
{
    public GameObject interactUI; 
    private bool isPlayerNearby = false;
    public Animator doorAnimator;

    void Start()
    {
        if (interactUI != null)
            interactUI.SetActive(false);
    }

    void Update()
    {
        if (isPlayerNearby && Input.GetKeyDown(KeyCode.E))
        {
            doorAnimator.SetBool("IsOpen", true);
            Debug.Log("Door opened!");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("player entered!");
        if (other.CompareTag("Player"))
        {
            isPlayerNearby = true;
            interactUI.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerNearby = false;
            interactUI.SetActive(false);
        }
    }
}

