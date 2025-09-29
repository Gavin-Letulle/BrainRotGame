using UnityEngine;
using UnityEngine.Rendering.Universal;

public class FlashlightScript : MonoBehaviour
{
    public PlayerController player;
    private SpriteRenderer flashlightRenderer;
    private SpriteRenderer playerRenderer;

    public Sprite flashlightOnSprite;
    public Sprite flashlightOffSprite;

    [Header("Offsets")]
    public Vector3 upOffset = new Vector3(0.45f, 0, 0);
    public Vector3 downOffset = new Vector3(0.45f, -0.75f, 0);
    public Vector3 leftOffset = new Vector3(-0.21f, -0.41f, 0);
    public Vector3 rightOffset = new Vector3(0.7f, -0.39f, 0);

    public Light2D flashlightLight;

    public AudioClip flashlightOnClip;
    public AudioClip flashlightOffClip;
    private AudioSource audioSource;
    private bool lastFlashlightState;

    void Start()
    {
        flashlightRenderer = GetComponent<SpriteRenderer>();
        playerRenderer = player.GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
        lastFlashlightState = player.flashlightOn;
    }

    void Update()
    {
        if (player.flashlightOn != lastFlashlightState){
            if (player.flashlightOn){
                audioSource.Stop();
                audioSource.PlayOneShot(flashlightOnClip);
            }
            else{
                audioSource.Stop();
                audioSource.PlayOneShot(flashlightOffClip);
            }
            lastFlashlightState = player.flashlightOn;
        }

        if (player.flashlightOn)
        {
            flashlightRenderer.sprite = flashlightOnSprite;
        }
        else
        {
            flashlightRenderer.sprite = flashlightOffSprite;
        }

        if (flashlightLight != null){
            flashlightLight.enabled = player.flashlightOn;
        }

        string facing = player.GetFacingDirection();
        //test

        if (facing == "Up")
        {
            transform.localRotation = Quaternion.Euler(0, 0, -90f);
            transform.localPosition = upOffset;
            flashlightRenderer.sortingOrder = playerRenderer.sortingOrder - 1;
        }
        else if (facing == "Down")
        {
            transform.localRotation = Quaternion.Euler(0, 0, 90f);
            transform.localPosition = downOffset;
            flashlightRenderer.sortingOrder = playerRenderer.sortingOrder + 1;
        }
        else if (facing == "Left")
        {
            transform.localRotation = Quaternion.Euler(0, 0, 0f);
            transform.localPosition = leftOffset;
            flashlightRenderer.sortingOrder = playerRenderer.sortingOrder + 1;
        }
        else if (facing == "Right")
        {
            transform.localRotation = Quaternion.Euler(0, 0, 180f);
            transform.localPosition = rightOffset;
            flashlightRenderer.sortingOrder = playerRenderer.sortingOrder + 1;
        }
    }
}
