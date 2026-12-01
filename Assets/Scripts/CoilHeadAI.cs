using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class CoilHeadAI : MonoBehaviour
{
    private CharacterController controller;
    private Transform player;

    [Header("Movement")]
    public float speed = 6.5f;
    public float gravity = -9.81f;

    [Header("Detection")]
    public float detectionAngle = 35f;
    public float detectionDistance = 40f;

    [Header("Hunting")]
    public float huntingSpeed = 6.5f;
    public float rotationSpeed = 360f;
    public float stoppingDistance = 0.5f;

    [Header("Attack")]
    public float attackDistance = 2.0f;
    public float attackDuration = 0.8f;
    public float attackSpeed = 14f;

    private bool isAttacking = false;
    private float attackTimer = 0f;
    private bool isBeingWatched;

    private Vector3 velocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }
        else
        {
            Debug.LogError("No se encontró al jugador");
        }
    }

    void Update()
    {
        if (player == null || Global.personajeMuerto) return;

        isBeingWatched = IsPlayerLooking();

        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        velocity.y += gravity * Time.deltaTime;

        Vector3 movement = Vector3.zero;

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        // Si el jugador lo está mirando, se congela por completo (cancela ataque y persecución)
        if (isBeingWatched)
        {
            isAttacking = false;
            movement = Vector3.zero;
        }
        else if (isAttacking)
        {
            attackTimer -= Time.deltaTime;
            movement = Attacking();

            if (distance < 0.8f || attackTimer <= 0)
            {
                isAttacking = false;
            }
        }
        else if (distance <= attackDistance)
        {
            Attack();
        }
        else
        {
            movement = Hunting();
        }

        movement += Vector3.up * velocity.y;

        controller.Move(movement * Time.deltaTime);

        // Matar al jugador si lo alcanza mientras no está congelado
        if (!isBeingWatched && distance <= 1.3f)
        {
            Global.personajeMuerto = true;
            Debug.Log("Personaje asesinado por Coil-Head");
        }
    }

    private bool IsPlayerLooking()
    {
        Vector3 origin = player.position + Vector3.up * 0.5f;
        Vector3 target = transform.position + Vector3.up * 0.5f;
        Vector3 directionToEnemy = (target - origin).normalized;

        float distance = Vector3.Distance(origin, target);
        if (distance > detectionDistance)
            return false;

        Vector3 playerForward = player.forward;
        playerForward.y = 0f;

        Vector3 flatDirection = new Vector3(directionToEnemy.x, 0f, directionToEnemy.z).normalized;

        float angle = Vector3.Angle(playerForward, flatDirection);

        if (angle > detectionAngle)
            return false;

        RaycastHit hit;

        if (Physics.Raycast(origin, directionToEnemy, out hit, detectionDistance, ~0, QueryTriggerInteraction.Ignore))
        {
            if (hit.transform.root == transform.root)
            {
                return true;
            }
        }

        return false;
    }

    private Vector3 Hunting()
    {
        if (isBeingWatched)
            return Vector3.zero;

        Vector3 direction = player.position - transform.position;
        direction.y = 0;

        float distance = direction.magnitude;

        if (distance > stoppingDistance)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );

            return transform.forward * huntingSpeed;
        }

        return Vector3.zero;
    }

    private void Attack()
    {
        isAttacking = true;
        attackTimer = attackDuration;
        Debug.Log("¡COIL-HEAD ATACANDO!");
    }

    private Vector3 Attacking()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0;

        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        return transform.forward * attackSpeed;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isBeingWatched && other.CompareTag("Player"))
        {
            Global.personajeMuerto = true;
            Debug.Log("Personaje asesinado por Coil-Head");
        }
    }
}