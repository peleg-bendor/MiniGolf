using UnityEngine;
using UnityEngine.InputSystem;
using System;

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


	[Tooltip("The ball is stopped once it stays slower than this, in metres per second. Too high and it can stop on a slope.")]
	[SerializeField, Range(0.05f, 0.35f)] private float stopSpeed = 0.2f;

	[Tooltip("How long the ball must stay that slow before it is stopped, in seconds.")]
	[SerializeField, Range(0.3f, 1f)] private float stopDelay = 0.3f;

    private Rigidbody rb;
    private bool isAiming;
    private Vector2 dragStart;
	private Vector3 shotPosition;
	private Vector3 startPosition;
	private float slowTime;

	public float Power { get; private set; }
	public Vector3 Direction { get; private set; }
	public bool IsShotReady => isAiming && Power >= cancelPower;
	public bool IsAtRest => rb.IsSleeping();

	public event Action Shot;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
		startPosition = rb.position;
		shotPosition = startPosition;
    }

	// Shooting and looking around are only possible while this script is enabled.
	private void OnEnable()
	{
		look.action.Enable();
	}

	private void OnDisable()
	{
		isAiming = false;
		look.action.Disable();
	}

	// Reads the mouse: press starts aiming, dragging updates the aim, release shoots.
	private void Update()
    {
        Vector2 mouse = aimPosition.action.ReadValue<Vector2>();

        if (aimPress.action.WasPressedThisFrame() && IsBelowLine(mouse))
        {
            look.action.Disable();
            isAiming = IsAtRest;
            dragStart = mouse;
        }

		if(isAiming)
		{
			UpdateAim(dragStart - mouse);
		}

        if (aimPress.action.WasReleasedThisFrame())
        {
			if(IsShotReady)
			{
				Shoot();
			}

            isAiming = false;
            look.action.Enable();
        }
    }

	// Stops a ball that has been slow for a while. A ball turning around on a slope or in the air speeds up again too soon to count.
	private void FixedUpdate()
	{
		bool isSlow = !IsAtRest && rb.linearVelocity.magnitude < stopSpeed;
		slowTime = isSlow ? slowTime + Time.fixedDeltaTime : 0f;

		if(slowTime >= stopDelay)
		{
			rb.Sleep();
			slowTime = 0f;
		}
	}

	// Pushes the ball. More power means faster and slightly higher.
	private void Shoot()
	{
		shotPosition = rb.position;
		Vector3 launch = Vector3.RotateTowards(Direction, Vector3.up, launchAngle * Power * Mathf.Deg2Rad, 0f);
		rb.AddForce(launch * (Power * maxSpeed * rb.mass), ForceMode.Impulse);
		rb.WakeUp();

		Shot?.Invoke();
	}

	// Turns the drag into power (0 to 1) and a direction on the ground.
	private void UpdateAim(Vector2 pull)
	{
		// Dragging up would shoot backwards, so it gives no power.
		Power = pull.y < 0f ? 0f : Mathf.Clamp01(pull.magnitude / (Screen.height * fullPowerDrag));
		Direction = GroundDirection(pull);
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

	// True when the mouse is low enough on the screen to shoot instead of look around.
    private bool IsBelowLine(Vector2 mouse)
    {
        float ballY = viewCamera.WorldToScreenPoint(rb.position).y;
        return mouse.y < ballY + Screen.height * lineAboveBall;
    }

	public void ReturnToShotPosition()
	{
		rb.position = shotPosition;
		rb.linearVelocity = Vector3.zero;
		rb.angularVelocity = Vector3.zero;
		rb.WakeUp();
	}

	public void ReturnToStart()
	{
		shotPosition = startPosition;
		ReturnToShotPosition();
	}
}