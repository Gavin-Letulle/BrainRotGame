using UnityEngine;
using System.Collections;

public class KeyPickup : MonoBehaviour
{
    [Header("Key Settings")]
    public string keyID;
    public AudioClip pickupSound;
    public GameObject interactUI;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerInventory inventory = other.GetComponent<PlayerInventory>();

            if (inventory != null)
            {
                inventory.AddKey(keyID);
                interactUI.SetActive(true);

                if (pickupSound != null)
                {
                    AudioSource.PlayClipAtPoint(pickupSound, transform.position);
                }

                GetComponent<SpriteRenderer>().enabled = false;
                GetComponent<Collider2D>().enabled = false;

                StartCoroutine(UIDelay(2f));

            }
            else
            {
                Debug.LogError("PlayerInventory component not found on player!");
            }
        }
    }

    private IEnumerator UIDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        interactUI.SetActive(false);
        Destroy(gameObject, pickupSound != null ? pickupSound.length : 0.1f);
    }
}