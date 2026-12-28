using UnityEngine;

// Plays the game's sounds. It only listens, so no other script knows about it.
public class AudioManager : MonoBehaviour
{
	[SerializeField] private BallController ball;
	[SerializeField] private OutOfBounds outOfBounds;
	[SerializeField] private GameManager gameManager;
	[SerializeField] private BallHit ballHit;

	[SerializeField] private AudioSource sfx;

	[Header("One of these is picked at random each time")]
	[SerializeField] private AudioClip[] whoosh;
	[SerializeField] private AudioClip[] whomp;
	[SerializeField] private AudioClip[] yess;
	[SerializeField] private AudioClip[] nop;
	[SerializeField] private AudioClip[] tok;

	[Tooltip("Wall hits this strong or stronger play at full volume.")]
	[SerializeField] private float loudestHit = 10f;

	private void OnEnable()
	{
		ball.Shot += OnShot;
		outOfBounds.BallReturned += OnBallReturned;
		gameManager.StateChanged += OnStateChanged;
		ballHit.Hit += OnHit;
	}

	private void OnDisable()
	{
		ball.Shot -= OnShot;
		outOfBounds.BallReturned -= OnBallReturned;
		gameManager.StateChanged -= OnStateChanged;
		ballHit.Hit -= OnHit;
	}

	// Stronger shots are louder.
	private void OnShot()
	{
		Play(whoosh, ball.Power);
	}

	private void OnBallReturned()
	{
		Play(whomp);
	}

	// Only winning and losing make a sound.
	private void OnStateChanged()
	{
		if(gameManager.State == GameState.Won)
		{
			Play(yess);
		}
		else if(gameManager.State == GameState.Lost)
		{
			Play(nop);
		}
	}

	// Stronger hits are louder.
	private void OnHit(float strength)
	{
		Play(tok, Mathf.Clamp01(strength / loudestHit));
	}
	
	// Plays a random clip, or warns if there are none.
	private void Play(AudioClip[] clips, float volume = 1f)
	{
		if(clips.Length == 0)
		{
			Debug.LogWarning("A sound has no clips.", this);
			return;
		}

		// The last clip played waits at index 0, so it's never picked twice in a row.
		int pick = Random.Range(Mathf.Min(1, clips.Length - 1), clips.Length);
		(clips[0], clips[pick]) = (clips[pick], clips[0]);

		sfx.PlayOneShot(clips[0], volume);
	}
}