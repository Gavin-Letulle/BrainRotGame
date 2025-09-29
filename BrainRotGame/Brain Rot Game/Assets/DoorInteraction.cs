using UnityEngine;
using TMPro; 

public class DoorInteraction : MonoBehaviour
{
    public GameObject interactUI; 
    private bool isPlayerNearby = false;
    public Animator doorAnimator;
    [Header("Audio")]
    public AudioClip openSound;
    public AudioClip lockedSound;
    public string requiredKeyID = "door1";
    public string requiredKeyID2 = "door2";
    public string requiredKeyID3 = "door3";

    private bool isOpen = false;
    private SpriteRenderer spriteRenderer;
    private Collider2D doorCollider;
    private bool hasBeenOpened = false;

    void Start()
    {
        if (interactUI != null)
            interactUI.SetActive(false);

        spriteRenderer = GetComponent<SpriteRenderer>();
        doorCollider = GetComponent<Collider2D>();
    }

    public void TryOpenDoor()
    {
        if (isOpen) return;
        
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            PlayerInventory inventory = player.GetComponent<PlayerInventory>();
            
            if (inventory != null && inventory.HasKey(requiredKeyID) && inventory.HasKey(requiredKeyID2) && inventory.HasKey(requiredKeyID3))
            {
                OpenDoor();
            }
            else
            {
                DoorLocked();
            }
        }
    }

    void DoorLocked()
    {
        
        Debug.Log("Door is locked! You need the key: " + requiredKeyID);
    }

    void OpenDoor()
    {
        isOpen = true;
        doorAnimator.SetBool("IsOpen", true);

        // Disable collider so player can pass through
        if (doorCollider != null)
        {
            doorCollider.enabled = false;
        }


        Debug.Log("Door opened successfully!");
        hasBeenOpened = true;
    }

    void Update()
    {
        if (isPlayerNearby && Input.GetKeyDown(KeyCode.E))
        {
            TryOpenDoor();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerInventory inventory = other.GetComponent<PlayerInventory>();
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

