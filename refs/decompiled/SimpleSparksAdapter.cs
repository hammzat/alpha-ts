using System;
using UnityEngine;

public class SimpleSparksAdapter : Emitter
{
	[Serializable]
	public class CurveValue
	{
		public AnimationCurve Curve = AnimationCurve.Linear(0f, 1f, 1f, 1f);

		public float Value = 1f;

		public float[] Values = new float[128];

		public void _E000()
		{
			for (int i = 0; i < 128; i++)
			{
				Values[i] = Curve.Evaluate((float)i * (1f / 128f)) * Value;
			}
		}

		public void _E001(Func<float, float> _E000)
		{
			for (int i = 0; i < 128; i++)
			{
				Values[i] = _E000(Curve.Evaluate((float)i * (1f / 128f)) * Value);
			}
		}
	}

	[Serializable]
	public class ByteCurveValue
	{
		public AnimationCurve Curve = AnimationCurve.Linear(0f, 1f, 1f, 1f);

		public byte Value = byte.MaxValue;

		public byte[] Values = new byte[128];

		public void _E000()
		{
			for (int i = 0; i < 128; i++)
			{
				Values[i] = (byte)(Curve.Evaluate((float)i * (1f / 128f)) * (float)(int)Value);
			}
		}

		public void _E001(Func<float, float> _E000)
		{
			for (int i = 0; i < 128; i++)
			{
				Values[i] = (byte)_E000(Curve.Evaluate((float)i * (1f / 128f)) * (float)(int)Value);
			}
		}
	}

	private const int m__E000 = 128;

	private const float _E001 = 1f / 128f;

	public SimpleSparksRenderer SimpleSparksObject;

	[_E171("Curve 240;Value 60", true)]
	public CurveValue LifetimeCurve;

	[_E171("Curve 240;Value 60", true)]
	public CurveValue SpeedCurve;

	[_E171("Curve 240;Value 60", true)]
	public CurveValue GravityCurve;

	[_E171("Curve 240;Value 60", true)]
	public CurveValue DragCurve;

	[_E171("Curve 240;Value 120 S 0 255", true)]
	public ByteCurveValue EmissionCurve;

	[_E171("Curve 240;Value 120 S 0 255", true)]
	public ByteCurveValue SizeCurve;

	[_E171("Curve 240;Value 120 S 0 255", true)]
	public ByteCurveValue TurbulenceAmplitudeCurve;

	[_E171("Curve 240;Value 120 S 0 255", true)]
	public ByteCurveValue TurbulenceFrequencyCurve;

	public float EmissionTimeShift;

	private void Awake()
	{
		if (SimpleSparksObject == null)
		{
			SimpleSparksObject = GetComponent<SimpleSparksRenderer>();
		}
	}

	private void OnValidate()
	{
		LifetimeCurve._E000();
		SpeedCurve._E000();
		GravityCurve._E000();
		DragCurve._E001(_E000);
		EmissionCurve._E000();
		SizeCurve._E000();
		TurbulenceAmplitudeCurve._E000();
		TurbulenceFrequencyCurve._E000();
	}

	private static float _E000(float _E000)
	{
		_E000 = 1f - _E000;
		_E000 *= _E000;
		_E000 *= _E000;
		return Math.Max(Math.Min(_E000, 0.999f), 0f);
	}

	public override void _E2D9(Vector3 _E000, Vector3 _E001)
	{
		int num = UnityEngine.Random.Range(0, 128);
		float num2 = LifetimeCurve.Values[num];
		float num3 = SpeedCurve.Values[num];
		float num4 = GravityCurve.Values[num];
		float num5 = DragCurve.Values[num];
		byte b = EmissionCurve.Values[num];
		byte b2 = SizeCurve.Values[num];
		byte b3 = TurbulenceAmplitudeCurve.Values[num];
		byte b4 = TurbulenceFrequencyCurve.Values[num];
		SimpleSparksObject._E001(_E000, _E001 * num3, Time.time + EmissionTimeShift, num4, num5, num2, b, b2, b3, b4);
	}
}
