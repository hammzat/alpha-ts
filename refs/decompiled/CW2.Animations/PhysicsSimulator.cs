using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace CW2.Animations;

public class PhysicsSimulator : MonoBehaviour
{
	[Serializable]
	public class RandomDevice
	{
		public float Frequency = 1f;

		public float Intensity = 1f;

		public float IntensityShift;

		public float TimeShift;

		public bool RandomTimeShift;

		public bool SmoothStart;

		public Val ValueConfiguration;

		private float _rndSeed;

		private float _startT;

		public void _E000()
		{
			if (RandomTimeShift)
			{
				TimeShift = UnityEngine.Random.value * 300f;
			}
			_rndSeed = UnityEngine.Random.value * 10f;
			ValueConfiguration._E000();
		}

		public void _E001(PhysicsSimulator _E000)
		{
			float x = TimeShift + Time.time * Frequency;
			float num = (Mathf.PerlinNoise(x, _rndSeed) - 0.5f) * Intensity;
			if (SmoothStart)
			{
				if (_startT < 0f)
				{
					_startT = Time.time + 3f;
				}
				float num2 = (Time.time - _startT) * (1f / 3f);
				if (num2 > 3f)
				{
					SmoothStart = false;
					_startT = -1f;
				}
				else
				{
					num *= num2;
				}
			}
			ValueConfiguration._E001(_E000, num + IntensityShift);
		}
	}

	[Serializable]
	public class CurveDevice
	{
		public AnimationCurve Curve;

		public float Frequency = 1f;

		public float Intensity = 1f;

		public float TimeShift;

		public float IntensityShift;

		public Val ValueConfiguration;

		public void _E000()
		{
			ValueConfiguration._E000();
		}

		public void _E001(PhysicsSimulator _E000)
		{
			float time = TimeShift + Time.time * Frequency;
			float num = IntensityShift + Curve.Evaluate(time) * Intensity;
			ValueConfiguration._E001(_E000, num);
		}
	}

	[Serializable]
	public class InputDevice
	{
		public string AxisName;

		public float Intensity = 1f;

		public float IntensityShift;

		public Val ValueConfiguration;

		public void _E000()
		{
			ValueConfiguration._E000();
		}

		public void _E001(PhysicsSimulator _E000)
		{
			float num = IntensityShift + Input.GetAxis(AxisName) * Intensity;
			ValueConfiguration._E001(_E000, num);
		}
	}

	[Serializable]
	public class ScriptValueDevice
	{
		public string ValueName;

		public float Intensity = 1f;

		public float IntensityShift;

		public Val ValueConfiguration;

		public void _E000()
		{
			ValueConfiguration._E000();
		}

		public void Add(PhysicsSimulator physicsSimulator, float value)
		{
			value = IntensityShift + value * Intensity;
			ValueConfiguration._E001(physicsSimulator, value);
		}
	}

	[Serializable]
	public class UnityValueDevice
	{
		public enum Values
		{
			MousePosX,
			MousePosY
		}

		public Values ValueType;

		public float Intensity = 1f;

		public float IntensityShift;

		public Val ValueConfiguration;

		private static Func<float>[] _values;

		static UnityValueDevice()
		{
			_values = new Func<float>[2];
			_values[0] = () => Mathf.Clamp01(Input.mousePosition.x / (float)Screen.width) * 2f - 1f;
			_values[1] = () => Mathf.Clamp01(Input.mousePosition.y / (float)Screen.height) * 2f - 1f;
		}

		public void _E000()
		{
			ValueConfiguration._E000();
		}

		public void _E001(PhysicsSimulator _E000)
		{
			float num = IntensityShift + _values[(int)ValueType]() * Intensity;
			ValueConfiguration._E001(_E000, num);
		}

		[CompilerGenerated]
		private static float _E002()
		{
			return Mathf.Clamp01(Input.mousePosition.x / (float)Screen.width) * 2f - 1f;
		}

		[CompilerGenerated]
		private static float _E003()
		{
			return Mathf.Clamp01(Input.mousePosition.y / (float)Screen.height) * 2f - 1f;
		}
	}

	[Serializable]
	public class Spring
	{
		[HideInInspector]
		public Vector3 Zero;

		public float ReturnSpeed = 1f;

		public float Damping = 0.1f;

		public Vector3 Min = new Vector3(-180f, -180f, -180f);

		public Vector3 Max = new Vector3(180f, 180f, 180f);

		public float VelocityMax = 10f;

