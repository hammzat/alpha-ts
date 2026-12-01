using System;

[Serializable]
public class BallisticPreset
{
	public float[] values = new float[6];

	public float this[int i]
	{
		get
		{
			return values[i];
		}
		set
		{
			values[i] = value;
		}
	}
}
