using UnityEngine;
using System;

// Announces when the ball hits a wall, and how hard.
[RequireComponent(typeof(Rigidbody))]
public class BallHit : MonoBehaviour
{
	[Tooltip("Hits weaker than this are ignored, in metres per second.")]
	[SerializeField] private float minStrength = 1f;

	private Rigidbody rb;

	// Sends the hit's strength.
	public event Action<float> Hit;

	private void Awake()
	{
		rb = GetComponent<Rigidbody>();
	}

	private void OnCollisionEnter(Collision collision)
	{
		// The ground pushes the ball up, and a wall pushes it sideways.
		bool isWall = Mathf.Abs(collision.GetContact(0).normal.y) < 0.5f;
		float strength = collision.impulse.magnitude / rb.mass;

		if(isWall && strength >= minStrength)
		{
			Hit?.Invoke(strength);
		}
	}
}