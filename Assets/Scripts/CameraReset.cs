using UnityEngine;
using Unity.Cinemachine;
using System.Collections;

// Puts the camera back at its starting angle, right behind the ball.
[RequireComponent(typeof(CinemachineCamera))]
[RequireComponent(typeof(CinemachineOrbitalFollow))]
public class CameraReset : MonoBehaviour
{
	private CinemachineCamera cam;
	private CinemachineOrbitalFollow orbit;
	private float startAngle;

	private void Awake()
	{
		cam = GetComponent<CinemachineCamera>();
		orbit = GetComponent<CinemachineOrbitalFollow>();
		startAngle = orbit.HorizontalAxis.Value;
	}

	public void ReturnToStart()
	{
		StartCoroutine(ReturnAfterBall());
	}

	// The ball only appears in its new place after the next physics step, so the camera waits for it.
	private IEnumerator ReturnAfterBall()
	{
		yield return new WaitForFixedUpdate();
		orbit.HorizontalAxis.Value = startAngle;
		cam.CancelDamping();
	}
}