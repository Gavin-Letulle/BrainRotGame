using UnityEngine;

public class SpriteDisabler : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    public Transform player;
    public float detectionRange = 2f;
    private bool inFlashlight;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.enabled = false;
        inFlashlight = false;
    }

    void Update()
    {
        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= detectionRange)
        {
            spriteRenderer.enabled = true;
        }
        else if (inFlashlight == false)
        {
            spriteRenderer.enabled = false;
        }
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("FlashlightBeam"))
        {
            spriteRenderer.enabled = true;
            inFlashlight = true;
        }
    }
    
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("FlashlightBeam"))
        {
            spriteRenderer.enabled = false;
            inFlashlight = false;
        }
    }
}