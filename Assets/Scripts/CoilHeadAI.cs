using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class CoilHeadAI : MonoBehaviour
{
    [Header("Movement")]
    public float patrolSpeed = 4.5f;
    public float chargeSpeed = 9.5f;
    public float rotationSpeed = 360f;
    public float gravity = -9.81f;

    [Header("Vision Sensors")]
    public float detectionRange = 35f;
    public float playerLookAngle = 35f; // Ángulo cerrado para que tengas que apuntarle bien para congelarlo
    public float wallCheckDistance = 1.6f;

    [Header("Combat")]
    public float killDistance = 1.4f;

    private enum State { Frozen, Wander, Chase }
    private State state = State.Wander;

    private CharacterController controller;
    private Transform player;

    private Quaternion wanderTarget;
    private float wanderTimer;
    private float velocityY;
    private float avoidSide = 1f;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
        }

        PickNewDirection(false);
    }

    void Update()
    {
        if (player == null || Global.personajeMuerto) return;

        float distToPlayer = Vector3.Distance(transform.position, player.position);

    
        if (IsPlayerLooking())
        {
            state = State.Frozen;
        }
       
        else if (distToPlayer <= detectionRange)
        {
            state = State.Chase;
        }
        
        else
        {
            state = State.Wander;
        }

        Vector3 move = Vector3.zero;

        switch (state)
        {
            case State.Frozen:
                
                move = Vector3.zero;
                break;

            case State.Wander:
                transform.rotation = Quaternion.RotateTowards(transform.rotation, wanderTarget, rotationSpeed * Time.deltaTime);
                move = transform.forward * patrolSpeed;
                wanderTimer -= Time.deltaTime;

                if (IsWallInDirection(transform.forward, wallCheckDistance) || wanderTimer <= 0f)
                {
                    PickNewDirection(true);
                }
                break;

            case State.Chase:
                Vector3 toPlayer = player.position - transform.position;
                toPlayer.y = 0f;

                Vector3 desiredDir = toPlayer.normalized;

                if (IsWallInDirection(desiredDir, wallCheckDistance))
                {
                    Vector3 rightDir = Quaternion.Euler(0f, 85f * avoidSide, 0f) * desiredDir;
                    Vector3 leftDir = Quaternion.Euler(0f, -85f * avoidSide, 0f) * desiredDir;

                    if (!IsWallInDirection(rightDir, wallCheckDistance))
                        desiredDir = rightDir;
                    else if (!IsWallInDirection(leftDir, wallCheckDistance))
                    {
                        avoidSide *= -1f;
                        desiredDir = leftDir;
                    }
                }

                if (desiredDir.sqrMagnitude > 0.01f)
                {
                    Quaternion targetRot = Quaternion.LookRotation(desiredDir);
                    transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
                }

                move = transform.forward * chargeSpeed;
                break;
        }

        
        if (state != State.Frozen)
        {
            Vector3 flatToPlayer = player.position - transform.position;
            flatToPlayer.y = 0f;
            if (flatToPlayer.magnitude <= killDistance)
            {
                Global.personajeMuerto = true;
                Debug.Log("Personaje asesinado por Coil-Head");
            }
        }

       
        if (controller.isGrounded && velocityY < 0f) velocityY = -2f;
        velocityY += gravity * Time.deltaTime;
        move.y = velocityY;

        controller.Move(move * Time.deltaTime);
    }

    private bool IsPlayerLooking()
    {
        Vector3 origin = player.position + Vector3.up * 0.5f;
        Vector3 target = transform.position + Vector3.up * 0.5f;
        Vector3 dirToEnemy = target - origin;

        if (dirToEnemy.magnitude > detectionRange) return false;

        Vector3 playerForward = player.forward;
        playerForward.y = 0f;
        Vector3 flatDir = new Vector3(dirToEnemy.x, 0f, dirToEnemy.z);

        
        if (Vector3.Angle(playerForward, flatDir) > playerLookAngle) return false;

        
        if (Physics.Raycast(origin, dirToEnemy.normalized, out RaycastHit hit, detectionRange, ~0, QueryTriggerInteraction.Ignore))
        {
            return hit.transform.root == transform.root;
        }

        return false;
    }

    private void PickNewDirection(bool turnAround)
    {
        float yaw = turnAround
            ? transform.eulerAngles.y + (Random.value > 0.5f ? 90f : -90f)
            : Random.Range(0f, 360f);
        wanderTarget = Quaternion.Euler(0f, yaw, 0f);
        wanderTimer = Random.Range(2f, 4f);
    }

    private bool IsWallInDirection(Vector3 dir, float dist)
    {
        Vector3 origin = transform.position + Vector3.up * 0.5f;
        if (Physics.Raycast(origin, dir.normalized, out RaycastHit hit, dist, ~0, QueryTriggerInteraction.Ignore))
        {
            if (hit.transform.root == transform.root) return false;
            if (hit.transform.root == player.root) return false;
            return true;
        }
        return false;
    }
}