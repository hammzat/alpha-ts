using UnityEngine;

public class MuzzleFume : MuzzleEffect
{
	public float StartPos;

	public float EmitterRadius;

	public float ConusSize = 1f;

	public AnimationCurve Sizes = AnimationCurve.Linear(0f, 1f, 1f, 1f);

	public AnimationCurve Speeds = AnimationCurve.Linear(0f, 1f, 1f, 1f);

	public AnimationCurve LifeTimes = AnimationCurve.Linear(0f, 1f, 1f, 1f);

	public float SizesRnd = 0.5f;

	public float Size = 1f;

	public float Speed = 1f;

	public float LifeTime = 1f;

	public Gradient Color;

	public int CountMin = 1;

	public int CountRange = 3;

	private Transform m__E000;

	private Vector3 _E001;

	private void Awake()
	{
		_E001 = base.transform.position - base.transform.up * StartPos;
	}

	public void Update()
	{
		_E001 = base.transform.position;
	}

	public void _E000(_E872 _E000)
	{
		Vector3 vector = -base.transform.up;
		Vector3 vector2 = base.transform.position + vector * StartPos;
		Vector3 vector3 = base.transform.position - _E001;
		int num = ((CountRange >= 1) ? _E5B0._E004(CountMin, CountRange) : CountMin);
		for (int i = 0; i < num; i++)
		{
			Vector3 vector4 = vector2;
			if (EmitterRadius > float.Epsilon)
			{
				vector4 += _E5B0._E00A() * EmitterRadius;
			}
			float time = _E5B0._E008();
			Vector3 vector5 = vector3 / 2f + (vector + _E5B0._E00A() * ConusSize).normalized * Speeds.Evaluate(time) * Speed;
			float num2 = (Sizes.Evaluate(time) + Random.Range(0f - SizesRnd, SizesRnd)) * Size;
			float num3 = LifeTimes.Evaluate(time) * LifeTime;
			_E000._E2D8(vector4, vector5, num2, num3, Color.Evaluate(time));
		}
	}
}
