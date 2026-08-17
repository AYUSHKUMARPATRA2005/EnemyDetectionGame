using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CharacterController))]
public class EnemyAI : MonoBehaviour
{
    [Header("Player")]
    public Transform player;

    [Header("Detection")]
    public float detectionRange = 15f;
    public float stopDistance = 6f;

    [Header("Movement")]
    public float moveSpeed = 3f;
    public float rotationSpeed = 5f;

    [Header("Gravity")]
    public float gravity = -9.81f;
    private Vector3 velocity;

    [Header("Obstacle Avoidance")]
    public float rayDistance = 2f;
    public float avoidForce = 3f;

    [Header("Fireball")]
    public GameObject fireballPrefab;
    public Transform firePoint;
    public float fireballSpeed = 12f;
    public float fireRate = 2f;

    private CharacterController controller;
    private float fireTimer;

    // Health
    [Header("Health")]
    public float maxHealth = 100f;
    private float currentHealth;
    public Image healthBar;
    public float bulletDamage = 20f;

    // Hit Reaction
    [Header("Hit Reaction")]
    public float knockbackForce = 2f;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        currentHealth = maxHealth;

        if (healthBar != null)
            healthBar.fillAmount = 1f;
    }

    void Update()
    {
        if (player == null) return;

        HandleGravity();

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= detectionRange)
        {
            RotateToPlayer();

            if (distance > stopDistance)
            {
                FollowPlayer();
            }
            else
            {
                AttackPlayer();
            }
        }
    }

    void HandleGravity()
    {
        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    void RotateToPlayer()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0;

        if (direction != Vector3.zero)
        {
            Quaternion rot = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, rot, rotationSpeed * Time.deltaTime);
        }
    }

    void FollowPlayer()
    {
        Vector3 moveDir = transform.forward;

        RaycastHit hit;

        if (Physics.Raycast(transform.position, transform.forward, out hit, rayDistance))
        {
            moveDir += transform.right * avoidForce;
        }

        controller.Move(moveDir.normalized * moveSpeed * Time.deltaTime);
    }

    void AttackPlayer()
    {
        fireTimer += Time.deltaTime;

        if (fireTimer >= fireRate)
        {
            fireTimer = 0f;

            GameObject fireball = Instantiate(fireballPrefab, firePoint.position, firePoint.rotation);

            Rigidbody rb = fireball.GetComponent<Rigidbody>();

            if (rb != null)
            {
                Vector3 dir = player.position - firePoint.position;
                dir.y = 0f; // prevents weird shooting angles

                rb.linearVelocity = dir.normalized * fireballSpeed;
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("PlayerBullet"))
        {
            TakeDamage(bulletDamage);
            Destroy(other.gameObject);
        }
    }

    void TakeDamage(float damage)
    {
        currentHealth -= damage;

        if (healthBar != null)
            healthBar.fillAmount = currentHealth / maxHealth;

        // Knockback
        Vector3 knockDir = (transform.position - player.position).normalized;
        controller.Move(knockDir * knockbackForce * Time.deltaTime);

        if (currentHealth <= 0)
        {
            Destroy(gameObject);
        }
    }
}