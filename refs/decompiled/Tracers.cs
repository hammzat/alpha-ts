using System;
using System.Collections.Generic;
using EFT;
using EFT.Ballistics;
using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class Tracers : MonoBehaviour
{
	private List<BallisticCalculator> m__E000;

	private readonly HashSet<_E4DD> m__E001 = new HashSet<_E4DD>();

	public float MaxDistance = 20f;

	public float Probobility = 1f;

	public int Count = 250;

	private Vector3[] m__E002;

	private Vector4[] m__E003;

	private Mesh m__E004;

	private Bounds _E005;

	private Material _E006;

	private bool _E007;

	private int _E008;

	private float _E009;

	private void Start()
	{
	}

	private void OnValidate()
	{
		Count = Math.Max(Count, 1);
		int val = 16383;
		Count = Math.Min(Count, val);
	}

	public void Awake()
	{
		int num = Count * 4;
		int num2 = Count * 6;
		this.m__E002 = new Vector3[num];
		int[] array = new int[num2];
		Vector2[] array2 = new Vector2[num];
		Vector2[] array3 = new Vector2[num];
		this.m__E003 = new Vector4[num];
		for (int i = 0; i < Count; i++)
		{
			_E000(i, array2, array3, array);
		}
		_E005 = new Bounds(Vector3.zero, Vector3.zero);
		this.m__E004 = new Mesh
		{
			vertices = this.m__E002,
			triangles = array,
			uv = array2,
			uv2 = array3,
			tangents = this.m__E003
		};
		GetComponent<MeshFilter>().mesh = this.m__E004;
		_E006 = GetComponent<Renderer>().sharedMaterial;
	}

	public void _E000(int _E000, Vector2[] _E001, Vector2[] _E002, int[] _E003)
	{
		int num = _E000 * 4;
		ref Vector2 reference = ref _E001[num];
		reference = new Vector2(-1f, 0f);
		ref Vector2 reference2 = ref _E001[num + 1];
		reference2 = new Vector2(1f, 0f);
		ref Vector2 reference3 = ref _E001[num + 2];
		reference3 = new Vector2(-1f, 1f);
		ref Vector2 reference4 = ref _E001[num + 3];
		reference4 = new Vector2(1f, 1f);
		ref Vector2 reference5 = ref _E002[num];
		ref Vector2 reference6 = ref _E002[num + 1];
		ref Vector2 reference7 = ref _E002[num + 2];
		ref Vector2 reference8 = ref _E002[num + 3];
		reference5 = (reference6 = (reference7 = (reference8 = new Vector2(UnityEngine.Random.value, UnityEngine.Random.value))));
		int num2 = _E000 * 6;
		for (int i = 0; i < 1; i++)
		{
			int num3 = num + (i << 1);
			int num4 = num3++;
			int num5 = num3++;
			int num6 = num3++;
			_E003[num2++] = num4;
			_E003[num2++] = num6;
			_E003[num2++] = num3;
			_E003[num2++] = num3;
			_E003[num2++] = num5;
			_E003[num2++] = num4;
		}
	}

	public void _E001(Vector3 _E000, Vector3 _E001, float _E002)
	{
		int num = 4;
		int i = _E008 * num;
		Vector3 vector = _E000 + _E001;
		Vector4 vector2 = new Vector4(_E001.x, _E001.y, _E001.z, _E002);
		int num2 = i + num;
		int num3 = 0;
		for (; i < num2; i++)
		{
			this.m__E002[i] = _E000;
			this.m__E003[i] = vector2;
			num3++;
		}
		_E008++;
		if (_E008 >= Count)
		{
			_E008 = 0;
		}
		_E005.Encapsulate(_E000);
		_E005.Encapsulate(vector);
		Tracers._E002(ref _E005, _E000, vector);
		_E007 = true;
	}

	private static void _E002(ref Bounds _E000, Vector3 _E001, Vector3 _E002)
	{
		_E003(ref _E001);
		_E003(ref _E002);
		Vector3 vector = new Vector3(Math.Max(_E001.x, _E002.x) + 50f, Math.Max(_E001.y, _E002.y) + 50f, Math.Max(_E001.z, _E002.z) + 50f);
		Vector3 extents = _E000.extents;
		extents.x = ((!(extents.x > vector.x)) ? vector.x : extents.x);
		extents.y = ((!(extents.y > vector.y)) ? vector.y : extents.y);
		extents.z = ((!(extents.z > vector.z)) ? vector.z : extents.z);
		_E000.extents = extents;
	}

	private static void _E003(ref Vector3 _E000)
	{
		_E000.x = ((!(_E000.x > 0f)) ? (0f - _E000.x) : _E000.x);
		_E000.y = ((!(_E000.y > 0f)) ? (0f - _E000.y) : _E000.y);
		_E000.z = ((!(_E000.z > 0f)) ? (0f - _E000.z) : _E000.z);
	}

	private void Update()
	{
		if (this.m__E000 == null)
		{
			GameWorld gameWorld = UnityEngine.Object.FindObjectOfType<GameWorld>();
			if (gameWorld == null)
			{
				return;
			}
			this.m__E000 = gameWorld.BallisticCalculatorsCachedList;
			if (this.m__E000 == null)
			{
				return;
			}
		}
		float deltaTime = Time.deltaTime;
		float num = MaxDistance / deltaTime;
		for (int i = 0; i < this.m__E000.Count; i++)
		{
			BallisticCalculator ballisticCalculator = this.m__E000[i];
			List<_E4DD> shots = ballisticCalculator.Shots;
			for (int j = 0; j < shots.Count; j++)
			{
				_E4DD obj = shots[j];
				List<Vector3> positionHistory = obj.PositionHistory;
				bool flag = (float)positionHistory.Count * obj.Speed > num;
				float sqrMagnitude = (obj.PositionHistory[0] - obj.PositionHistory[obj.PositionHistory.Count - 1]).sqrMagnitude;
				if ((flag || obj.BulletState != _E4DD.EBulletState.Flying) && sqrMagnitude > Mathf.Epsilon && UnityEngine.Random.value < Probobility)
				{
					if (!this.m__E001.Contains(obj))
					{
						_E004(obj);
						this.m__E001.Add(obj);
					}
					else if (obj.IsShotFinished)
					{
						this.m__E001.Remove(obj);
					}
				}
			}
		}
	}

	private void LateUpdate()
	{
		_E006.SetFloat(_E914._E000(91886), Time.time);
		if (_E007)
		{
			this.m__E004.vertices = this.m__E002;
			this.m__E004.tangents = this.m__E003;
			this.m__E004.bounds = _E005;
			_E007 = false;
		}
	}

	private void _E004(_E4DD _E000)
	{
		if (_E000.FragmentIndex == 0)
		{
			List<Vector3> positionHistory = _E000.PositionHistory;
			Vector3 vector = positionHistory[0];
			Vector3 vector2 = positionHistory[positionHistory.Count - 1];
			Vector3 vector3 = vector2 - vector;
			float magnitude = vector3.magnitude;
			vector3 *= Math.Min(magnitude, MaxDistance) / magnitude;
			_E001(vector, vector3, Time.time);
		}
	}
}
