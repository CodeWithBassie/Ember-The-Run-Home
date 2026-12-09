using UnityEngine;


public class PlayerMovement : MonoBehaviour
{
    // Johnny's movement settings
    public float forwardSpeed = 0f;
    public float laneDistance = 2.5f;
    public float laneChangeSpeed = 10f;
    
    // Jump settings
    public float jumpForce = 7f;
    public float gravity = -20f;

    // Roll settings
    public float rollDuration = 0.8f;

    // Components attached to Johnny
    private CharacterController controller;
    private Animator playerAnim;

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
        // Get Johnny's Character Controller and Animator
        controller = GetComponent<CharacterController>();
        playerAnim = GetComponentInChildren<Animator>();

        // Remember the original collider dimensions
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
        // Move one lane to the left
        if ((Input.GetKeyDown(KeyCode.LeftArrow) ||
             Input.GetKeyDown(KeyCode.A)) && currentLane > 0)
        {
            currentLane--;
        }

        // Move one lane to the right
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
        // Johnny can jump or roll only when on the ground
        if (controller.isGrounded && !isRolling && canJump && Time.time - lastJumpTime > jumpCooldown)
        {
            // Jump when Up arrow is pressed
            if (Input.GetKeyDown(KeyCode.UpArrow))
            {
                verticalVelocity = jumpForce;
                canJump = false;
                lastJumpTime = Time.time;
                playerAnim.SetTrigger("Jump");
            }
            // Roll when Down Arrow or S is pressed
            else if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
            {
                playerAnim.SetTrigger("Roll");
                StartRoll();
            }
        }
    }

    void ApplyMovement()
    {
        // Update the Animator's grounded state every frame
        playerAnim.SetBool("isGrounded", controller.isGrounded);

        // Keep Johnny close to the ground when he is not jumping
        if (controller.isGrounded && verticalVelocity <= 0)
        {
            verticalVelocity = -2f;
            canJump = true;
        }

        // Apply gravity
        verticalVelocity += gravity * Time.deltaTime;

        // Calculate which lane Johnny should move towards
        float targetX = (currentLane - 1) * laneDistance;

        // Move Johnny smoothly towards that lane
        float newX = Mathf.MoveTowards(transform.position.x, targetX, laneChangeSpeed * Time.deltaTime);

        // Calculate how far Johnny should move sideways
        float horizontalMovement = newX - transform.position.x;

        // Combine sideways, vertical and forward movement
        Vector3 movement = new Vector3(horizontalMovement, verticalVelocity * Time.deltaTime,forwardSpeed * Time.deltaTime);

        // Move Johnny while respecting collisions
        controller.Move(movement);
    }

    void StartRoll()
    {
        // Start the rolling timer
        isRolling = true;
        rollTimer = rollDuration;

        // Make Johnny's collider shorter while he rolls
        float rollHeight = Mathf.Max(
            originalHeight * 0.5f,
            controller.radius * 2f
        );

        controller.height = rollHeight;

        // Keep the bottom of the collider in the same position
        controller.center = originalCenter -
            new Vector3(0f, (originalHeight - rollHeight) / 2f, 0f);
    }

    void UpdateRoll()
    {
        // Do nothing if Johnny is not rolling
        if (!isRolling)
        {
            return;
        }

        // Count down the rolling time
        rollTimer -= Time.deltaTime;

        // Restore Johnny's normal collider when the roll finishes
        if (rollTimer <= 0f)
        {
            controller.height = originalHeight;
            controller.center = originalCenter;

            isRolling = false;
        }
    }
}
