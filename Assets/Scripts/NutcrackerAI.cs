using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class NutcrackerAI : MonoBehaviour
{
    [Header("Movement")]
    public float patrolSpeed = 2f;
    public float approachSpeed = 4f;
    public float rotationSpeed = 180f;
    public float gravity = -9.81f;

    [Header("Detection")]
    public float sightRange = 22f;
    public float sightAngle = 120f;
    public float lookAngle = 40f;
    public float loseSightTime = 4f;
    public float wallCheckDistance = 1.5f;

    [Header("Shooting")]
    public float shootRange = 10f;
    public float aimTime = 1.5f;

    private enum State { Patrol, Stare, Approach, Aim }
    private State state = State.Patrol;
    private CharacterController controller;
    private Transform player;
    private Quaternion patrolTarget;
    private Vector3 lastSeenPosition;
    private float patrolTimer;
    private float lostTimer;
    private float aimTimer;
    private float velocityY;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null) player = playerObject.transform;
        PickNewDirection();
    }

    void Update()
    {
        if (player == null || Global.personajeMuerto) return;

        bool sees = CanSeePlayer();
        Vector3 flatToPlayer = player.position - transform.position;
        flatToPlayer.y = 0f;
        float distance = flatToPlayer.magnitude;

        if (sees)
        {
            lostTimer = 0f;
            lastSeenPosition = player.position;
            if (distance <= shootRange) state = State.Aim;
            else if (PlayerIsLooking()) state = State.Stare;
            else state = State.Approach;
        }
        else if (state != State.Patrol)
        {
            lostTimer += Time.deltaTime;
            state = State.Approach;
            Vector3 toLast = lastSeenPosition - transform.position;
            toLast.y = 0f;
            if (lostTimer > loseSightTime || toLast.magnitude < 1f)
            {
                state = State.Patrol;
                PickNewDirection();
            }
        }

        if (state != State.Aim) aimTimer = 0f;

        Vector3 move = Vector3.zero;

        switch (state)
        {
            case State.Patrol:
                transform.rotation = Quaternion.RotateTowards(transform.rotation, patrolTarget, rotationSpeed * Time.deltaTime);
                move = transform.forward * patrolSpeed;
                patrolTimer -= Time.deltaTime;
                if (WallAhead() || patrolTimer <= 0f) PickNewDirection();
                break;

            case State.Stare:
                FaceTowards(player.position);
                break;

            case State.Approach:
                FaceTowards(lastSeenPosition);
                if (!WallAhead()) move = transform.forward * approachSpeed;
                break;

            case State.Aim:
                FaceTowards(player.position);
                aimTimer += Time.deltaTime;
                if (aimTimer >= aimTime)
                {
                    Global.personajeMuerto = true;
                    Debug.Log("Personaje asesinado por nutcracker");
                }
                break;
        }

        if (controller.isGrounded && velocityY < 0f) velocityY = -2f;
        velocityY += gravity * Time.deltaTime;
        move.y = velocityY;
        controller.Move(move * Time.deltaTime);
    }

    private void FaceTowards(Vector3 target)
    {
        Vector3 dir = target - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.01f) return;
        transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(dir), rotationSpeed * Time.deltaTime);
    }

    private void PickNewDirection()
    {
        patrolTarget = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
        patrolTimer = Random.Range(2f, 5f);
    }

    private bool PlayerIsLooking()
    {
        Vector3 playerForward = player.forward;
        playerForward.y = 0f;
        Vector3 toNutcracker = transform.position - player.position;
        toNutcracker.y = 0f;
        return Vector3.Angle(playerForward, toNutcracker) <= lookAngle;
    }

    private bool WallAhead()
    {
        Vector3 origin = transform.position + Vector3.up * 0.5f;
        if (Physics.Raycast(origin, transform.forward, out RaycastHit hit, wallCheckDistance, ~0, QueryTriggerInteraction.Ignore))
        {
            if (hit.transform.root == transform.root) return false;
            if (hit.transform.root == player.root) return false;
            return true;
        }
        return false;
    }

    private bool CanSeePlayer()
    {
        Vector3 origin = transform.position + Vector3.up * 0.5f;
        Vector3 target = player.position + Vector3.up * 0.5f;
        Vector3 dir = target - origin;
        if (dir.magnitude > sightRange) return false;
        Vector3 flatDir = new Vector3(dir.x, 0f, dir.z);
        if (Vector3.Angle(transform.forward, flatDir) > sightAngle * 0.5f) return false;
        if (Physics.Raycast(origin, dir.normalized, out RaycastHit hit, sightRange, ~0, QueryTriggerInteraction.Ignore))
        {
            return hit.transform.root == player.root;
        }
        return false;
    }
}