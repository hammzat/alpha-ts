using System;
using UnityEngine;

public class MuzzleSparks : MonoBehaviour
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

	private const float m__E001 = 1f / 128f;

	public float StartPos;

	public float EmitterRadius;

	public float ConusSize = 1f;

	public int CountMin = 1;

	public int CountRange = 3;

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

	private Transform m__E002;

	private void OnValidate()
	{
		LifetimeCurve._E000();
		SpeedCurve._E000();
		GravityCurve._E000();
		DragCurve._E001(_E002);
		EmissionCurve._E000();
		SizeCurve._E000();
		TurbulenceAmplitudeCurve._E000();
		TurbulenceFrequencyCurve._E000();
	}

	private void Awake()
	{
		this.m__E002 = base.transform;
	}

	private void _E000()
	{
		Awake();
	}

	public void _E001(_E874 _E000)
	{
		Vector3 vector = -this.m__E002.up;
		Vector3 vector2 = this.m__E002.position + vector * StartPos;
		int num = ((CountRange >= 1) ? _E5B0._E004(CountMin, CountRange) : CountMin);
		float num2 = Time.time + EmissionTimeShift;
		for (int i = 0; i < num; i++)
		{
			Vector3 vector3 = vector2;
			if (EmitterRadius > float.Epsilon)
			{
				vector3 += _E5B0._E00A() * EmitterRadius;
			}
			Vector3 normalized = (vector + _E5B0._E00A() * ConusSize).normalized;
			int num3 = UnityEngine.Random.Range(0, 128);
			float num4 = LifetimeCurve.Values[num3];
			float num5 = SpeedCurve.Values[num3];
			float num6 = GravityCurve.Values[num3];
			float num7 = DragCurve.Values[num3];
			byte b = EmissionCurve.Values[num3];
			byte b2 = SizeCurve.Values[num3];
			byte b3 = TurbulenceAmplitudeCurve.Values[num3];
			byte b4 = TurbulenceFrequencyCurve.Values[num3];
			_E000._E2D8(vector3, normalized * num5, num2, num6, num7, num4, b, b2, b3, b4);
		}
	}

	private static float _E002(float _E000)
	{
		_E000 = 1f - _E000;
		_E000 *= _E000;
		_E000 *= _E000;
		return Math.Max(Math.Min(_E000, 0.999f), 0f);
	}
}
