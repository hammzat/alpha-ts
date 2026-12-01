using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Ballistics;
using UnityEngine;

[ExecuteInEditMode]
public class WindowBreaker : MonoBehaviour
{
	private class _E899
	{
		public GameObject GameObject;

		public Vector2 Center;

		public WindowBreakingConfig._E89B MeshPiece;

		public bool Stuck;

		public bool Edge;

		public float Mass;
	}

	[CompilerGenerated]
	private sealed class _E89A
	{
		internal int _E000;

		internal WindowBreaker _E001;

		internal void _E000(_E4DC _E000)
		{
			_E001._E00D(_E000, this._E000);
		}
	}

	public WindowBreakingConfig BrokenWindow;

	public Material Material;

	public BallisticCollider GlassBallisticCollider;

	public Renderer Renderer;

	[Header("Window")]
	public float MinThickness = 0.002f;

	public float ThicknessMultyplier = 1f;

	public float EdgesWidth = 0.01f;

	public bool BrakeByDefault;

	[Range(0f, 1f)]
	public float BrakeByDefaultProbability = 1f;

	public float CracksScale = 1f;

	[Header("Part")]
	public float MassMultyplier = 1f;

	public float AirDrag = 2f;

	public float TimeUntilPartDie = 1f;

	[Header("Shots")]
	public float FirstShotRadius = 0.4f;

	public float ShotRadius = 0.6f;

	public float ShotPhysicsForce = 1f;

	public float ShotPhysicsSpreadFocus = 0.5f;

	public SoundBank FirstShotSoundBank;

	public float FirstShotSoundVolume = 1f;

	[HideInInspector]
	[Space(32f)]
	[SerializeField]
	public int AxisX;

	[HideInInspector]
	[SerializeField]
	[Space(32f)]
	public int AxisY;

	[HideInInspector]
	[Space(32f)]
	[SerializeField]
	public int AxisZ;

	[HideInInspector]
	[SerializeField]
	public Vector2 UvMult;

	[HideInInspector]
	[SerializeField]
	public Vector2 UvAdd;

	[SerializeField]
	[HideInInspector]
	public Vector2 ZSurfs;

	[HideInInspector]
	[SerializeField]
	public Vector4 Box;

	[SerializeField]
	[HideInInspector]
	public Quaternion Rotation;

	[HideInInspector]
	[SerializeField]
	public bool NeedToSwap;

	private _E899[] m__E000;

	private MeshFilter m__E001;

	private Vector2 m__E002;

	private static readonly List<_E899> m__E003;

	private static readonly float[] m__E004;

	static WindowBreaker()
	{
		WindowBreaker.m__E003 = new List<_E899>(128);
		WindowBreaker.m__E004 = new float[3];
	}

	private void Awake()
	{
		bool flag = Application.isEditor && !Application.isPlaying;
		_E000();
		GlassBallisticCollider._E000 += _E00C;
		if (flag)
		{
			_E001();
		}
		this.m__E001 = GetComponent<MeshFilter>();
		if (!flag && BrakeByDefault)
		{
			_E004();
		}
	}

	[_E83E]
	private void _E000()
	{
		bool flag = Application.isEditor && !Application.isPlaying;
		if (GlassBallisticCollider == null || flag)
		{
			GlassBallisticCollider = GetComponent<BallisticCollider>();
			if (GlassBallisticCollider == null)
			{
				Debug.LogError(_E914._E000(97130));
			}
		}
		if (Renderer == null || flag)
		{
			Renderer = GetComponent<Renderer>();
			if (Renderer == null)
			{
				Debug.LogError(_E914._E000(97094));
			}
		}
		if (Material == null || flag)
		{
			if (Renderer != null)
			{
				Material = Renderer.sharedMaterial;
			}
			else
			{
				Debug.LogError(_E914._E000(97083));
			}
		}
	}

	private void OnValidate()
	{
		_E001();
	}

