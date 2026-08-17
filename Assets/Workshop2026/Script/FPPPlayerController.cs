using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(CharacterController))]
public class FPPPlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 5f;
    public float sprintSpeed = 9f;
    public float jumpHeight = 1.5f;
    public float gravity = -9.81f;

    [Header("Mouse Look")]
    public float mouseSensitivity = 100f;
    public Transform playerCamera;

    [Header("Firing")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float bulletSpeed = 20f;

    [Header("Fire Audio")]
    public AudioSource fireAudioSource;
    public AudioClip fireSound;

    [Header("Footstep Audio")]
    public AudioSource footstepAudioSource;
    public AudioClip walkSound;
    public AudioClip runSound;

    [Header("Health")]
    public float maxHealth = 100f;
    private float currentHealth;
    public Image healthBar;
    public float enemyBulletDamage = 20f;

    [Header("Health Regeneration")]
    public float regenDelay = 3f;
    public float regenSpeed = 10f;
    private float lastHitTime;

    [Header("Game Over Scene")]
    public string gameOverScene;

    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        currentHealth = maxHealth;

        if (healthBar != null)
            healthBar.fillAmount = 1f;
    }

    void Update()
    {
        Look();
        Move();
        Fire();
        HandleFootsteps();
        RegenerateHealth();
    }

    // -------------------------
    // UNIVERSAL INPUT FUNCTIONS
    // -------------------------

    float GetHorizontal()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null)
        {
            float value = 0;
            if (Keyboard.current.aKey.isPressed) value -= 1;
            if (Keyboard.current.dKey.isPressed) value += 1;
            return value;
        }
#endif
        return Input.GetAxis("Horizontal");
    }

    float GetVertical()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null)
        {
            float value = 0;
            if (Keyboard.current.sKey.isPressed) value -= 1;
            if (Keyboard.current.wKey.isPressed) value += 1;
            return value;
        }
#endif
        return Input.GetAxis("Vertical");
    }

    float GetMouseX()
    {
#if ENABLE_INPUT_SYSTEM
        if (Mouse.current != null)
            return Mouse.current.delta.ReadValue().x * 0.1f;
#endif
        return Input.GetAxis("Mouse X");
    }

    bool GetJump()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null)
            return Keyboard.current.spaceKey.wasPressedThisFrame;
#endif
        return Input.GetKeyDown(KeyCode.Space);
    }

    bool GetSprint()
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null)
            return Keyboard.current.leftShiftKey.isPressed;
#endif
        return Input.GetKey(KeyCode.LeftShift);
    }

    bool GetFire()
    {
#if ENABLE_INPUT_SYSTEM
        if (Mouse.current != null)
            return Mouse.current.leftButton.wasPressedThisFrame;
#endif
        return Input.GetMouseButtonDown(0);
    }

    // -------------------------

    void Look()
    {
        float mouseX = GetMouseX() * mouseSensitivity * Time.deltaTime;
        transform.Rotate(Vector3.up * mouseX);
    }

    void Move()
    {
        isGrounded = controller.isGrounded;

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        float x = GetHorizontal();
        float z = GetVertical();

        float speed = GetSprint() ? sprintSpeed : walkSpeed;

        Vector3 move = transform.right * x + transform.forward * z;
        controller.Move(move * speed * Time.deltaTime);

        if (GetJump() && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    void Fire()
    {
        if (GetFire())
        {
            GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

            Rigidbody rb = bullet.GetComponent<Rigidbody>();

            if (rb != null)
            {
                rb.AddForce(transform.forward * bulletSpeed, ForceMode.Impulse);
            }

            if (fireAudioSource != null && fireSound != null)
            {
                fireAudioSource.PlayOneShot(fireSound);
            }
        }
    }

    void HandleFootsteps()
    {
        float x = GetHorizontal();
        float z = GetVertical();

        bool isMoving = x != 0 || z != 0;
        bool isRunning = GetSprint();

        if (isMoving && controller.isGrounded)
        {
            if (!footstepAudioSource.isPlaying)
            {
                footstepAudioSource.clip = isRunning ? runSound : walkSound;
                footstepAudioSource.loop = true;
                footstepAudioSource.Play();
            }
        }
        else
        {
            footstepAudioSource.Stop();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("EnemyBullet"))
        {
            TakeDamage(enemyBulletDamage);
            Destroy(other.gameObject);
        }
    }

    void TakeDamage(float damage)
    {
        currentHealth -= damage;

        lastHitTime = Time.time;

        if (healthBar != null)
            healthBar.fillAmount = currentHealth / maxHealth;

        if (currentHealth <= 0)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            SceneManager.LoadScene(gameOverScene);
        }
    }

    void RegenerateHealth()
    {
        if (Time.time > lastHitTime + regenDelay && currentHealth < maxHealth)
        {
            currentHealth += regenSpeed * Time.deltaTime;
            currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

            if (healthBar != null)
                healthBar.fillAmount = currentHealth / maxHealth;
        }
    }

    void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}