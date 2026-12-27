using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
	[SerializeField] private GameManager gameManager;
	[SerializeField] private OutOfBounds outOfBounds;

	[SerializeField] private TMP_Text movesText;
	[SerializeField] private GameObject outOfBoundsMessage;
	[SerializeField] private GameObject endPanel;
	[SerializeField] private TMP_Text endMessage;

	[Tooltip("How long the message stays on screen, in seconds.")]
	[SerializeField] private float messageTime = 2f;

	private void OnEnable()
	{
		gameManager.MovesChanged += UpdateMoves;
		outOfBounds.BallReturned += ShowMessage;
		gameManager.StateChanged += UpdateEndPanel;
	}

	private void OnDisable()
	{
		gameManager.MovesChanged -= UpdateMoves;
		outOfBounds.BallReturned -= ShowMessage;
		gameManager.StateChanged -= UpdateEndPanel;
	}

	private void Start()
	{
		UpdateMoves();
	}

	private void UpdateMoves()
	{
		movesText.text = $"Moves: {gameManager.Moves}/{gameManager.MoveLimit}";
	}

	// Shows the end panel after a win or a loss, and hides it on retry.
	private void UpdateEndPanel()
	{
		bool hasEnded = gameManager.State != GameState.Playing;
		endPanel.SetActive(hasEnded);
		if(hasEnded)
		{
			endMessage.text = gameManager.State == GameState.Won ? "You win! HURRAH!" : "Out of moves, bummer...";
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