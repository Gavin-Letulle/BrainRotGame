using UnityEngine;

public class EyeMonsterMovement : MonoBehaviour
{
    public Transform player;
    public float speed = 2f;
    public float chaseDistance = 10f;

    [Header("Wandering")]
    public float wanderRadius = 4f;
    public float wanderChangeTime = 2f;
    public LayerMask obstacleMask; //walls and props
    public float rayDistance = 5f;

    [Header("Look Around")]
    public float lookAroundTime = 1.5f; // seconds to pause after losing player/light
    private float lookTimer = 0f;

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
            lookTimer = lookAroundTime; // pause to "look" around
            PickNewWanderTarget();
        }
    }

    void Start()
    {
        wanderTimer = 0f;
        PickNewWanderTarget();

        // Force auto-assign Player for assurance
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
            // Freezes when illuminated
            return;
        }

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (distanceToPlayer < chaseDistance)
        {
            HuntPlayer();
        }
        else
        {
            if (lookTimer > 0f) 
            {
                lookTimer -= Time.deltaTime;
                return;
            }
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

            if (leftClear) target = (Vector2)transform.position + leftDir;  // built a trivial bias to the left for obstacle avoidance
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
        float distance = Random.Range(1f, wanderRadius);
        Vector2 direction = Random.insideUnitCircle.normalized;
        wanderTarget = (Vector2)transform.position + direction * distance;
    }
}
