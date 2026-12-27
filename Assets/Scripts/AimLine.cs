using UnityEngine;

// Shows the shot's direction as a fixed-length line on the ground.
[RequireComponent(typeof(LineRenderer))]
public class AimLine : MonoBehaviour
{
	private const float GroundLift = 0.01f; // Stops flickering against the grass.

	[SerializeField] private BallController ball;

	[Tooltip("Distance from the ball's centre. Match the Power Ring's radius.")]
	[SerializeField] private float startDistance = 0.4f;
	[SerializeField] private float length = 2f;

	private LineRenderer line;
	private Collider ballCollider;

	private void Awake()
	{
		line = GetComponent<LineRenderer>();
		ballCollider = ball.GetComponent<Collider>();
	}

	// Shows the line only when releasing would shoot.
	private void LateUpdate()
	{
		line.enabled = ball.IsShotReady;
		if (!line.enabled)
		{
			return;
		}

		Bounds bounds = ballCollider.bounds;
		Vector3 ground = new Vector3(bounds.center.x, bounds.min.y + GroundLift, bounds.center.z);

		Vector3 start = ground + ball.Direction * startDistance;
		line.SetPosition(0, start);
		line.SetPosition(1, start + ball.Direction * length);
	}
}