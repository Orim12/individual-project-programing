using UnityEngine;
using UnityEngine.InputSystem;

// Handles player movement and mouse-based aiming.
// Requires a Rigidbody (movement is done through it) and a PlayerInput.
// Needs an "Attack" action in the Player action map for firing to work.
public class PlayerMovement : MonoBehaviour
{
    public float PlayerSpeed = 5f;

    private PlayerInput playerInput;
    private PlayerShooting playerShooting;
    private InputAction attackAction;
    private Vector2 movement;
    private Rigidbody rb;
    private float speedBoostTimeRemaining;
    private float normalPlayerSpeed;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        playerInput = GetComponent<PlayerInput>();
        normalPlayerSpeed = PlayerSpeed;

        // Only our own action map is enabled, so other UI/player maps stay off.
        InputSystem.actions.Disable();
        playerInput.currentActionMap?.Enable();

        // Cache the Attack action so we can poll it later.
        if (playerInput != null && playerInput.actions != null)
        {
            attackAction = playerInput.actions.FindAction("Player/Attack", false);
        }
    }

    void FixedUpdate()
    {
        // Map the 2D input to the XZ plane (y is ignored, we do not jump).
        Vector3 move = new Vector3(movement.x, 0f, movement.y);

        // Move the Rigidbody instead of transform.position so physics stays in control.
        rb.MovePosition(
            rb.position + move * PlayerSpeed * Time.fixedDeltaTime
        );
    }

    void LateUpdate()
    {
        if (speedBoostTimeRemaining <= 0f)
        {
            return;
        }

        speedBoostTimeRemaining -= Time.deltaTime;

        if (speedBoostTimeRemaining <= 0f)
        {
            speedBoostTimeRemaining = 0f;
            PlayerSpeed = normalPlayerSpeed;
        }
    }

    public void ActivateSpeedBoost(float duration)
    {
        if (speedBoostTimeRemaining <= 0f)
        {
            normalPlayerSpeed = PlayerSpeed;
            PlayerSpeed = normalPlayerSpeed * 2f;
        }

        speedBoostTimeRemaining = duration;
    }

    void Update()
    {
        // Look at mouse
        LookAtMouse();

        // Hold to keep shooting
        UpdateShooting();
    }

    void UpdateShooting()
    {
        // Look the first time and cache it.
        if (playerShooting == null)
        {
            playerShooting = GetComponentInChildren<PlayerShooting>();
        }

        if (playerShooting == null)
        {
            Debug.LogWarning("PlayerShooting not found on player.", this);
            return;
        }

        // Polled every frame instead of driven by an OnAttack message: PlayerInput sends
        // that message once per press, so it cannot express "keep firing while held".
        playerShooting.IsShooting = attackAction != null && attackAction.IsPressed();
    }

    // Called by PlayerInput when the Move action reports a new value.
    void OnMove(InputValue value)
    {
        movement = value.Get<Vector2>();
    }

    // Rotates the player so it always faces the mouse cursor on the ground plane.
    void LookAtMouse()
    {
        Vector2 mousePosition = Mouse.current.position.ReadValue();

        Ray ray = Camera.main.ScreenPointToRay(mousePosition);

        // A flat plane at y = 0 to convert the mouse ray into a world position.
        Plane groundPlane = new Plane(Vector3.up, Vector3.zero);

        if (groundPlane.Raycast(ray, out float distance))
        {
            Vector3 mouseWorldPosition = ray.GetPoint(distance);

            // Direction to the cursor, flattened so the player does not tilt up or down.
            Vector3 direction = mouseWorldPosition - rb.position;
            direction.y = 0f;

            // Skip the rotation when the cursor is directly on top of us:
            // LookRotation needs a non-zero direction and would log an error.
            if (direction.sqrMagnitude > 0.001f)
            {
                rb.MoveRotation(Quaternion.LookRotation(direction));
            }
        }
    }
}


/* notes
    w=(0.00, 1.00)
    a=(-1.00, 0.00)
    s=(0.00, -1.00)
    d=(1.00, 0.00)
*/