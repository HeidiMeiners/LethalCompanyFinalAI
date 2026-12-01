using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class EyelessDogAI : MonoBehaviour
{
    [Header("Movement")]
    public float wanderSpeed = 3.5f;
    public float chargeSpeed = 9.5f;
    public float rotationSpeed = 360f;
    public float gravity = -9.81f;

    [Header("Hearing Sensors")]
    public float stepHearingRange = 14f;
    public float gunshotHearingRange = 35f;
    public float minNoiseSpeed = 0.5f;
    public float wallCheckDistance = 1.6f;

    [Header("Combat & Health")]
    public float killDistance = 1.4f;
    public int maxHealth = 3;
    private int currentHealth;

    private enum State { Wander, ChaseSound }
    private State state = State.Wander;

    private CharacterController controller;
    private Transform player;
    private CharacterController playerController;

    private Quaternion wanderTarget;
    private float wanderTimer;
    private Vector3 lastHeardPosition;
    private float velocityY;
    private float avoidSide = 1f;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        currentHealth = maxHealth;

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
            playerController = playerObject.GetComponent<CharacterController>();
        }

        PickNewDirection(false);
    }

    void Update()
    {
        if (player == null || Global.personajeMuerto) return;

        ListenForNoise();

        Vector3 move = Vector3.zero;

        switch (state)
        {
            case State.Wander:
                transform.rotation = Quaternion.RotateTowards(transform.rotation, wanderTarget, rotationSpeed * Time.deltaTime);
                move = transform.forward * wanderSpeed;
                wanderTimer -= Time.deltaTime;

                if (IsWallInDirection(transform.forward, wallCheckDistance) || wanderTimer <= 0f)
                {
                    PickNewDirection(true);
                }
                break;

            case State.ChaseSound:
                Vector3 toSound = lastHeardPosition - transform.position;
                toSound.y = 0f;

                if (toSound.magnitude <= 1.2f)
                {
                    state = State.Wander;
                    PickNewDirection(false);
                    break;
                }

                Vector3 desiredDir = toSound.normalized;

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

        Vector3 flatToPlayer = player.position - transform.position;
        flatToPlayer.y = 0f;
        if (flatToPlayer.magnitude <= killDistance)
        {
            Global.personajeMuerto = true;
            Debug.Log("Personaje asesinado por Eyeless Dog");
        }

        if (controller.isGrounded && velocityY < 0f) velocityY = -2f;
        velocityY += gravity * Time.deltaTime;
        move.y = velocityY;

        controller.Move(move * Time.deltaTime);
    }

    private void ListenForNoise()
    {
        float dist = Vector3.Distance(transform.position, player.position);

        if (Input.GetMouseButtonDown(0) && dist <= gunshotHearingRange)
        {
            lastHeardPosition = player.position;
            state = State.ChaseSound;
            return;
        }

        float playerSpeed = playerController != null ? playerController.velocity.magnitude : 0f;
        if (playerSpeed > minNoiseSpeed && dist <= stepHearingRange)
        {
            lastHeardPosition = player.position;
            state = State.ChaseSound;
        }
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

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        if (player != null)
        {
            lastHeardPosition = player.position;
            state = State.ChaseSound;
        }

        if (currentHealth <= 0)
        {
            Debug.Log("Eyeless Dog eliminado");
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Bullet") || other.name.ToLower().Contains("bullet"))
        {
            TakeDamage(1);
            Destroy(other.gameObject);
        }
    }
}