		public void FixedUpdate(ref Vector3 velocity, ref Vector3 current)
		{
			velocity += (Zero - current) * ReturnSpeed;
			velocity *= Damping;
			velocity = _E000(velocity, VelocityMax);
			current += velocity;
			current = Vector3.Min(Vector3.Max(current, Min), Max);
		}

		private static Vector3 _E000(Vector3 _E000, float _E001)
		{
			if (_E000.x > _E001)
			{
				_E000.x = _E001;
			}
			if (_E000.y > _E001)
			{
				_E000.y = _E001;
			}
			if (_E000.z > _E001)
			{
				_E000.z = _E001;
			}
			if (_E000.x < 0f - _E001)
			{
				_E000.x = 0f - _E001;
			}
			if (_E000.y < 0f - _E001)
			{
				_E000.y = 0f - _E001;
			}
			if (_E000.z < 0f - _E001)
			{
				_E000.z = 0f - _E001;
			}
			return _E000;
		}
	}

	[Serializable]
	public class Val
	{
		public enum TargetType
		{
			Position,
			PositionVelocity,
			Rotation,
			RotationVelocity
		}

		public enum ComponentType
		{
			X,
			Y,
			Z
		}

		public enum OperationType
		{
			Set,
			Add,
			Mult,
			Clamp,
			Min,
			Max
		}

		public TargetType Target;

		public OperationType Operation;

		public ComponentType Component;

		private Func<float, float, float> _operation;

		private Func<PhysicsSimulator, Vector3> _targetGet;

		private Action<PhysicsSimulator, Vector3> _targetSet;

		private int _component;

		private static Func<float, float, float>[] _operations;

		private static Func<PhysicsSimulator, Vector3>[] _targetGets;

		private static Action<PhysicsSimulator, Vector3>[] _targetSets;

		static Val()
		{
			_operations = new Func<float, float, float>[6];
			_operations[0] = (float _E000, float _E001) => _E001;
			_operations[1] = (float _E000, float _E001) => _E000 + _E001;
			_operations[2] = (float _E000, float _E001) => _E000 * _E001;
			_operations[3] = (float _E000, float _E001) => Mathf.Clamp(_E000, 0f - _E001, _E001);
			_operations[4] = Mathf.Min;
			_operations[5] = Mathf.Max;
			_targetGets = new Func<PhysicsSimulator, Vector3>[4];
			_targetGets[0] = (PhysicsSimulator _E000) => _E000.Position;
			_targetGets[1] = (PhysicsSimulator _E000) => _E000.PositionVelocity;
			_targetGets[2] = (PhysicsSimulator _E000) => _E000.Rotation;
			_targetGets[3] = (PhysicsSimulator _E000) => _E000.RotationVelocity;
			_targetSets = new Action<PhysicsSimulator, Vector3>[4];
			_targetSets[0] = delegate(PhysicsSimulator _E000, Vector3 _E001)
			{
				_E000.Position = _E001;
			};
			_targetSets[1] = delegate(PhysicsSimulator _E000, Vector3 _E001)
			{
				_E000.PositionVelocity = _E001;
			};
			_targetSets[2] = delegate(PhysicsSimulator _E000, Vector3 _E001)
			{
				_E000.Rotation = _E001;
			};
			_targetSets[3] = delegate(PhysicsSimulator _E000, Vector3 _E001)
			{
				_E000.RotationVelocity = _E001;
			};
		}

		public void _E000()
		{
			_component = (int)Component;
			_operation = _operations[(int)Operation];
			_targetGet = _targetGets[(int)Target];
			_targetSet = _targetSets[(int)Target];
		}

		public void _E001(PhysicsSimulator _E000, float _E001)
		{
			Vector3 arg = _targetGet(_E000);
			arg[_component] = _operation(arg[_component], _E001);
			_targetSet(_E000, arg);
		}

		[CompilerGenerated]
		private static float _E002(float _E000, float _E001)
		{
			return _E001;
		}

		[CompilerGenerated]
		private static float _E003(float _E000, float _E001)
		{
			return _E000 + _E001;
		}

		[CompilerGenerated]
		private static float _E004(float _E000, float _E001)
		{
			return _E000 * _E001;
		}

		[CompilerGenerated]
		private static float _E005(float _E000, float _E001)
		{
			return Mathf.Clamp(_E000, 0f - _E001, _E001);
		}

		[CompilerGenerated]
		private static Vector3 _E006(PhysicsSimulator _E000)
		{
			return _E000.Position;
		}

