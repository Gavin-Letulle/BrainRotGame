using UnityEngine;

public class FlashlightScript : MonoBehaviour
{
    public PlayerController player;
    private SpriteRenderer flashlightRenderer;
    public Sprite flashlightOnSprite;
    public Sprite flashlightOffSprite;

    void Awake()
    {
        flashlightRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        bool isOn = player.flashlightOn;
        if (isOn)
        {
            flashlightRenderer.sprite = flashlightOnSprite;
        }
        else
        {
            flashlightRenderer.sprite = flashlightOffSprite;
        }
    }
}