	[_E83E]
	private void _E001()
	{
		MeshFilter component = GetComponent<MeshFilter>();
		Vector3[] vertices = component.sharedMesh.vertices;
		Vector2[] uv = component.sharedMesh.uv;
		Bounds bounds = new Bounds(vertices[0], Vector3.zero);
		Vector3[] array = vertices;
		foreach (Vector3 point in array)
		{
			bounds.Encapsulate(point);
		}
		WindowBreakingConfig._E012(bounds.size, out AxisX, out AxisY, out AxisZ);
		float num = (bounds.min[AxisZ] + bounds.max[AxisZ]) * 0.5f;
		float a = (bounds.max[AxisZ] - num) * ThicknessMultyplier;
		a = Mathf.Max(a, MinThickness);
		ZSurfs = new Vector2(num - a, num + a);
		float num2 = vertices[0][AxisX] + vertices[0][AxisY];
		int num3 = 0;
		float num4 = num2;
		int num5 = num3;
		for (int j = 0; j < vertices.Length; j++)
		{
			Vector3 vector = vertices[j];
			if (!(vector[AxisZ] > num))
			{
				float num6 = vector[AxisX] + vector[AxisY];
				if (num6 > num4)
				{
					num5 = j;
					num4 = num6;
				}
				if (num6 < num2)
				{
					num3 = j;
					num2 = num6;
				}
			}
		}
		Vector2 vector2 = new Vector2(vertices[num3][AxisX], vertices[num3][AxisY]);
		Vector2 vector3 = new Vector2(vertices[num5][AxisX], vertices[num5][AxisY]);
		Vector2 vector4 = uv[num3];
		Vector2 vector5 = uv[num5];
		NeedToSwap = _E002(vector2, vector3, vector4, vector5);
		if (NeedToSwap)
		{
			int axisX = AxisX;
			AxisX = AxisY;
			AxisY = axisX;
		}
		vector2 = new Vector2(vertices[num3][AxisX], vertices[num3][AxisY]);
		vector3 = new Vector2(vertices[num5][AxisX], vertices[num5][AxisY]);
		Vector2 a2 = vector2;
		Vector2 vector6 = vector3 - vector2;
		Vector2 vector7 = vector4;
		Vector2 vector8 = vector5 - vector4;
		Vector3 zero = Vector3.zero;
		zero[AxisX] = 1f;
		Vector3 zero2 = Vector3.zero;
		zero2[AxisY] = 1f;
		Rotation = Quaternion.LookRotation(Vector3.Cross(zero, zero2), zero2);
		UvMult = new Vector2(vector8.x / vector6.x, vector8.y / vector6.y);
		UvAdd = vector7 - Vector2.Scale(a2, UvMult);
		a2 = Vector2.Min(vector2, vector3);
		Vector2 vector9 = Vector2.Max(vector2, vector3);
		Box = new Vector4(a2.x, a2.y, vector9.x, vector9.y);
	}

	public static bool _E002(Vector2 _E000, Vector2 _E001, Vector2 _E002, Vector2 _E003)
	{
		Vector2 vector = _E001 - _E000;
		Vector2 vector2 = _E003 - _E002;
		Vector2 vector3 = new Vector2(vector.x / vector2.x, vector.y / vector2.y);
		Vector2 vector4 = new Vector2(vector.x / vector2.y, vector.y / vector2.x);
		float num = Mathf.Abs(1f - Mathf.Abs(vector3.x) / Mathf.Abs(vector3.y));
		float num2 = Mathf.Abs(1f - Mathf.Abs(vector4.x) / Mathf.Abs(vector4.y));
		return num > num2;
	}

