using UnityEngine;

public class Key3Pickup : MonoBehaviour
{
    [Header("Key Settings")]
    public string keyID = "door3"; 
    public AudioClip pickupSound;
    
    private void OnTriggerEnter2D(Collider2D other) 
    {
        if (other.CompareTag("Player"))
        {
            PlayerInventory inventory = other.GetComponent<PlayerInventory>();
            
            if (inventory != null)
            {
                inventory.AddKey(keyID);
                
                if (pickupSound != null)
                {
                    AudioSource.PlayClipAtPoint(pickupSound, transform.position);
                }
                
                GetComponent<SpriteRenderer>().enabled = false;
                GetComponent<Collider2D>().enabled = false;
                
                Destroy(gameObject, pickupSound != null ? pickupSound.length : 0.1f);
            }
            else
            {
                Debug.LogError("PlayerInventory component not found on player!");
            }
        }
    }
}