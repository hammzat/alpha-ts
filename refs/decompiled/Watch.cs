using System;
using UnityEngine;

public class Watch : MonoBehaviour
{
	[SerializeField]
	private Transform _hourHand;

	[SerializeField]
	private Transform _minuteHand;

	[SerializeField]
	private Transform _secondHand;

	[SerializeField]
	private AnimationCurve _curve;

	private TimeSpan m__E000;

	public void _E000(TimeSpan _E000)
	{
		this.m__E000 = _E000;
	}

	private void Update()
	{
		TimeSpan timeOfDay = (DateTime.Now - this.m__E000).TimeOfDay;
		double num = timeOfDay.TotalSeconds % 60.0;
		float time = (float)(num - (double)(int)num);
		_hourHand.localRotation = Quaternion.Euler(0f, 0f, (float)timeOfDay.TotalHours * 30f);
		_minuteHand.localRotation = Quaternion.Euler(0f, 0f, (float)timeOfDay.TotalMinutes % 60f * 6f);
		_secondHand.localRotation = Quaternion.Euler(0f, 0f, ((float)(int)num + _curve.Evaluate(time)) * 6f);
	}
}
