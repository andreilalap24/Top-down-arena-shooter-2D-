using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float walkSpeed = 2.5f;
    public float gravity = -20f;

    [Header("Jump")]
    public float jumpHeight = 1.3f;     // taas ng talon (metro)
    public float jumpCooldown = 0.25f;  // pagitan ng dalawang talon
    public float coyoteTime = 0.1f;     // palugit pagkatapos umalis sa gilid
    public float jumpBuffer = 0.12f;    // tinatanggap ang pindot na medyo maaga

    [Tooltip("Dagdag na pag-ikot (degrees) habang nagfi-fire")]
    public float aimOffset = 55f;

    [Tooltip("Hindi iikot ang player kapag mas malapit dito ang cursor")]
    public float minAimDistance = 1.5f;

    public Vector3 AimDirection { get; private set; }

    // True kapag nasa ere ang player (ginagamit para makaiwas sa atake ng boss)
    public bool IsAirborne { get; private set; }

    CharacterController controller;
    Animator animator;
    Camera cam;
    float verticalVelocity;
    float groundY;
    float lastGroundedTime = -100f;
    float lastJumpPressed = -100f;
    float lastJumpTime = -100f;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        cam = Camera.main;
        AimDirection = Vector3.forward;
        groundY = transform.position.y;
    }

    void Update()
    {
        // hindi gagalaw habang nakahinto ang laro (upgrade menu, game over)
        if (Time.timeScale == 0f) return;

        Aim();
        Move();
    }

    void Move()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        Vector3 move = new Vector3(h, 0, v).normalized;
        bool moving = move.sqrMagnitude > 0.01f;

        bool walking = moving && Input.GetMouseButton(0);
        float speed = walking ? walkSpeed : moveSpeed;

        // ---- GROUND CHECK ----
        if (controller.isGrounded)
        {
            lastGroundedTime = Time.time;
            groundY = transform.position.y;
            if (verticalVelocity < 0f) verticalVelocity = -2f;
        }

        // ---- JUMP ----
        if (Input.GetKeyDown(KeyCode.Space))
            lastJumpPressed = Time.time;

        bool canJump = Time.time - lastGroundedTime <= coyoteTime &&
                       Time.time - lastJumpTime >= jumpCooldown;

        if (canJump && Time.time - lastJumpPressed <= jumpBuffer)
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            lastJumpTime = Time.time;
            lastGroundedTime = -100f;   // para hindi doble talon
            lastJumpPressed = -100f;
            animator.SetTrigger("Jump");
            AudioManager.Jump();
        }

        verticalVelocity += gravity * Time.deltaTime;

        Vector3 velocity = move * speed;
        velocity.y = verticalVelocity;
        controller.Move(velocity * Time.deltaTime);

        IsAirborne = !controller.isGrounded && (transform.position.y - groundY) > 0.3f;

        // ---- ANIMATOR ----
        Vector3 local = transform.InverseTransformDirection(move);

        animator.SetFloat("Speed", move.magnitude);
        animator.SetBool("IsWalking", walking);
        animator.SetFloat("MoveX", local.x, 0.1f, Time.deltaTime);
        animator.SetFloat("MoveZ", local.z, 0.1f, Time.deltaTime);
    }

    void Aim()
    {
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        // nakapirming taas ng lupa, para hindi lumilihis ang puntirya kapag tumatalon
        Plane ground = new Plane(Vector3.up, new Vector3(0, groundY, 0));

        if (ground.Raycast(ray, out float dist))
        {
            Vector3 point = ray.GetPoint(dist);
            Vector3 dir = point - transform.position;
            dir.y = 0;

            if (dir.sqrMagnitude < minAimDistance * minAimDistance)
                return;

            AimDirection = dir.normalized;

            float offset = Input.GetMouseButton(0) ? aimOffset : 0f;
            transform.rotation = Quaternion.LookRotation(AimDirection) * Quaternion.Euler(0f, offset, 0f);
        }
    }
}