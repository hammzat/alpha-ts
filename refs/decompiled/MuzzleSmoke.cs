using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class MuzzleSmoke : MonoBehaviour
{
	private class _E88A
	{
		public bool SkipProcess;

		public Vector3 Position;

		public Vector3 Velocity;

		public Vector3 Turbulence;

		public Vector3 Direction;

		public Color32 Color;

		public float Diffusion;

		public float YUv;
	}

	public Material Material;

	public float SmokeEnd = 10f;

	public float BrakeDistance = 0.1f;

	[Space(8f)]
	public float DragValue = 0.98f;

	public float Gravity = -2f;

	public float SmokeVelocity = 0.1f;

	[Space(8f)]
	public float TurbulenceDensity = 0.1f;

	public float TurbulenceIntensity = 0.5f;

	[Space(8f)]
	public float SmokeDiffusionBySmokeVelocity;

	[Header("Driven By Muzzle Speed")]
	public float MuzzleSpeedMultiplier;

	public AnimationCurve SpeedTurbulenceDensity = AnimationCurve.Linear(0f, 0f, 30f, 6f);

	public AnimationCurve SpeedTurbulenceStrength = AnimationCurve.Linear(0f, 0f, 30f, 80f);

	public AnimationCurve SpeedSmokeStrength = AnimationCurve.Linear(0f, 1f, 20f, 0.1f);

	public AnimationCurve SpeedStartDiffusion = AnimationCurve.Linear(0f, 1f, 20f, 0.1f);

	[Header("Driven By Time")]
	public AnimationCurve Smoke = AnimationCurve.EaseInOut(0.1f, 0.2f, 3f, 0f);

	public float SmokeStrength = 1f;

	public float SmokeLength = 1f;

	public float SmokeLengthRandomness;

	public float SmokeIncreasingByShot = 0.4f;

	public float ShotFactorDropTime = 0.5f;

	private float m__E000;

	private float m__E001;

	private LinkedList<_E88A> m__E002 = new LinkedList<_E88A>();

	private _E5B8 m__E003 = new _E5B8(4);

	private _E5BA m__E004 = new _E5BA(32);

	private _E5BA m__E005 = new _E5BA(8);

	private Vector3 m__E006;

	private Vector3 m__E007;

	private Vector3 _E008;

	private float _E009;

	private int _E00A;

	private float _E00B;

	private float _E00C;

	private float _E00D;

	private int _E00E;

	private void Awake()
	{
		_E001();
		_E00B = BrakeDistance * BrakeDistance;
	}

	private void OnValidate()
	{
		_E00B = BrakeDistance * BrakeDistance;
	}

	private void LateUpdate()
	{
		float deltaTime = Time.deltaTime;
		if (!(deltaTime <= float.Epsilon))
		{
			this.m__E000 = Mathf.Max(0f, this.m__E000 - Time.deltaTime * ShotFactorDropTime);
			this.m__E007 = this.m__E006;
			this.m__E005._E001(base.transform.position);
			this.m__E006 = this.m__E005.Average;
			_E008 = (this.m__E006 - this.m__E007) / deltaTime;
			this.m__E004._E001(_E008);
			_E008 = this.m__E004.Average;
			this.m__E003._E001(_E008.magnitude);
			_E009 = this.m__E003.Average * MuzzleSpeedMultiplier;
			float num = (float)_E00E * _E00D;
			this.m__E001 = Smoke.Evaluate(num) * SmokeStrength;
			if (num >= 1f)
			{
				this.m__E001 = 0f;
			}
			_E003(_E6C3.Camera ?? Camera.main);
			if (this.m__E002.Count != 0)
			{
				_E006();
			}
		}
	}

	private void OnRenderObject()
	{
		if (this.m__E002.Count != 0)
		{
			Material.SetPass(0);
			GL.Begin(7);
			_E007();
			GL.End();
		}
	}

	public void _E000()
	{
		_E00E = 1;
		_E00D = 1f / (SmokeLength + Random.Range(0f, SmokeLengthRandomness));
	}

	public void _E001()
	{
		this.m__E002.Clear();
		this.m__E001 = 0f;
	}

	public void _E002()
	{
		this.m__E000 = Mathf.Min(this.m__E000 + SmokeIncreasingByShot, 1f);
		if (this.m__E000 >= 1f)
		{
			_E001();
			_E000();
		}
	}

	private void _E003(Camera _E000)
	{
		if (this.m__E001 > 0.001f)
		{
			if (this.m__E002.Count == 0)
			{
				_E005(_E009, _E001: false);
				_E005(_E009);
			}
			else
			{
				this.m__E002.First.Value.Position = this.m__E006;
			}
			if ((this.m__E002.First.Value.Position - this.m__E002.First.Next.Value.Position).sqrMagnitude > _E00B)
			{
				_E88A value = this.m__E002.First.Value;
				_E00E++;
				float num = SpeedTurbulenceDensity.Evaluate(_E009);
				_E00C += num * TurbulenceDensity;
				Vector3 lhs = _E008;
				lhs.y += 0.1f;
				value.Turbulence = Vector3.Cross(lhs, _E000.transform.forward).normalized * _E004(_E00C) * TurbulenceIntensity;
				value.Velocity += (_E008 + value.Turbulence * SpeedTurbulenceStrength.Evaluate(_E009)) * SmokeVelocity;
				value.Diffusion = SpeedStartDiffusion.Evaluate(_E009) * SmokeEnd;
				value.SkipProcess = false;
				_E005(_E009);
			}
		}
		else if (this.m__E002.Count >= 2 && this.m__E002.First.Value.SkipProcess && (this.m__E002.First.Value.Position - this.m__E002.First.Next.Value.Position).sqrMagnitude > _E00B)
		{
			this.m__E002.First.Value.SkipProcess = false;
		}
		if (this.m__E002.Count <= 0)
		{
			return;
		}
		if (this.m__E002.Count == 2)
		{
			if (this.m__E002.Last.Previous.Value.Diffusion >= SmokeEnd)
			{
				this.m__E002.Clear();
			}
		}
		else if (this.m__E002.Last.Previous.Value.Diffusion >= SmokeEnd)
		{
			this.m__E002.RemoveLast();
		}
	}

	private static float _E004(float _E000)
	{
		int num = (int)_E000;
		int num2 = num + 1;
		float a = (float)_E5B0._E003(num + 8324234, -1000, 2000) * 0.001f;
		float b = (float)_E5B0._E003(num2 + 8324234, -1000, 2000) * 0.001f;
		_E000 -= (float)num;
		_E000 = _E000 * _E000 * (3f - 2f * _E000);
		return Mathf.Lerp(a, b, _E000);
	}

	private void _E005(float _E000, bool _E001 = true)
	{
		byte a = (byte)(Mathf.Clamp01(this.m__E001 * SpeedSmokeStrength.Evaluate(_E000)) * 255f);
		this.m__E002.AddFirst(new _E88A
		{
			Position = this.m__E006,
			Color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, a),
			YUv = _E00A++,
			SkipProcess = _E001
		});
	}

	private void _E006()
	{
		float deltaTime = Time.deltaTime;
		float num = Gravity * deltaTime;
		foreach (_E88A item in this.m__E002)
		{
			if (!item.SkipProcess)
			{
				item.Velocity.y -= num;
				item.Velocity *= DragValue;
				Vector3 vector = (item.Velocity + item.Turbulence) * deltaTime;
				item.Position += vector;
				item.Diffusion += vector.sqrMagnitude * SmokeDiffusionBySmokeVelocity;
			}
		}
	}

	private void _E007()
	{
		this.m__E002.First.Value.Direction = this.m__E002.Last.Value.Position - this.m__E002.First.Value.Position;
		for (LinkedListNode<_E88A> next = this.m__E002.First.Next; next != null; next = next.Next)
		{
			_E88A value = next.Value;
			LinkedListNode<_E88A> previous = next.Previous;
			LinkedListNode<_E88A> next2 = next.Next;
			Vector3 direction = ((next2 == null) ? (value.Position - previous.Value.Position) : (next2.Value.Position - previous.Value.Position));
			value.Direction = direction;
		}
		_E88A obj = this.m__E002.First.Value;
		for (LinkedListNode<_E88A> next3 = this.m__E002.First.Next; next3 != null; next3 = next3.Next)
		{
			_E88A value2 = next3.Value;
			GL.Color(obj.Color);
			GL.MultiTexCoord3(0, -1f, obj.YUv, obj.Diffusion);
			GL.MultiTexCoord(1, obj.Direction);
			GL.Vertex(obj.Position);
			GL.Color(value2.Color);
			GL.MultiTexCoord3(0, -1f, value2.YUv, value2.Diffusion);
			GL.MultiTexCoord(1, value2.Direction);
			GL.Vertex(value2.Position);
			GL.Color(value2.Color);
			GL.MultiTexCoord3(0, 1f, value2.YUv, value2.Diffusion);
			GL.MultiTexCoord(1, value2.Direction);
			GL.Vertex(value2.Position);
			GL.Color(obj.Color);
			GL.MultiTexCoord3(0, 1f, obj.YUv, obj.Diffusion);
			GL.MultiTexCoord(1, obj.Direction);
			GL.Vertex(obj.Position);
			obj = value2;
		}
	}
}
