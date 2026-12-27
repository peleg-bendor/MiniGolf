using UnityEngine;

// Shows the shot's power as a ring on the ground around the ball.
[RequireComponent(typeof(LineRenderer))]
public class PowerRing : MonoBehaviour
{
	private const int PointCount = 48;
	private const float GroundLift = 0.01f; // Stops flickering against the grass.

	[SerializeField] private BallController ball;
	[SerializeField] private float radius = 0.4f;
	[SerializeField] private Gradient color;

	private LineRenderer ring;
	private Collider ballCollider;

	// Places the points in a circle once.
	private void Awake()
	{
		ring = GetComponent<LineRenderer>();
		ballCollider = ball.GetComponent<Collider>();

		ring.positionCount = PointCount;
		for (int i = 0; i < PointCount; i++)
		{
			float angle = i * 2f * Mathf.PI / PointCount;
			ring.SetPosition(i, new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * radius);
		}
	}

	// Shows the ring only when releasing would shoot.
	private void LateUpdate()
	{
		ring.enabled = ball.IsShotReady;
		if (!ring.enabled)
		{
			return;
		}

		Bounds bounds = ballCollider.bounds;
		transform.position = new Vector3(bounds.center.x, bounds.min.y + GroundLift, bounds.center.z);

		Color powerColor = color.Evaluate(ball.Power);
		ring.startColor = powerColor;
		ring.endColor = powerColor;
	}
}