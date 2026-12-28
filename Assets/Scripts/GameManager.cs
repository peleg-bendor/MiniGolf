using UnityEngine;
using System;
using UnityEngine.InputSystem;

public enum GameState { Menu, Playing, Paused, Won, Lost }

public class GameManager : MonoBehaviour
{
	[SerializeField] private BallController ball;
	[SerializeField] private Hole hole;
	[SerializeField] private CameraReset cameraReset;
	[SerializeField] private InputActionReference pause;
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
		pause.action.performed += OnPausePressed;
	}

	private void OnDisable()
	{
		ball.Shot -= OnShot;
		hole.BallIn -= OnBallIn;
		pause.action.performed -= OnPausePressed;
	}

	// Opens on the menu screen.
	private void Start()
	{
		SetState(GameState.Menu);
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

	// P pauses the game, and continues it if it's already paused.
	private void OnPausePressed(InputAction.CallbackContext context)
	{
		if(State == GameState.Playing)
		{
			SetState(GameState.Paused);
		}
		else if (State == GameState.Paused)
		{
			Play();
		}
	}

	// Used by the Play and Continue buttons, and by P.
	public void Play()
	{
		SetState(GameState.Playing);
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

	// Changes the state and announces it. The ball can only be shot while playing, and time stops while paused.
	private void SetState(GameState state)
	{
		State = state;
		ball.enabled = state == GameState.Playing;
		Time.timeScale = state == GameState.Paused ? 0f : 1f;
		StateChanged?.Invoke();
	}

}