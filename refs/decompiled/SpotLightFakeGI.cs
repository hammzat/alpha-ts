using System;
using System.Collections.Generic;
using UnityEngine;

public class SpotLightFakeGI : MonoBehaviour
{
	[Serializable]
	public class Circle
	{
		[Range(0f, 1f)]
		public float Radius;

		public int Count;
	}

	private const int m__E000 = 3;

	private const int m__E001 = 4;

	public float GILightOffsetA = 0.5f;

	public float GILightOffsetB = 0.5f;

	public float GILightScale = 2f;

	public float GILightIntensity = 0.2f;

	public LayerMask CheckLayerMask;

	public Circle[] CheckCircles;

	public AnimationCurve GIIntensityByDistanceMultyplier;

	private float m__E002;

	private float _E003;

	private float _E004;

	private bool _E005 = true;

	private _E5B8 _E006 = new _E5B8(4);

	private _E5B8 _E007 = new _E5B8(4);

	private _E5B8 _E008 = new _E5B8(4);

	private _E5B8 _E009 = new _E5B8(3);

	private Quaternion _E00A;

	private Vector3 _E00B;

	private Light _E00C;

	private Transform _E00D;

	private Vector3[] _E00E;

	public bool DrawRays;

	private void Awake()
	{
		OnValidate();
	}

	private void OnDisable()
	{
		if (_E00D != null && _E00D.gameObject != null)
		{
			UnityEngine.Object.Destroy(_E00D.gameObject);
		}
	}

	private void OnDestroy()
	{
		OnDisable();
	}

	private void OnValidate()
	{
		if (Application.isPlaying)
		{
			_E000();
			List<Vector3> list = new List<Vector3>();
			Circle[] checkCircles = CheckCircles;
			foreach (Circle circle in checkCircles)
			{
				_E002(list, this.m__E002, this.m__E002 * circle.Radius, circle.Count);
			}
			_E00E = list.ToArray();
			_E004 = Mathf.Sin(_E003 * (float)Math.PI / 180f);
		}
	}

	private void _E000()
	{
		Light component = GetComponent<Light>();
		if (!(component == null) && component.type == LightType.Spot)
		{
			this.m__E002 = component.range;
			_E003 = component.spotAngle;
			if (_E00C == null)
			{
				GameObject gameObject = new GameObject(_E914._E000(97064));
				_E00D = gameObject.transform;
				_E00C = gameObject.AddComponent<Light>();
				_E00C.enabled = false;
			}
			_E00C.color = component.color;
			_E00C.range = 0f;
		}
	}

	private void OnEnable()
	{
		_E005 = true;
		_E009._E000();
		_E006._E000();
		_E007._E000();
		_E008._E000();
		_E00A = Quaternion.identity;
		_E00B = Vector3.zero;
	}

	private void LateUpdate()
	{
		if (!base.gameObject.activeInHierarchy && _E00C != null)
		{
			_E00C.enabled = false;
			return;
		}
		bool flag = true;
		if (_E6C3.Camera != null)
		{
			flag = _E6C3.Camera.transform.position != _E00B || _E6C3.Camera.transform.rotation != _E00A;
			_E00A = _E6C3.Camera.transform.rotation;
			_E00B = _E6C3.Camera.transform.position;
		}
		Vector3 position = base.transform.position;
		Vector3 forward = base.transform.forward;
		Quaternion rotation = base.transform.rotation;
		float num = 0f;
		Vector3 zero = Vector3.zero;
		int num2 = 0;
		if (Physics.Linecast(position, position + forward * this.m__E002, out var hitInfo, CheckLayerMask))
		{
			num += hitInfo.distance;
			zero += hitInfo.normal;
			num2++;
		}
		for (int i = 0; i < _E00E.Length; i++)
		{
			if (Physics.Linecast(position, position + rotation * _E00E[i], out hitInfo, CheckLayerMask))
			{
				num += hitInfo.distance;
				zero += hitInfo.normal;
				num2++;
			}
		}
		if (_E00D == null)
		{
			GameObject gameObject = new GameObject(_E914._E000(97064));
			_E00D = gameObject.transform;
			_E00C = gameObject.AddComponent<Light>();
			_E00C.enabled = false;
		}
		if (num2 > 0)
		{
			_E00C.enabled = true;
			num /= (float)num2;
			zero /= (float)num2;
			_E006._E001(zero.x);
			_E007._E001(zero.y);
			_E008._E001(zero.z);
			_E009._E001(num);
			if (_E005)
			{
				_E001(num, zero);
			}
			num = _E009.Sum / (float)_E009.Length;
			float num3 = num * _E004;
			_E00C.range = num3 * GILightScale;
			_E00C.intensity = GIIntensityByDistanceMultyplier.Evaluate(num) * ((float)num2 / ((float)_E00E.Length + 1f)) * GILightIntensity * this.m__E002 / num;
			zero = new Vector3(_E006.Sum / (float)_E006.Length, _E007.Sum / (float)_E007.Length, _E008.Sum / (float)_E008.Length);
			if (flag)
			{
				_E00D.position = position + forward * (num - num3 * GILightOffsetA) + zero * num3 * GILightOffsetB;
			}
		}
		else
		{
			_E00C.enabled = false;
			_E00C.range = 0f;
		}
	}

	private void _E001(float _E000, Vector3 _E001)
	{
		_E005 = false;
		for (int i = 0; i < 3; i++)
		{
			_E006._E001(_E001.x);
			_E007._E001(_E001.y);
			_E008._E001(_E001.z);
		}
		for (int j = 0; j < 2; j++)
		{
			_E009._E001(_E000);
		}
	}

	private static void _E002(List<Vector3> _E000, float _E001, float _E002, int _E003)
	{
		float num = 360f / (float)_E003;
		Vector3 vector = Quaternion.Euler(_E002, 0f, 0f) * new Vector3(0f, 0f, _E001);
		float num2 = 0f;
		for (int i = 0; i < _E003; i++)
		{
			_E000.Add(Quaternion.Euler(0f, 0f, num2) * vector);
			num2 += num;
		}
	}

	private void OnDrawGizmosSelected()
	{
		if (DrawRays)
		{
			Vector3 position = base.transform.position;
			Vector3 forward = base.transform.forward;
			Quaternion rotation = base.transform.rotation;
			Gizmos.DrawLine(position, position + forward * this.m__E002);
			for (int i = 0; i < _E00E.Length; i++)
			{
				Gizmos.DrawLine(position, position + rotation * _E00E[i]);
			}
		}
	}
}
