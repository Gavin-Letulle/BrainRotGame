using UnityEngine;

public class SpriteSorter : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void LateUpdate()
    {
        //ChatGPT helped write this sprite sorter script to attach to all objects with a sprite renderer
        spriteRenderer.sortingOrder = -(int)(transform.position.y * 100);
    }
}
