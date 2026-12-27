using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
	[SerializeField] private GameManager gameManager;
	[SerializeField] private OutOfBounds outOfBounds;

	[SerializeField] private TMP_Text movesText;
	[SerializeField] private GameObject message;

	[Tooltip("How long the message stays on screen, in seconds.")]
	[SerializeField] private float messageTime = 2f;

	private void OnEnable()
	{
		gameManager.MovesChanged += UpdateMoves;
		outOfBounds.BallReturned += ShowMessage;
	}

	private void OnDisable()
	{
		gameManager.MovesChanged -= UpdateMoves;
		outOfBounds.BallReturned -= ShowMessage;
	}

	private void Start()
	{
		UpdateMoves();
	}

	private void UpdateMoves()
	{
		movesText.text = $"Moves: {gameManager.Moves}";
	}

	// Shows the message. If it's already showing, its time starts over.
	private void ShowMessage()
	{
		message.SetActive(true);
		CancelInvoke(nameof(HideMessage));
		Invoke(nameof(HideMessage), messageTime);
	}

	private void HideMessage()
	{
		message.SetActive(false);
	}
}