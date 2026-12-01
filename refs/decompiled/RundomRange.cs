using System;

[Serializable]
public class RundomRange
{
	public float Min;

	public float Range;

	private bool _random;

	public float Value => (!_random) ? Min : (Min + _E5B0._E008() * Range);

	public void _E000()
	{
		_random = Range > float.Epsilon;
	}
}
