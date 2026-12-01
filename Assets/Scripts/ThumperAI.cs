using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class ThumperAI : MonoBehaviour
{
    [Header("Movement")]
    public float wanderSpeed = 2.5f;
    public float chargeSpeed = 12f;
    public float wanderTurnSpeed = 120f;
    public float chargeTurnSpeed = 45f;
    public float gravity = -9.81f;

    [Header("Detection")]
    public float sightRange = 20f;
    public float sightAngle = 140f;
    public float loseSightTime = 2.5f;
    public float wallCheckDistance = 1.5f;

    [Header("Combat")]
    public float stunDuration = 1.5f;
    public float killDistance = 1.3f;

    private enum State { Wander, Charge, Stunned }
    private State state = State.Wander;
    private CharacterController controller;
    private Transform player;
    private Quaternion wanderTarget;
    private float wanderTimer;
    private float stunTimer;
    private float lostTimer;
    private float velocityY;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null) player = playerObject.transform;
        PickNewDirection(false);
    }

    void Update()
    {
        if (player == null || Global.personajeMuerto) return;

        Vector3 move = Vector3.zero;
        bool sees = CanSeePlayer();

        switch (state)
        {
            case State.Wander:
                transform.rotation = Quaternion.RotateTowards(transform.rotation, wanderTarget, wanderTurnSpeed * Time.deltaTime);
                move = transform.forward * wanderSpeed;
                wanderTimer -= Time.deltaTime;
                if (WallAhead() || wanderTimer <= 0f) PickNewDirection(false);
                if (sees)
                {
                    state = State.Charge;
                    lostTimer = 0f;
                }
                break;

            case State.Charge:
                Vector3 toPlayer = player.position - transform.position;
                toPlayer.y = 0f;
                if (toPlayer.sqrMagnitude > 0.01f)
                {
                    transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(toPlayer), chargeTurnSpeed * Time.deltaTime);
                }
                move = transform.forward * chargeSpeed;
                if (sees) lostTimer = 0f;
                else lostTimer += Time.deltaTime;
                if (lostTimer > loseSightTime)
                {
                    state = State.Wander;
                    PickNewDirection(false);
                }
                else if (WallAhead())
                {
                    state = State.Stunned;
                    stunTimer = stunDuration;
                }
                break;

            case State.Stunned:
                stunTimer -= Time.deltaTime;
                if (stunTimer <= 0f)
                {
                    state = State.Wander;
                    PickNewDirection(true);
                }
                break;
        }

        if (state != State.Stunned)
        {
            Vector3 flat = player.position - transform.position;
            flat.y = 0f;
            if (flat.magnitude <= killDistance)
            {
                Global.personajeMuerto = true;
                Debug.Log("Personaje asesinado por thumper");
            }
        }

        if (controller.isGrounded && velocityY < 0f) velocityY = -2f;
        velocityY += gravity * Time.deltaTime;
        move.y = velocityY;
        controller.Move(move * Time.deltaTime);
    }

    private void PickNewDirection(bool turnAround)
    {
        float yaw = turnAround
            ? transform.eulerAngles.y + Random.Range(120f, 240f)
            : Random.Range(0f, 360f);
        wanderTarget = Quaternion.Euler(0f, yaw, 0f);
        wanderTimer = Random.Range(2f, 5f);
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