using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
	[SerializeField] private GameManager gameManager;
	[SerializeField] private OutOfBounds outOfBounds;

	[SerializeField] private GameObject hud;
	[SerializeField] private GameObject menuPanel;
	[SerializeField] private GameObject pausePanel;
	[SerializeField] private GameObject endPanel;
	[SerializeField] private GameObject settingsPanel;

	[SerializeField] private TMP_Text movesText;
	[SerializeField] private GameObject outOfBoundsMessage;
	[SerializeField] private TMP_Text endMessage;

	[Tooltip("How long the message stays on screen, in seconds.")]
	[SerializeField] private float messageTime = 2f;

	private void OnEnable()
	{
		gameManager.MovesChanged += UpdateMoves;
		outOfBounds.BallReturned += ShowMessage;
		gameManager.StateChanged += UpdateScreens;
		gameManager.MovesChanged += HideMessage;
	}

	private void OnDisable()
	{
		gameManager.MovesChanged -= UpdateMoves;
		outOfBounds.BallReturned -= ShowMessage;
		gameManager.StateChanged -= UpdateScreens;
		gameManager.MovesChanged -= HideMessage;
	}

	private void Start()
	{
		UpdateMoves();
	}

	private void UpdateMoves()
	{
		movesText.text = $"Moves: {gameManager.Moves}/{gameManager.MoveLimit}";
	}

	// Shows the screen that matches the game's state.
	private void UpdateScreens()
	{
		GameState state = gameManager.State;
		bool hasEnded = state == GameState.Won || state == GameState.Lost;

		hud.SetActive(state != GameState.Menu);
		menuPanel.SetActive(state == GameState.Menu);
		pausePanel.SetActive(state == GameState.Paused);
		endPanel.SetActive(hasEnded);
		settingsPanel.SetActive(false);
		
		if(hasEnded)
		{
			endMessage.text = state == GameState.Won ? "You win! HURRAH!" : "Out of moves, bummer...";
			HideMessage();
		}
	}

	// Shows the message. If it's already showing, its time starts over.
	private void ShowMessage()
	{
		outOfBoundsMessage.SetActive(true);
		CancelInvoke(nameof(HideMessage));
		Invoke(nameof(HideMessage), messageTime);
	}

	private void HideMessage()
	{
		outOfBoundsMessage.SetActive(false);
	}
}