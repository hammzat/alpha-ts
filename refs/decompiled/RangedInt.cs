using System;
using UnityEngine;

[Serializable]
public class RangedInt
{
	[SerializeField]
	private int min = 1;

	[SerializeField]
	private int max = 10;

	public int Min => min;

	public int Max => max;

	public RangedInt(int _E000, int _E001)
	{
		min = _E000;
		max = _E001;
	}

	public int _E000()
	{
		return UnityEngine.Random.Range(min, max);
	}

	public int _E001(int _E000)
	{
		return Mathf.Clamp(_E000, min, max);
	}
}