		[CompilerGenerated]
		private static Vector3 _E007(PhysicsSimulator _E000)
		{
			return _E000.PositionVelocity;
		}

		[CompilerGenerated]
		private static Vector3 _E008(PhysicsSimulator _E000)
		{
			return _E000.Rotation;
		}

		[CompilerGenerated]
		private static Vector3 _E009(PhysicsSimulator _E000)
		{
			return _E000.RotationVelocity;
		}

		[CompilerGenerated]
		private static void _E00A(PhysicsSimulator _E000, Vector3 _E001)
		{
			_E000.Position = _E001;
		}

		[CompilerGenerated]
		private static void _E00B(PhysicsSimulator _E000, Vector3 _E001)
		{
			_E000.PositionVelocity = _E001;
		}

		[CompilerGenerated]
		private static void _E00C(PhysicsSimulator _E000, Vector3 _E001)
		{
			_E000.Rotation = _E001;
		}

		[CompilerGenerated]
		private static void _E00D(PhysicsSimulator _E000, Vector3 _E001)
		{
			_E000.RotationVelocity = _E001;
		}
	}

	public Vector3 Pivot;

	public Spring PositionSpring;

	public Spring RotationSpring;

	public RandomDevice[] RandomDevices;

	public CurveDevice[] CurveDevices;

	public InputDevice[] InputDevices;

	public ScriptValueDevice[] ScriptValueDevices;

	public UnityValueDevice[] UnityValueDevices;

	[HideInInspector]
	public Vector3 Position;

	[HideInInspector]
	public Vector3 PositionVelocity;

	[HideInInspector]
	public Vector3 Rotation;

	[HideInInspector]
	public Vector3 RotationVelocity;

	private Dictionary<string, ScriptValueDevice> _E000 = new Dictionary<string, ScriptValueDevice>();

	[ContextMenu("Awake")]
	private void Awake()
	{
		RandomDevice[] randomDevices = RandomDevices;
		foreach (RandomDevice randomDevice in randomDevices)
		{
			randomDevice._E000();
		}
		CurveDevice[] curveDevices = CurveDevices;
		foreach (CurveDevice curveDevice in curveDevices)
		{
			curveDevice._E000();
		}
		InputDevice[] inputDevices = InputDevices;
		foreach (InputDevice inputDevice in inputDevices)
		{
			inputDevice._E000();
		}
		foreach (KeyValuePair<string, ScriptValueDevice> item in _E000)
		{
			item.Value._E000();
		}
		UnityValueDevice[] unityValueDevices = UnityValueDevices;
		foreach (UnityValueDevice unityValueDevice in unityValueDevices)
		{
			unityValueDevice._E000();
		}
		ScriptValueDevice[] scriptValueDevices = ScriptValueDevices;
		foreach (ScriptValueDevice scriptValueDevice in scriptValueDevices)
		{
			_E000.Add(scriptValueDevice.ValueName, scriptValueDevice);
		}
		Position = (PositionSpring.Zero = base.transform.localPosition - Pivot);
		Rotation = (RotationSpring.Zero = base.transform.localEulerAngles);
		PositionVelocity = Vector3.zero;
		RotationVelocity = Vector3.zero;
	}

	public void Add(string name, float value)
	{
		if (_E000.TryGetValue(name, out var value2))
		{
			value2.Add(this, value);
		}
	}

	private void FixedUpdate()
	{
		RandomDevice[] randomDevices = RandomDevices;
		foreach (RandomDevice randomDevice in randomDevices)
		{
			randomDevice._E001(this);
		}
		CurveDevice[] curveDevices = CurveDevices;
		foreach (CurveDevice curveDevice in curveDevices)
		{
			curveDevice._E001(this);
		}
		InputDevice[] inputDevices = InputDevices;
		foreach (InputDevice inputDevice in inputDevices)
		{
			inputDevice._E001(this);
		}
		UnityValueDevice[] unityValueDevices = UnityValueDevices;
		foreach (UnityValueDevice unityValueDevice in unityValueDevices)
		{
			unityValueDevice._E001(this);
		}
		PositionSpring.FixedUpdate(ref PositionVelocity, ref Position);
		RotationSpring.FixedUpdate(ref RotationVelocity, ref Rotation);
		Quaternion quaternion = Quaternion.Euler(Rotation);
		base.transform.localPosition = Position + quaternion * Pivot;
		base.transform.localRotation = quaternion;
	}
}
