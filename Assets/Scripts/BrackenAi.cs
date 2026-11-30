
using UnityEngine;

public class BrackenAI : MonoBehaviour
{
    private CharacterController controller;
    private Transform player;

    [Header("Movement")]
    public float speed = 3.5f;
    public float gravity = -9.81f;

    [Header("Detection")]
    public Transform playerCamera;
    public float detectionAngle = 25f;
    public float detectionDistance = 40f;

    [Header("Hunting")]
    public float huntingSpeed = 3.5f;
    public float rotationSpeed = 180f;
    public float stoppingDistance = 5f;

    [Header("Retreat")]
    public float retreatSpeed = 4f;
    public float retreatDistance = 8f;
    public float retreatDuration = 3f;

    [Header("Attack")]
    public float attackDistance = 1.5f;
    public float attackDuration = 1f;
    public float attackSpeed = 15f;

    private bool isAttacking = false;
    private float attackTimer = 0f;
    private float cooldownTimer = 0f;

    private float retreatTimer = 0f;
    private bool isRetreating = false;

    private bool isBeingWatched;

    private Vector3 velocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
            playerCamera = Camera.main.transform;
            Debug.Log("Jugador encontrado");
        }
        else
        {
            Debug.LogError("No se encontró al jugador");
        }
    }

    void Update()
    {
        if (player == null) return;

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

        if (isAttacking)
        {
            attackTimer -= Time.deltaTime;

            movement = Attacking();

            if (distance < 0.8f || attackTimer <= 0)
            {
                isAttacking = false;
            }
        }
        else if (distance <= attackDistance && cooldownTimer <= 0)
        {
            Attack();
        }
        else if (isRetreating)
        {
            retreatTimer -= Time.deltaTime;

            movement = Retreating();

            if (retreatTimer <= 0)
            {
                isRetreating = false;
            }
        }
        else if (isBeingWatched)
        {
            isRetreating = true;
            retreatTimer = retreatDuration;
        }
        else
        {
            movement = Hunting();
        }

        movement += Vector3.up * velocity.y;

        controller.Move(movement * Time.deltaTime);
    }

    private bool IsPlayerLooking()
    {
        Vector3 directionToEnemy =
            (transform.position - playerCamera.position).normalized;

        float angle = Vector3.Angle(
            playerCamera.forward,
            directionToEnemy
        );

        if (angle > detectionAngle)
            return false;

        if (Vector3.Distance(playerCamera.position, transform.position)
            > detectionDistance)
            return false;

        RaycastHit hit;

        if (Physics.Raycast(
            playerCamera.position,
            directionToEnemy,
            out hit,
            detectionDistance))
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
    private Vector3 Retreating()
    {
        Vector3 direction = transform.position - player.position;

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

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        if (distance < retreatDistance)
        {
            return transform.forward * retreatSpeed;
        }

        return Vector3.zero;
    }
    private void Attack()
    {
        isAttacking = true;
        attackTimer = attackDuration;

        Debug.Log("¡BRACKEN ATACANDO!");
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Global.personajeMuerto = true;
            Debug.Log("Personaje asesinado por bracken");
        }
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
}
