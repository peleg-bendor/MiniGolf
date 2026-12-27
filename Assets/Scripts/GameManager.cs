using UnityEngine;
using System;

public class GameManager : MonoBehaviour
{
	[SerializeField] private BallController ball;

	public int Moves { get; private set; }

	public event Action MovesChanged;

	private void OnEnable()
	{
		ball.Shot += OnShot;
	}

	private void OnDisable()
	{
		ball.Shot -= OnShot;
	}

	// Counts the shot and announces the new total.
	private void OnShot()
	{
		Moves++;
		MovesChanged?.Invoke();
	}

}