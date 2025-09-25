using UnityEngine;

public class SoundMonsterMovement : MonoBehaviour
{
    public float speed = 2f;
    private Rigidbody2D rb;
    private Vector2 direction = Vector2.down;
    private Animator animator;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + direction * speed * Time.fixedDeltaTime);

        animator.SetFloat("MoveX", direction.x);
        animator.SetFloat("MoveY", direction.y);
        animator.SetBool("IsMoving", direction != Vector2.zero);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.UpArrow)) direction = Vector2.up;
        if (Input.GetKeyDown(KeyCode.DownArrow)) direction = Vector2.down;
        if (Input.GetKeyDown(KeyCode.LeftArrow)) direction = Vector2.left;
        if (Input.GetKeyDown(KeyCode.RightArrow)) direction = Vector2.right;
    }
}
