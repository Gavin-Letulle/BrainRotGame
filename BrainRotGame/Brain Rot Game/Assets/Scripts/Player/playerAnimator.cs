using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    public PlayerController player;
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void OnEnable()
    {
        player.OnMove += HandleMove;
    }

    void OnDisable()
    {
        player.OnMove -= HandleMove;
    }

    private void HandleMove(Vector2 movement, string facing)
    {
        if (facing == "Up")
        {
            animator.SetFloat("MoveX", 0);
            animator.SetFloat("MoveY", 1);
        }
        else if (facing == "Down")
        {
            animator.SetFloat("MoveX", 0);
            animator.SetFloat("MoveY", -1);
        }
        else if (facing == "Right")
        {
            animator.SetFloat("MoveX", 1);
            animator.SetFloat("MoveY", 0);
        }
        else if (facing == "Left")
        {
            animator.SetFloat("MoveX", -1);
            animator.SetFloat("MoveY", 0);
        }

        if (movement.sqrMagnitude > 0.01f)
        {
            animator.SetBool("IsMoving", true);
        }
        else
        {
            animator.SetBool("IsMoving", false);
        }
    }
}
