using UnityEngine;
using System;

public enum GameState { Playing, Won, Lost }

public class GameManager : MonoBehaviour
{
	[SerializeField] private BallController ball;
	[SerializeField] private Hole hole;
	[SerializeField] private CameraReset cameraReset;
	[SerializeField] private int moveLimit = 6;

	public int Moves { get; private set; }
	public int MoveLimit => moveLimit;
	public GameState State { get; private set; }

	public event Action MovesChanged;
	public event Action StateChanged;

	private void OnEnable()
	{
		ball.Shot += OnShot;
		hole.BallIn += OnBallIn;
	}

	private void OnDisable()
	{
		ball.Shot -= OnShot;
		hole.BallIn -= OnBallIn;
	}

	// Loses once the last shot has stopped.
	private void FixedUpdate()
	{
		if(State == GameState.Playing && Moves >= moveLimit && ball.IsAtRest)
		{
			SetState(GameState.Lost);
		}
	}

	// Counts the shot and announces the new total.
	private void OnShot()
	{
		Moves++;
		MovesChanged?.Invoke();
	}

	private void OnBallIn()
	{
		if(State == GameState.Playing)
		{
			SetState(GameState.Won);
		}
	}

	// Starts the hole over without reloading the scene.
	public void Retry()
	{
		ball.ReturnToStart();
		cameraReset.ReturnToStart();
		Moves = 0;
		MovesChanged?.Invoke();
		SetState(GameState.Playing);
	}

	// Changes the state and announces it. The ball can only be shot while playing.
	private void SetState(GameState state)
	{
		State = state;
		ball.enabled = state == GameState.Playing;
		StateChanged?.Invoke();
	}

}