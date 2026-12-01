using System;

[Serializable]
[Obsolete]
public class Speed
{
	public float Forward;

	public float Side;

	public float Backward;

	public Speed(float _E000, float _E001, float _E002)
	{
		Forward = _E000;
		Side = _E001;
		Backward = _E002;
	}

	public static Speed operator *(Speed speed, float multiplier)
	{
		return new Speed(speed.Forward * multiplier, speed.Side * multiplier, speed.Backward * multiplier);
	}
}
