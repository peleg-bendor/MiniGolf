using UnityEngine;
using System;

[RequireComponent(typeof(BallController))]

public class OutOfBounds : MonoBehaviour
{
	[Tooltip("The ball is out of bounds below this height.")]
	[SerializeField] private float minHeight = -10f;

	private Rigidbody rb;
	private BallController ball;

	public event Action BallReturned;

	private void Awake()
	{
		rb = GetComponent<Rigidbody>();
		ball = GetComponent<BallController>();
	}

	// Sends a fallen ball back to where it was shot from.
	private void FixedUpdate()
	{
		if(rb.position.y < minHeight)
		{
			ball.ReturnToShotPosition();
			BallReturned?.Invoke();
		}
	}
}