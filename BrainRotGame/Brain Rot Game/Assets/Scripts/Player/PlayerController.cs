using UnityEngine;
using System;

public class PlayerController : MonoBehaviour
{
    [Header("Controls")]
    [SerializeField] private KeyCode Left;
    [SerializeField] private KeyCode Right;
    [SerializeField] private KeyCode Up;
    [SerializeField] private KeyCode Down;
    [SerializeField] private KeyCode Flashlight;
    

    public float speed = 3f;

    private Rigidbody2D rb;
    private Animator animator;

    private Vector2 movement;

    private string facingDirection = "Down";
    [SerializeField] private Transform flashlight;
    [SerializeField] public Vector3 upOffset = new Vector3(0.45f, 0, 0);
    [SerializeField] public Vector3 downOffset = new Vector3(0.45f, -0.75f, 0);
    [SerializeField] public Vector3 leftOffset = new Vector3(-0.21f, -0.41f, 0);
    [SerializeField] public Vector3 rightOffset = new Vector3(0.7f, -0.39f, 0);
    
    private SpriteRenderer flashlightRenderer;
    private SpriteRenderer playerRenderer;
    public bool flashlightOn = false;
    public event Action<bool> OnFlashlightToggle;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        flashlightRenderer = flashlight.GetComponent<SpriteRenderer>();
        playerRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        movement = Vector2.zero;

        if (Input.GetKey(Left))
            movement.x = -1;
        else if (Input.GetKey(Right))
            movement.x = 1;

        if (Input.GetKey(Up))
            movement.y = 1;
        else if (Input.GetKey(Down))
            movement.y = -1;

        if (movement.y > 0.1f)
        {
            animator.SetFloat("MoveX", 0);
            animator.SetFloat("MoveY", 1);
            facingDirection = "Up";
        }
        else if (movement.y < -0.1f)
        {
            animator.SetFloat("MoveX", 0);
            animator.SetFloat("MoveY", -1);
            facingDirection = "Down";
        }
        else if (movement.x > 0.1f)
        {
            animator.SetFloat("MoveX", 1);
            animator.SetFloat("MoveY", 0);
            facingDirection = "Right";
        }
        else if (movement.x < -0.1f)
        {
            animator.SetFloat("MoveX", -1);
            animator.SetFloat("MoveY", 0);
            facingDirection = "Left";
        }

        animator.SetBool("IsMoving", movement.sqrMagnitude > 0.01f);
        //ChatGPT helped with detecting movement via sqrMagnitude method

        if (facingDirection == "Up"){
            flashlight.localRotation = Quaternion.Euler(0, 0, -90f);
            flashlight.localPosition = upOffset;
            flashlightRenderer.sortingOrder = playerRenderer.sortingOrder - 1;
        }
        else if (facingDirection == "Down"){
            flashlight.localRotation = Quaternion.Euler(0, 0, 90f);
            flashlight.localPosition = downOffset;
            flashlightRenderer.sortingOrder = playerRenderer.sortingOrder + 1;
        }
        else if (facingDirection == "Left"){
            flashlight.localRotation = Quaternion.Euler(0, 0, 0f);
            flashlight.localPosition = leftOffset;
            flashlightRenderer.sortingOrder = playerRenderer.sortingOrder + 1;
        }
        else if (facingDirection == "Right"){
            flashlight.localRotation = Quaternion.Euler(0, 0, 180f);
            flashlight.localPosition = rightOffset;
            flashlightRenderer.sortingOrder = playerRenderer.sortingOrder + 1;
        }

        if (Input.GetKeyDown(Flashlight))
        {
            flashlightOn = !flashlightOn;
            OnFlashlightToggle?.Invoke(flashlightOn);
        }
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement * speed * Time.fixedDeltaTime);
    }
}
