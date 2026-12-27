using UnityEngine;
using System;

//Announces that the ball went in.
public class Hole : MonoBehaviour
{
	public event Action BallIn;

	private void OnTriggerEnter(Collider other)
	{
		if(other.TryGetComponent(out BallController _))
		{
			BallIn?.Invoke();
		}
	}
}