	public void _E003(WindowBreakingConfig.Crack _E000, Vector3 _E001, Vector3 _E002, float _E003, bool _E004 = false)
	{
		Vector3 vector = base.transform.InverseTransformPoint(_E001);
		Vector2 vector2 = (this.m__E002 = new Vector2(vector[AxisX], vector[AxisY]));
		this.m__E000 = _E00A(_E000, vector2, _E003, CracksScale);
		Mesh sharedMesh = _E00B(this.m__E000, vector2, AxisX, AxisY, AxisZ, ZSurfs);
		for (int i = 0; i < this.m__E000.Length; i++)
		{
			if (!_E004 || this.m__E000[i].Stuck)
			{
				this.m__E000[i].GameObject = _E006(this.m__E000[i], vector2);
			}
			if (this.m__E000[i].Stuck)
			{
				_E007(this.m__E000[i].GameObject, i);
			}
			else if (!_E004)
			{
				_E008(this.m__E000[i], _E001: false, _E001, _E002);
			}
		}
		this.m__E001.sharedMesh = sharedMesh;
		GetComponent<MeshCollider>().enabled = false;
	}

	public void _E004()
	{
		Vector3 position = base.transform.position;
		int num = _E005(position);
		if (BrakeByDefaultProbability > (float)((num ^ 0x52DAD1B) % 1000) / 1000f)
		{
			Bounds bounds = this.m__E001.sharedMesh.bounds;
			Vector3 position2 = bounds.center + Vector3.Scale(new Vector3(_E5B0._E006(num) * 2f - 1f, _E5B0._E006(num + 1) * 2f - 1f, _E5B0._E006(num + 2) * 2f - 1f), bounds.extents);
			Vector3 vector = base.transform.TransformPoint(position2);
			float num2 = (float)(num % 512) / 512f;
			int num3 = num % BrokenWindow.Cracks.Length;
			_E003(BrokenWindow.Cracks[num3], vector, Vector3.zero, num2, _E004: true);
		}
	}

	public int _E005(Vector3 _E000)
	{
		int num = (int)(_E000.x * 32f);
		int num2 = (int)(_E000.y * 32f);
		int num3 = (int)(_E000.z * 32f);
		int num4 = 746373846;
		num4 ^= num + (num2 << 7);
		num4 ^= num2 + (num3 << 13);
		num4 ^= num3 + (num << 19);
		if (num4 < 0)
		{
			num4 = -num4;
		}
		return num4;
	}

	private GameObject _E006(_E899 _E000, Vector2 _E001)
	{
		Mesh sharedMesh = _E000.MeshPiece._E000(_E000.Center);
		GameObject gameObject = new GameObject();
		gameObject.AddComponent<MeshFilter>().sharedMesh = sharedMesh;
		gameObject.transform.parent = base.transform;
		Vector3 vector = _E000.Center + _E001;
		vector.z = (0f - (ZSurfs.x + ZSurfs.y)) * 1f;
		gameObject.transform.localPosition = Rotation * vector;
		gameObject.transform.localRotation = Rotation;
		gameObject.transform.localScale = Vector3.one;
		return gameObject;
	}

	private void _E007(GameObject _E000, int _E001)
	{
		MeshCollider meshCollider = _E000.AddComponent<MeshCollider>();
		meshCollider.convex = true;
		BallisticCollider ballisticCollider = _E000.AddComponent<BallisticCollider>();
		ballisticCollider.TypeOfMaterial = MaterialType.Glass;
		ballisticCollider._E000 += delegate(_E4DC obj)
		{
			_E00D(obj, _E001);
		};
		_E000.layer = base.gameObject.layer;
	}

