using UnityEngine;
using System;

public class PlayerController : MonoBehaviour
{
    public ParticleSystem dust;

    // comment for commite

    [Header("Controls")]
    [SerializeField] private KeyCode Left;
    [SerializeField] private KeyCode Right;
    [SerializeField] private KeyCode Up;
    [SerializeField] private KeyCode Down;
    [SerializeField] private KeyCode Flashlight;

    public float speed = 3f;

    private Rigidbody2D rb;
    private Vector2 movement;
    private string facingDirection = "Down";

    public bool flashlightOn = false;
    public event Action<bool> OnFlashlightToggle;
    public event Action<Vector2, string> OnMove;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        movement = Vector2.zero;
        bool isMoving = false;

        if (Input.GetKey(Left))
        {
            movement.x = -1;
            isMoving = true;
        }
        else if (Input.GetKey(Right))
        {
            movement.x = 1;
            isMoving = true;
        }

        if (Input.GetKey(Up))
        {
            movement.y = 1;
            isMoving = true;
        }
        else if (Input.GetKey(Down))
        {
            movement.y = -1;
            isMoving = true;
        }

        if(isMoving)
            CreateDust();
        else StopDust();

        if (movement.y > 0.1f)
        {
            facingDirection = "Up";
        }
        else if (movement.y < -0.1f)
        {
            facingDirection = "Down";
        }
        else if (movement.x > 0.1f)
        {
            facingDirection = "Right";
        }
        else if (movement.x < -0.1f)
        {
            facingDirection = "Left";
        }

        OnMove?.Invoke(movement, facingDirection);

        if (Input.GetKeyDown(Flashlight))
        {
            flashlightOn = !flashlightOn;
            OnFlashlightToggle?.Invoke(flashlightOn);
        }
    }

    void FixedUpdate()
    {
        if (movement != Vector2.zero)
        {
            movement = movement.normalized;
        }
        rb.MovePosition(rb.position + movement * speed * Time.fixedDeltaTime);
    }

    public string GetFacingDirection()
    {
        return facingDirection;
    }

    void CreateDust()
    {
        if (!dust.isPlaying)
            dust.Play();
    }

    void StopDust()
    {
        if (dust.isPlaying)
            dust.Stop();
    }

    public Vector2 GetMovementVector()
    {
        return movement;
    }
}