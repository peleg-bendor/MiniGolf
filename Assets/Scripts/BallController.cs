using UnityEngine;
using UnityEngine.InputSystem;

// Runs before the camera's input controller, so Look is already off when the camera reads it.
[DefaultExecutionOrder(-1)]

[RequireComponent(typeof(Rigidbody))]

public class BallController : MonoBehaviour
{
	[SerializeField] private InputActionReference look;
	[SerializeField] private InputActionReference aimPress;
	[SerializeField] private InputActionReference aimPosition;
	[SerializeField] private Camera viewCamera;

	[Tooltip("Height of the aiming line above the ball, as a fraction of the screen height.")]
    [SerializeField, Range(0f, 0.2f)] private float lineAboveBall = 0.06f;

	[Tooltip("Drag length that gives full power, as a fraction of the screen height.")]
	[SerializeField, Range(0.1f, 0.5f)] private float fullPowerDrag = 0.3f;

	[Tooltip("Releasing below this power cancels the shot.")]
	[SerializeField, Range(0f, 0.5f)] private float cancelPower = 0.1f;

	[Tooltip("Ball speed at full power, in metres per second.")]
	[SerializeField] private float maxSpeed = 20f;

	[Tooltip("Upward angle at full power, in degrees. Weaker shots lift less.")]
	[SerializeField, Range(0f, 20f)] private float launchAngle = 10f;

    private Rigidbody rb;
    private bool isAiming;
    private Vector2 dragStart;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        Vector2 mouse = aimPosition.action.ReadValue<Vector2>();

        if (aimPress.action.WasPressedThisFrame() && IsBelowLine(mouse))
        {
            look.action.Disable();
            isAiming = rb.IsSleeping();
            dragStart = mouse;
        }

        if (aimPress.action.WasReleasedThisFrame())
        {
			if(isAiming)
			{
				Shoot(dragStart - mouse);
			}

            isAiming = false;
            look.action.Enable();
        }
    }

	private void Shoot(Vector2 pull)
	{
		float power = Mathf.Clamp01(pull.magnitude / (Screen.height * fullPowerDrag));
		if (power < cancelPower)
		{
			return;
		}

		Vector3 direction = GroundDirection(pull);
		Vector3 launch = Vector3.RotateTowards(direction, Vector3.up, launchAngle * power * Mathf.Deg2Rad, 0f);
		rb.AddForce(launch * (power * maxSpeed * rb.mass), ForceMode.Impulse);
	}

	// The low camera makes depth look squashed, so we aim at a ground point that lines up with the pull on screen.
	private Vector3 GroundDirection(Vector2 pull)
	{
		Vector3 ball = rb.position;
		Vector3 screenPoint = viewCamera.WorldToScreenPoint(ball) + (Vector3)pull.normalized * 10f;
		Ray ray = viewCamera.ScreenPointToRay(screenPoint);
		new Plane(Vector3.up, ball).Raycast(ray, out float distance);
		return (ray.GetPoint(distance) - ball).normalized;
	}

    private bool IsBelowLine(Vector2 mouse)
    {
        float ballY = viewCamera.WorldToScreenPoint(rb.position).y;
        return mouse.y < ballY + Screen.height * lineAboveBall;
    }
}