	private void _E008(_E899 _E000, bool _E001, Vector3 _E002, Vector3 _E003)
	{
		if (_E001)
		{
			MeshCollider component = _E000.GameObject.GetComponent<MeshCollider>();
			component.enabled = false;
			Object.Destroy(_E000.GameObject.GetComponent<BallisticCollider>());
		}
		MeshRenderer meshRenderer = _E000.GameObject.AddComponent<MeshRenderer>();
		meshRenderer.sharedMaterial = Material;
		Rigidbody rigidbody = _E000.GameObject.AddComponent<Rigidbody>();
		rigidbody.drag = 2f;
		rigidbody.angularDrag = 0f;
		rigidbody.mass = 0.3f + _E000.Mass;
		rigidbody.AddExplosionForce(ShotPhysicsForce, _E002 - _E003 * ShotPhysicsSpreadFocus, 1f, 0f, ForceMode.VelocityChange);
		rigidbody.AddTorque(Random.insideUnitSphere * 100f, ForceMode.VelocityChange);
		Object.Destroy(_E000.GameObject, Random.Range(TimeUntilPartDie * 0.5f, TimeUntilPartDie * 1.5f));
		_E000.GameObject = null;
	}

	private void _E009()
	{
		Mesh mesh = _E00B(this.m__E000, this.m__E002, AxisX, AxisY, AxisZ, ZSurfs);
		this.m__E001.sharedMesh = mesh;
		if (mesh == null)
		{
			Renderer.enabled = false;
		}
	}

	private _E899[] _E00A(WindowBreakingConfig.Crack _E000, Vector2 _E001, float _E002, float _E003)
	{
		Vector4 box = Box;
		box.x -= _E001.x;
		box.z -= _E001.x;
		box.y -= _E001.y;
		box.w -= _E001.y;
		float num = Random.Range(FirstShotRadius * 0.9f, FirstShotRadius * 1.1f);
		Vector2 vector = WindowBreakingConfig._E009(_E002) * _E003;
		for (int i = 0; i < _E000.Polygons.Length; i++)
		{
			WindowBreakingConfig.Polygon polygon = _E000.Polygons[i]._E001(box, vector);
			if (polygon.Points != null && polygon.Points.Length >= 3)
			{
				Vector2 center = Vector3.zero;
				Vector2[] points = polygon.Points;
				foreach (Vector2 vector2 in points)
				{
					center += vector2;
				}
				center /= (float)polygon.Points.Length;
				WindowBreakingConfig._E89B meshPiece = WindowBreakingConfig._E002(polygon.Points, NeedToSwap, UvMult, UvAdd + Vector2.Scale(_E001, UvMult), ZSurfs, EdgesWidth);
				_E899 obj = new _E899();
				obj.MeshPiece = meshPiece;
				obj.Center = center;
				obj.Stuck = center.magnitude > num;
				obj.Edge = polygon.Intersects;
				obj.Mass = polygon.Mass * MassMultyplier;
				WindowBreaker.m__E003.Add(obj);
			}
		}
		_E899[] result = WindowBreaker.m__E003.ToArray();
		WindowBreaker.m__E003.Clear();
		return result;
	}

