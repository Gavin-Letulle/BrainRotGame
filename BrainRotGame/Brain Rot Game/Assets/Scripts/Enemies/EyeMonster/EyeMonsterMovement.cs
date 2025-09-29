using UnityEngine;

public class EyeMonsterMovement : MonoBehaviour
{
    public Transform player;
    public float speed = 2f;
    public float chaseDistance = 10f;

    [Header("Wandering")]
    public float wanderRadius = 3f;
    public float wanderChangeTime = 2f;
    public LayerMask obstacleMask;   // set this to "Obstacles"
    public float rayDistance = 0.5f;

    private bool isIlluminated;
    private Vector2 wanderTarget;
    private float wanderTimer;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("FlashlightBeam"))
        {
            isIlluminated = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("FlashlightBeam"))
        {
            isIlluminated = false;
        }
    }

    void Start()
    {
        wanderTimer = 0f;
        PickNewWanderTarget();

        // Force auto-assign Player
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }
    }

    void Update()
    {
        if (player == null) return;

        if (isIlluminated)
        {
            // Freeze when illuminated
            return;
        }

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (distanceToPlayer < chaseDistance)
        {
            HuntPlayer();
        }
        else
        {
            Wander();
        }
    }

    void HuntPlayer()
    {
        Vector2 target = player.position;
        Vector2 dirToPlayer = (target - (Vector2)transform.position).normalized;

        RaycastHit2D hitFront = Physics2D.Raycast(transform.position, dirToPlayer, rayDistance, obstacleMask);
        if (hitFront.collider != null)
        {
            Vector2 leftDir = Quaternion.Euler(0, 0, 30) * dirToPlayer;
            Vector2 rightDir = Quaternion.Euler(0, 0, -30) * dirToPlayer;

            bool leftClear = !Physics2D.Raycast(transform.position, leftDir, rayDistance, obstacleMask);
            bool rightClear = !Physics2D.Raycast(transform.position, rightDir, rayDistance, obstacleMask);

            if (leftClear) target = (Vector2)transform.position + leftDir;
            else if (rightClear) target = (Vector2)transform.position + rightDir;
        }

        transform.position = Vector2.MoveTowards(transform.position, target, speed * Time.deltaTime);
    }

    void Wander()
    {
        wanderTimer -= Time.deltaTime;
        if (wanderTimer <= 0f)
        {
            PickNewWanderTarget();
            wanderTimer = wanderChangeTime;
        }

        Vector2 dir = (wanderTarget - (Vector2)transform.position).normalized;
        RaycastHit2D hit = Physics2D.Raycast(transform.position, dir, rayDistance, obstacleMask);

        if (hit.collider != null)
        {
            PickNewWanderTarget();
            dir = (wanderTarget - (Vector2)transform.position).normalized;
        }

        transform.position = Vector2.MoveTowards(transform.position, wanderTarget, speed * Time.deltaTime);
    }

    void PickNewWanderTarget()
    {
        wanderTarget = (Vector2)transform.position + Random.insideUnitCircle * wanderRadius;
    }
}
