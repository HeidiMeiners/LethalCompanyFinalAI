using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class EyelessDogAI : MonoBehaviour
{
    private CharacterController controller;
    private Transform player;
    private CharacterController playerController;

    [Header("Movement")]
    public float speed = 3.5f;
    public float gravity = -9.81f;

    [Header("Hearing Detection")]
    public float stepHearingDistance = 12f;
    public float gunshotHearingDistance = 35f;
    public float minNoiseSpeed = 0.5f;
    public float memoryDuration = 3f;

    [Header("Hunting")]
    public float huntingSpeed = 6.5f;
    public float rotationSpeed = 240f;
    public float stoppingDistance = 0.5f;

    [Header("Attack & Health")]
    public float attackDistance = 2.0f;
    public float attackDuration = 0.8f;
    public float attackSpeed = 14f;
    public int maxHealth = 3;

    private int currentHealth;
    private bool isAttacking = false;
    private float attackTimer = 0f;
    private float alertTimer = 0f;
    private Vector3 lastHeardPosition;

    private Vector3 velocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        currentHealth = maxHealth;

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
            playerController = playerObject.GetComponent<CharacterController>();
            lastHeardPosition = transform.position;
        }
        else
        {
            Debug.LogError("No se encontró al jugador");
        }
    }

    void Update()
    {
        if (player == null || Global.personajeMuerto) return;

        bool heardNoise = ListenForNoise();

        if (heardNoise)
        {
            lastHeardPosition = player.position;
            alertTimer = memoryDuration;
        }
        else if (alertTimer > 0f)
        {
            alertTimer -= Time.deltaTime;
        }

        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        velocity.y += gravity * Time.deltaTime;

        Vector3 movement = Vector3.zero;

        float distanceToPlayer = Vector3.Distance(
            transform.position,
            player.position
        );

        if (isAttacking)
        {
            attackTimer -= Time.deltaTime;
            movement = Attacking();

            if (distanceToPlayer < 0.8f || attackTimer <= 0f)
            {
                isAttacking = false;
            }
        }
        else if (alertTimer > 0f && distanceToPlayer <= attackDistance)
        {
            Attack();
        }
        else if (alertTimer > 0f)
        {
            movement = Hunting();
        }

        movement += Vector3.up * velocity.y;

        controller.Move(movement * Time.deltaTime);

        if (alertTimer > 0f && distanceToPlayer <= 1.3f)
        {
            Global.personajeMuerto = true;
            Debug.Log("Personaje asesinado por Eyeless Dog");
        }
    }

    private bool ListenForNoise()
    {
        float distance = Vector3.Distance(transform.position, player.position);

        // 1. Escucha disparos a larga distancia
        if (Input.GetMouseButtonDown(0) && distance <= gunshotHearingDistance)
        {
            return true;
        }

        // 2. Escucha pasos si el jugador se está moviendo cerca
        float playerSpeed = playerController != null ? playerController.velocity.magnitude : 0f;
        if (playerSpeed > minNoiseSpeed && distance <= stepHearingDistance)
        {
            return true;
        }

        return false;
    }

    private Vector3 Hunting()
    {
        Vector3 direction = lastHeardPosition - transform.position;
        direction.y = 0f;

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
        Debug.Log("¡EYELESS DOG ATACANDO!");
    }

    private Vector3 Attacking()
    {
        Vector3 direction = lastHeardPosition - transform.position;
        direction.y = 0f;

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

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;

        if (player != null)
        {
            lastHeardPosition = player.position;
            alertTimer = memoryDuration;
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

        if (alertTimer > 0f && other.CompareTag("Player"))
        {
            Global.personajeMuerto = true;
            Debug.Log("Personaje asesinado por Eyeless Dog");
        }
    }
}