	private static Mesh _E00B(_E899[] _E000, Vector2 _E001, int _E002, int _E003, int _E004, Vector2 _E005)
	{
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < _E000.Length; i++)
		{
			if (_E000[i].Stuck)
			{
				WindowBreakingConfig._E89B meshPiece = _E000[i].MeshPiece;
				num += meshPiece.Vertices.Length;
				num2 += meshPiece.Triangles.Length;
			}
		}
		if (num == 0)
		{
			return null;
		}
		int[] array = new int[num2];
		Vector3[] array2 = new Vector3[num];
		Vector3[] array3 = new Vector3[num];
		Vector2[] array4 = new Vector2[num];
		int num3 = 0;
		int num4 = 0;
		for (int j = 0; j < _E000.Length; j++)
		{
			if (_E000[j].Stuck)
			{
				WindowBreakingConfig._E89B meshPiece2 = _E000[j].MeshPiece;
				meshPiece2.Vertices.CopyTo(array2, num3);
				meshPiece2.Normals.CopyTo(array3, num3);
				meshPiece2.Uv.CopyTo(array4, num3);
				for (int k = 0; k < meshPiece2.Triangles.Length; k++)
				{
					array[num4++] = meshPiece2.Triangles[k] + num3;
				}
				num3 += meshPiece2.Vertices.Length;
			}
		}
		for (int l = 0; l < array2.Length; l++)
		{
			array2[l].x += _E001.x;
			array2[l].y += _E001.y;
		}
		float num5 = _E005.x + _E005.y;
		for (int m = 0; m < array2.Length; m++)
		{
			array2[m].z = num5 - array2[m].z;
		}
		for (int n = 0; n < array2.Length; n++)
		{
			WindowBreaker.m__E004[_E002] = array2[n].x;
			WindowBreaker.m__E004[_E003] = array2[n].y;
			WindowBreaker.m__E004[_E004] = array2[n].z;
			array2[n].x = WindowBreaker.m__E004[0];
			array2[n].y = WindowBreaker.m__E004[1];
			array2[n].z = WindowBreaker.m__E004[2];
		}
		for (int num6 = 0; num6 < array3.Length; num6++)
		{
			WindowBreaker.m__E004[_E002] = array3[num6].x;
			WindowBreaker.m__E004[_E003] = array3[num6].y;
			WindowBreaker.m__E004[_E004] = 0f - array3[num6].z;
			array3[num6].x = WindowBreaker.m__E004[0];
			array3[num6].y = WindowBreaker.m__E004[1];
			array3[num6].z = WindowBreaker.m__E004[2];
		}
		Mesh mesh = new Mesh();
		mesh.vertices = array2;
		mesh.triangles = array;
		mesh.normals = array3;
		mesh.uv = array4;
		return mesh;
	}

	public void _E00C(_E4DC _E000)
	{
		int num = Random.Range(0, BrokenWindow.Cracks.Length);
		_E003(BrokenWindow.Cracks[num], _E000.HitPoint, _E000.Direction, Random.value);
		if (FirstShotSoundBank != null)
		{
			float num2 = Vector3.Distance(_E6C3.Camera.transform.position, _E000.HitPoint);
			MonoBehaviourSingleton<BetterAudio>.Instance._E00C(_E000.HitPoint, FirstShotSoundBank, num2, FirstShotSoundVolume, -1f);
		}
	}

	public void _E00D(_E4DC _E000, int _E001)
	{
		Vector2 center = this.m__E000[_E001].Center;
		float num = Random.Range(ShotRadius * 0.9f, ShotRadius * 1.1f);
		_E899[] array = this.m__E000;
		foreach (_E899 obj in array)
		{
			if (obj.Stuck)
			{
				float num2 = (obj.Center - center).magnitude;
				if (obj.Edge)
				{
					num2 *= 1.5f;
				}
				if (num2 < num)
				{
					_E008(obj, _E001: true, _E000.HitPoint, _E000.Direction);
					obj.Stuck = false;
				}
			}
		}
		_E009();
	}

	public void _E00E(Vector3 _E000, int _E001)
	{
		if (!(this.m__E001.sharedMesh == null))
		{
			Bounds bounds = this.m__E001.sharedMesh.bounds;
			Vector3 position = bounds.center + Vector3.Scale(new Vector3(Random.Range(-0.5f, 0.5f), Random.Range(-0.5f, 0.5f), Random.Range(-0.5f, 0.5f)), bounds.extents);
			Vector3 hitPoint = base.transform.TransformPoint(position);
			_E4DC obj = new _E4DC
			{
				HitPoint = hitPoint,
				Direction = _E000
			};
			if (this.m__E000 == null)
			{
				_E00C(obj);
			}
			_E00F(obj, _E001);
		}
	}

	private void _E00F(_E4DC _E000, int _E001)
	{
		for (int i = 0; i < _E001; i++)
		{
			if (this.m__E000.Length == 0)
			{
				break;
			}
			_E00D(_E000, Random.Range(0, this.m__E000.Length));
		}
	}
}
