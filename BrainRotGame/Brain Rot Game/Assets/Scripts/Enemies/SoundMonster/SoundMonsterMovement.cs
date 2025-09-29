using UnityEngine;

public class SoundMonsterMovement : MonoBehaviour
{
    public Transform player;
    public float speed = 5f;

    [Header("Wandering")]
    public float wanderRadius = 3f;        // how far to pick wander targets
    public float wanderChangeTime = 2f;    // seconds before picking a new target
    public LayerMask obstacleMask;         // assign your walls layer here
    public float rayDistance = 0.5f;       // how far ahead to raycast

    private Rigidbody2D rb;
    private Animator animator;
    private bool isIlluminated;

    // internal wander state
    private Vector2 wanderTarget;
    private float wanderTimer;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("FlashlightBeam"))
        {
            // now illuminated – chase
            isIlluminated = true;
            // TODO: add chase sound / animation if desired
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("FlashlightBeam"))
        {
            // no longer illuminated – resume wandering
            isIlluminated = false;
            // TODO: add wander sound / animation if desired
        }
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        wanderTimer = 0f;
        PickNewWanderTarget();
    }

    void Update()
    {
        if (player == null) return;

        if (isIlluminated)
        {
            // CHASE behaviour when in flashlight
            Vector2 dirToPlayer = (player.position - transform.position).normalized;
            RaycastHit2D hitFront = Physics2D.Raycast(transform.position, dirToPlayer, rayDistance, obstacleMask);

            if (hitFront.collider != null)
            {
                // try offset directions to steer around the obstacle
                Vector2 leftDir = Quaternion.Euler(0, 0, 30) * dirToPlayer;
                Vector2 rightDir = Quaternion.Euler(0, 0, -30) * dirToPlayer;

                bool leftClear = !Physics2D.Raycast(transform.position, leftDir, rayDistance, obstacleMask);
                bool rightClear = !Physics2D.Raycast(transform.position, rightDir, rayDistance, obstacleMask);

                if (leftClear) dirToPlayer = leftDir;
                else if (rightClear) dirToPlayer = rightDir;
                else
                {
                    Wander();
                    return;
                }
            }

            // move a small step in whichever direction is currently chosen
            transform.position = Vector2.MoveTowards(
                transform.position,
                player.position,
                speed * Time.deltaTime);
        }
        else
        {
            // WANDER behaviour when not illuminated
            Wander();
        }
        Debug.DrawLine(transform.position, player.position, Color.red);
    }

    void Wander()
    {
        // countdown to next target
        wanderTimer -= Time.deltaTime;
        if (wanderTimer <= 0f)
        {
            PickNewWanderTarget();
            wanderTimer = wanderChangeTime;
        }

        Vector2 dir = (wanderTarget - (Vector2)transform.position).normalized;

        // obstacle check in front
        RaycastHit2D hit = Physics2D.Raycast(transform.position, dir, rayDistance, obstacleMask);
        if (hit.collider != null)
        {
            // hit wall – pick new wander target immediately
            PickNewWanderTarget();
            dir = (wanderTarget - (Vector2)transform.position).normalized;
        }

        // move toward current wander target
        transform.position = Vector2.MoveTowards(transform.position, wanderTarget, speed * Time.deltaTime);
    }

    void PickNewWanderTarget()
    {
        // choose a random point around current position
        wanderTarget = (Vector2)transform.position + Random.insideUnitCircle * wanderRadius;
    }
}