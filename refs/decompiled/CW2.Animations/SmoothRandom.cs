using System;
using UnityEngine;

namespace CW2.Animations;

[Serializable]
public class SmoothRandom
{
	[Range(0f, 5f)]
	public float Amlitude = 0.1f;

	[_E170(0f, 1f, -1f)]
	public Vector2 MinMaxDelay = new Vector2(0.3f, 0.6f);

	[Range(0f, 2f)]
	public float Hardness = 0.1f;

	private float _countDown;

	private float _currentVal;

	private float _increase;

	public float _E000(float _E000)
	{
		_countDown -= _E000;
		if (_countDown < 0f)
		{
			float num = (_countDown = UnityEngine.Random.Range(MinMaxDelay.x, MinMaxDelay.y));
			float num2 = (UnityEngine.Random.Range(0f - Amlitude, Amlitude) - _currentVal) / num;
			_increase += (num2 - _increase) * Hardness;
		}
		_currentVal += _increase * _E000;
		return _currentVal;
	}
}
