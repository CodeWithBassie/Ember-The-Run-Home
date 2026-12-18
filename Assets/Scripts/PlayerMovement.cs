using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // Johnny's movement settings
    public float forwardSpeed = 9f;
    public float laneDistance = 1.2f;
    public float laneChangeSpeed = 10f;

    // Jump settings
    public float jumpForce = 7f;
    public float gravity = -20f;

    // Roll settings
    public float rollDuration = 0.8f;

    [Header("Audio")]
    public AudioClip jumpSound;
    public AudioClip rollSound;

    // Components attached to Johnny
    private CharacterController controller;
    private Animator playerAnim;
    private AudioSource audioSource;

    // 0 = left lane, 1 = middle lane, 2 = right lane
    private int currentLane = 1;

    // Used to control jumping
    private float verticalVelocity;
    private bool canJump = true;

    // Used to control rolling
    private bool isRolling = false;
    private float rollTimer;

    // Remember Johnny's normal collider size
    private float originalHeight;
    private Vector3 originalCenter;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        playerAnim = GetComponentInChildren<Animator>();
        audioSource = GetComponent<AudioSource>();

        originalHeight = controller.height;
        originalCenter = controller.center;
    }

    void Update()
    {
        HandleLaneMovement();
        HandleJumpAndRoll();
        ApplyMovement();
        UpdateRoll();
    }

    void HandleLaneMovement()
    {
        if ((Input.GetKeyDown(KeyCode.LeftArrow) ||
             Input.GetKeyDown(KeyCode.A)) && currentLane > 0)
        {
            currentLane--;
        }

        if ((Input.GetKeyDown(KeyCode.RightArrow) ||
             Input.GetKeyDown(KeyCode.D)) && currentLane < 2)
        {
            currentLane++;
        }
    }

    private float jumpCooldown = 0.2f;
    private float lastJumpTime = -10f;

    void HandleJumpAndRoll()
    {
        if (controller.isGrounded && !isRolling && canJump && Time.time - lastJumpTime > jumpCooldown)
        {
            if (Input.GetKeyDown(KeyCode.UpArrow))
            {
                verticalVelocity = jumpForce;
                canJump = false;
                lastJumpTime = Time.time;
                playerAnim.SetTrigger("Jump");

                if (jumpSound != null)
                {
                    if (audioSource != null) audioSource.PlayOneShot(jumpSound);
                    else AudioSource.PlayClipAtPoint(jumpSound, transform.position);
                }
            }
            else if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
            {
                playerAnim.SetTrigger("Roll");
                StartRoll();

                if (rollSound != null)
                {
                    if (audioSource != null) audioSource.PlayOneShot(rollSound);
                    else AudioSource.PlayClipAtPoint(rollSound, transform.position);
                }
            }
        }
    }

    void ApplyMovement()
    {
        playerAnim.SetBool("isGrounded", controller.isGrounded);

        if (controller.isGrounded && verticalVelocity <= 0)
        {
            verticalVelocity = -2f;
            canJump = true;
        }

        verticalVelocity += gravity * Time.deltaTime;

        float targetX = (currentLane - 1) * laneDistance;
        float newX = Mathf.MoveTowards(transform.position.x, targetX, laneChangeSpeed * Time.deltaTime);
        float horizontalMovement = newX - transform.position.x;

        Vector3 movement = new Vector3(horizontalMovement, verticalVelocity * Time.deltaTime, forwardSpeed * Time.deltaTime);
        controller.Move(movement);
    }

    void StartRoll()
    {
        isRolling = true;
        rollTimer = rollDuration;

        float rollHeight = Mathf.Max(originalHeight * 0.5f, controller.radius * 2f);
        controller.height = rollHeight;
        controller.center = originalCenter - new Vector3(0f, (originalHeight - rollHeight) / 2f, 0f);
    }

    void UpdateRoll()
    {
        if (!isRolling) return;

        rollTimer -= Time.deltaTime;

        if (rollTimer <= 0f)
        {
            controller.height = originalHeight;
            controller.center = originalCenter;
            isRolling = false;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("JumpObstacle"))
        {
            if (verticalVelocity > 0 || transform.position.y > 0.5f)
            {
                Debug.Log("Cleared the log!");
                return;
            }
            else
            {
                Debug.Log("Hit the log! Need to jump.");
            }
        }
        else if (other.CompareTag("RollObstacle"))
        {
            if (isRolling)
            {
                Debug.Log("Smooth slide under the roots!");
                return;
            }
            else
            {
                Debug.Log("Hit the roots! Need to slide.");
            }
        }
        else if (other.CompareTag("BoulderObstacle"))
        {
            Debug.Log("Smashed into the boulder!");
        }
    }
}