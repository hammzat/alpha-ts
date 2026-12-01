using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class RoadSplineGenerator : MonoBehaviour
{
	[Serializable]
	public class Road
	{
		public RoadSplineGenerator Parent;

		public Vector3[] Positins;

		public Vector3[] Normals;

		public int Parts;

		public Vector3[] Optimized;

		public float[] OptimizedVals;

		public float Width = 2f;

		public int WidthParts = 4;

		public float[] WidthVals = new float[5] { 0f, 0.25f, 0.5f, 0.75f, 1f };

		public bool UseWidthVals;

		public float TexDensity = 1f;

		public float TexXDensity = 1f;

		public Vector4 Borders;

		public int LodsCount = 5;

		[SerializeField]
		private bool _hold;

		public int LastVertId;

		public bool UseCurve;

		public AnimationCurve WidthCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));

		public bool Hold
		{
			get
			{
				return _hold;
			}
			set
			{
				if (_hold != value)
				{
					_hold = value;
					if (value)
					{
						Vector3[] optimized = Parent._E009(this);
						float[] optimizedVals = Parent._E00B(this);
						_E00F(ref optimized, ref optimizedVals, Parent.Error, Parent.MaxOptimization);
						Optimized = optimized;
						OptimizedVals = optimizedVals;
					}
				}
			}
		}

		public void _E000(float _E000)
		{
			if (_hold)
			{
				Optimized = Parent._E00A(this);
			}
			else
			{
				Optimized = _E00D(Parent._E009(this), _E000, Parent.MaxOptimization);
			}
		}

		public int _E001()
		{
			int num = Optimized.Length - 1;
			return WidthParts * 6 * num;
		}

		public int _E002()
		{
			int num = Optimized.Length;
			return (WidthParts + 1) * num;
		}

		public void _E003(ref int _E000, ref int _E001, int[] _E002, Vector3[] _E003, Vector4[] _E004, Vector2[] _E005, Color32[] _E006, Color32[] _E007, float _E008)
		{
			Vector3[] optimized = Optimized;
			_E75C[] array = _E013(optimized);
			int num = _E000;
			if (_hold && _E007 != null)
			{
				int num2 = _E000 - num;
				for (int i = 0; i < num2; i++)
				{
					int num3 = i + num;
					int num4 = i + LastVertId;
					ref Color32 reference = ref _E006[num3];
					reference = _E007[num4];
				}
			}
			LastVertId = num;
			this._E005(array, WidthVals, ref _E000, ref _E001, _E002, _E003, _E004, _E005, _E006);
		}

		public float[] _E004()
		{
			int num = WidthParts - 1;
			float[] array = new float[num];
			float num2 = 1f / (float)(num + 1);
			float num3 = num2;
			for (int i = 0; i < num; i++)
			{
				array[i] = num3;
				num3 += num2;
			}
			return array;
		}

		private void _E005(_E75C[] _E000, float[] _E001, ref int _E002, ref int _E003, int[] _E004, Vector3[] _E005, Vector4[] _E006, Vector2[] _E007, Color32[] _E008)
		{
			float num = Width * 0.5f;
			int num2 = WidthParts + 1;
			int num3 = _E002;
			int num4 = _E003;
			Vector2 zero = Vector2.zero;
			float num5 = TexDensity / Width;
			float texXDensity = TexXDensity;
			for (int i = 0; i < _E000.Length; i++)
			{
				_E75C obj = _E000[i];
				Vector3 vector;
				Vector3 vector2;
				float num8;
				float num9;
				if (UseCurve)
				{
					float num6 = WidthCurve.Evaluate(zero.y);
					float num7 = Width * num6;
					vector = obj.Right * num7;
					vector2 = obj.Position + obj.Right * num7 * 0.5f;
					num8 = (1f + num6) * 0.5f * texXDensity;
					num9 = 0f - num6;
				}
				else
				{
					vector = obj.Right * Width;
					vector2 = obj.Position + obj.Right * num;
					num8 = 1f * texXDensity;
					num9 = -1f;
				}
				Vector4 vector3 = obj.Right;
				vector3.w = 1f;
				zero.x = num8;
				_E006[num3] = vector3;
				ref Vector3 reference = ref _E005[num3];
				reference = Parent._E008(vector2);
				_E007[num3] = zero;
				for (int j = 1; j < WidthParts; j++)
				{
					_E006[num3 + j] = vector3;
					ref Vector3 reference2 = ref _E005[num3 + j];
					reference2 = Parent._E008(vector2 - vector * _E001[j - 1]);
					zero.x = num8 + _E001[j - 1] * num9 * texXDensity;
					_E007[num3 + j] = zero;
				}
				_E006[num3 + WidthParts] = vector3;
				ref Vector3 reference3 = ref _E005[num3 + WidthParts];
				reference3 = Parent._E008(vector2 - vector);
				zero.x = num8 + num9 * texXDensity;
				_E007[num3 + WidthParts] = zero;
				zero.y += num5 * obj.NextDist;
				if (i != 0)
				{
					for (int k = 0; k < WidthParts; k++)
					{
						int num10 = num3 + k + 1;
						int num11 = num10 - num2;
						int num12 = num3 + k;
						int num13 = num12 - num2;
						int num14 = num4 + k * 6;
						_E004[num14] = num10;
						_E004[num14 + 1] = num11;
						_E004[num14 + 2] = num13;
						_E004[num14 + 3] = num13;
						_E004[num14 + 4] = num12;
						_E004[num14 + 5] = num10;
					}
					num4 += WidthParts * 6;
				}
				num3 += num2;
			}
			int num15 = _E000.Length * num2;
			float y = _E007[_E002 + num15 - 1].y;
			float num16 = y - Borders.y;
			float num17 = 1f - Borders.w;
			for (int l = 0; l < num15; l++)
			{
				Vector2 vector4 = _E007[l + _E002];
				float num18 = 1f;
				if (Borders.x != 0f && vector4.y < Borders.x)
				{
					num18 -= 1f - vector4.y / Borders.x;
				}
				else if (Borders.y != 0f && vector4.y > num16)
				{
					num18 -= 1f - (y - vector4.y) / Borders.y;
				}
				if (Borders.z != 0f && vector4.x < Borders.z)
				{
					num18 -= 1f - vector4.x / Borders.z;
				}
				else if (Borders.w != 0f && vector4.x > num17)
				{
					num18 -= 1f - (1f - vector4.x) / Borders.w;
				}
				byte a = (byte)(Mathf.Clamp01(num18) * 255f);
				ref Color32 reference4 = ref _E008[l + _E002];
				reference4 = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, a);
			}
			_E002 = num3;
			_E003 = num4;
		}
	}

	public struct _E75C
	{
		public Vector3 Position;

		public Vector3 Right;

		public float NextDist;
	}

	public Road[] Roads;

	public float Error = 0.05f;

	public int MaxOptimization = 16;

	public float TerrainOffset = 0.01f;

	public LayerMask Mask = -1;

	public bool SplitForLods;

	public float CullingRate;

	public bool LockGeneration;

	private MeshFilter m__E000;

	public Mesh Mesh;

	private RoadSplineRenderer m__E001;

	private Action m__E002;

	public event Action _E000
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			this.m__E002 = (Action)Delegate.Combine(this.m__E002, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			this.m__E002 = (Action)Delegate.Remove(this.m__E002, value);
		}
	}

	public Mesh _E000()
	{
		if (Mesh != null)
		{
			return Mesh;
		}
		Mesh = GetComponent<MeshFilter>().sharedMesh;
		return Mesh;
	}

	public void _E001()
	{
		if (LockGeneration || Roads == null || Roads.Length == 0)
		{
			return;
		}
		GetComponent<MeshRenderer>().enabled = !SplitForLods;
		if (SplitForLods)
		{
			Color32[] array = ((base.transform.childCount <= 0 && !(Mesh == null)) ? Mesh.colors32 : null);
			for (int i = 0; i < Roads.Length; i++)
			{
				_E003(i, array);
			}
			_E007();
			if (this.m__E002 != null)
			{
				this.m__E002();
			}
			return;
		}
		if (this.m__E000 == null)
		{
			this.m__E000 = GetComponent<MeshFilter>() ?? base.gameObject.AddComponent<MeshFilter>();
		}
		Mesh = this.m__E000.sharedMesh;
		int num = 0;
		int num2 = 0;
		Road[] roads = Roads;
		foreach (Road road in roads)
		{
			road.Parent = this;
			road._E000(Error);
			num += road._E001();
			num2 += road._E002();
		}
		int[] array2 = new int[num];
		Vector3[] array3 = new Vector3[num2];
		Vector3[] array4 = new Vector3[num2];
		Vector4[] array5 = new Vector4[num2];
		Vector2[] array6 = new Vector2[num2];
		Color32[] array7 = new Color32[num2];
		Color32[] array8 = ((!(Mesh == null)) ? Mesh.colors32 : null);
		if (base.transform.childCount > 0)
		{
			array8 = _E006();
			_E015(base.transform);
		}
		int num3 = 0;
		int num4 = 0;
		Road[] roads2 = Roads;
		foreach (Road road2 in roads2)
		{
			road2._E003(ref num4, ref num3, array2, array3, array5, array6, array7, array8, Error);
		}
		for (int l = 0; l < num2; l++)
		{
			ref Vector3 reference = ref array4[l];
			reference = Vector3.up;
		}
		if (Mesh == null)
		{
			this.m__E000.mesh = (Mesh = new Mesh
			{
				vertices = array3,
				normals = array4,
				tangents = array5,
				triangles = array2,
				uv = array6,
				colors32 = array7
			});
		}
		else
		{
			Mesh.Clear();
			Mesh.vertices = array3;
			Mesh.normals = array4;
			Mesh.tangents = array5;
			Mesh.triangles = array2;
			Mesh.uv = array6;
			Mesh.colors32 = array7;
		}
		Mesh.RecalculateBounds();
		Mesh.RecalculateNormals();
		if (this.m__E002 != null)
		{
			this.m__E002();
		}
	}

	private static void _E002(Vector2[] _E000, int _E001, int _E002, out int[] _E003, out int[] _E004)
	{
		float y = _E000[_E000.Length - 1].y;
		float num = y / (float)_E002;
		_E003 = new int[_E002];
		_E004 = new int[_E002];
		float num2 = 0f;
		int i = 0;
		int num3 = 0;
		for (; i < _E000.Length; i++)
		{
			int num4 = i * _E001;
			if (num4 >= _E000.Length)
			{
				break;
			}
			if (!(_E000[num4].y < num2))
			{
				_E003[num3++] = i;
				num2 += num;
				if (num3 == _E002)
				{
					break;
				}
			}
		}
		for (int j = 0; j < _E002; j++)
		{
			if (j == _E002 - 1)
			{
				_E004[j] = _E000.Length / _E001 - _E003[j] - 1;
			}
			else
			{
				_E004[j] = _E003[j + 1] - _E003[j];
			}
		}
	}

	public void _E003(int _E000, Color32[] _E001)
	{
		if (Roads == null || Roads.Length == 0)
		{
			return;
		}
		Road road = Roads[_E000];
		road.Parent = this;
		road._E000(Error);
		int num = road._E001();
		int num2 = road._E002();
		int[] array = new int[num];
		Vector3[] array2 = new Vector3[num2];
		Vector3[] array3 = new Vector3[num2];
		Vector4[] array4 = new Vector4[num2];
		Vector2[] array5 = new Vector2[num2];
		Color32[] array6 = new Color32[num2];
		if (_E001 == null)
		{
			_E001 = ((!road.Hold) ? null : _E004(_E000));
		}
		else if (!road.Hold)
		{
			_E001 = null;
		}
		int num3 = 0;
		int num4 = 0;
		road._E003(ref num4, ref num3, array, array2, array4, array5, array6, _E001, Error);
		for (int i = 0; i < num2; i++)
		{
			ref Vector3 reference = ref array3[i];
			reference = Vector3.up;
		}
		int num5 = road.WidthParts + 1;
		_E002(array5, num5, road.LodsCount, out var array7, out var array8);
		for (int j = 0; j < road.LodsCount; j++)
		{
			int num6 = array7[j];
			int num7 = array8[j];
			int num8 = num6 * road.WidthParts * 6;
			int num9 = num7 * road.WidthParts * 6;
			int num10 = num6 * num5;
			int num11 = (num7 + 1) * num5;
			int[] array9 = new int[num9];
			Vector3[] array10 = new Vector3[num11];
			Vector3[] array11 = new Vector3[num11];
			Vector4[] array12 = new Vector4[num11];
			Vector2[] array13 = new Vector2[num11];
			Color32[] array14 = new Color32[num11];
			for (int k = 0; k < num11; k++)
			{
				int num12 = num10 + k;
				ref Vector3 reference2 = ref array10[k];
				reference2 = array2[num12];
				ref Vector3 reference3 = ref array11[k];
				reference3 = array3[num12];
				ref Vector4 reference4 = ref array12[k];
				reference4 = array4[num12];
				ref Vector2 reference5 = ref array13[k];
				reference5 = array5[num12];
				ref Color32 reference6 = ref array14[k];
				reference6 = array6[num12];
			}
			for (int l = 0; l < num9; l++)
			{
				int num13 = num8 + l;
				array9[l] = array[num13] - num10;
			}
			Vector3 position = base.gameObject.transform.position;
			for (int m = 0; m < array10.Length; m++)
			{
				array10[m] += position;
			}
			Mesh mesh = new Mesh();
			mesh.vertices = array10;
			mesh.normals = array11;
			mesh.tangents = array12;
			mesh.triangles = array9;
			mesh.uv = array13;
			mesh.colors32 = array14;
			Mesh mesh2 = mesh;
			string text = _E914._E000(47333) + _E000 + _E914._E000(47343) + j + _E914._E000(10959);
			Transform transform = base.transform.Find(text);
			if (transform == null)
			{
				GameObject gameObject = new GameObject(text, typeof(MeshFilter), typeof(MeshRenderer), typeof(LODGroup), typeof(SplitRoadSpline));
				gameObject.GetComponent<SplitRoadSpline>()._E000(_E000, mesh2, GetComponent<MeshRenderer>().sharedMaterial, Matrix4x4.identity, Vector3.zero);
				gameObject.isStatic = base.gameObject.isStatic;
				transform = gameObject.transform;
				transform.parent = base.transform;
				transform.localPosition = Vector3.zero;
				MeshRenderer component = gameObject.GetComponent<MeshRenderer>();
				component.enabled = true;
			}
			Mesh mesh3 = new Mesh();
			mesh3.bounds = new Bounds(mesh2.bounds.center - position, mesh2.bounds.size);
			transform.GetComponent<MeshFilter>().sharedMesh = mesh3;
		}
	}

	private Color32[] _E004(int _E000)
	{
		Road road = Roads[_E000];
		int num = road._E002();
		Color32[] array = new Color32[num];
		int num2 = 0;
		_E005(_E000, array, ref num2);
		return array;
	}

	private void _E005(int _E000, Color32[] _E001, ref int _E002)
	{
		Road road = Roads[_E000];
		int num = road.WidthParts + 1;
		for (int i = 0; i < road.LodsCount; i++)
		{
			string text = _E914._E000(47333) + _E000 + _E914._E000(47343) + i + _E914._E000(10959);
			Transform transform = base.transform.Find(text);
			if (transform == null)
			{
				break;
			}
			Color32[] colors = transform.GetComponent<MeshFilter>().sharedMesh.colors32;
			int num2 = ((i != road.LodsCount - 1) ? (colors.Length - num) : colors.Length);
			for (int j = 0; j < num2; j++)
			{
				ref Color32 reference = ref _E001[_E002++];
				reference = colors[j];
			}
		}
	}

	public Color32[] _E006()
	{
		int num = 0;
		Road[] roads = Roads;
		foreach (Road road in roads)
		{
			num += road._E002();
		}
		Color32[] array = new Color32[num];
		int num2 = 0;
		for (int j = 0; j < Roads.Length; j++)
		{
			_E005(j, array, ref num2);
		}
		return array;
	}

	public void _E007()
	{
		LODGroup[] componentsInChildren = base.gameObject.GetComponentsInChildren<LODGroup>();
		LODGroup[] array = componentsInChildren;
		foreach (LODGroup lODGroup in array)
		{
			lODGroup.SetLODs(new LOD[1]
			{
				new LOD(CullingRate, new Renderer[1] { lODGroup.GetComponent<MeshRenderer>() })
			});
		}
	}

	public Vector3 _E008(Vector3 _E000)
	{
		Vector3 origin = _E000;
		origin.y += 100f;
		origin += base.transform.position;
		if (Physics.Raycast(origin, Vector3.down, out var hitInfo, 200f, Mask))
		{
			_E000 = hitInfo.point;
			_E000.y += TerrainOffset;
			_E000 -= base.transform.position;
		}
		return _E000;
	}

	public Vector3[] _E009(Road _E000)
	{
		int num = _E000.Parts + 1;
		int num2 = num * (_E000.Positins.Length - 1);
		num2 -= _E000.Positins.Length - 2;
		Vector3[] array = new Vector3[num2];
		float num3 = 1f / (float)_E000.Parts;
		Vector3[] positins = _E000.Positins;
		Vector3[] normals = _E000.Normals;
		int i = 1;
		int num4 = 0;
		for (; i < positins.Length; i++)
		{
			Vector3 vector = positins[i - 1];
			Vector3 vector2 = positins[i];
			Vector3 vector3 = normals[i - 1];
			Vector3 vector4 = normals[i];
			float num5 = 0f;
			int num6 = 0;
			while (num6 < num)
			{
				ref Vector3 reference = ref array[num4];
				reference = _E011(num5, vector, vector3, vector4, vector2);
				num5 += num3;
				num6++;
				num4++;
			}
			num4--;
		}
		for (int j = 0; j < array.Length; j++)
		{
			ref Vector3 reference2 = ref array[j];
			reference2 = _E008(array[j]);
		}
		return array;
	}

	public Vector3[] _E00A(Road _E000)
	{
		Vector3[] positins = _E000.Positins;
		Vector3[] normals = _E000.Normals;
		float[] optimizedVals = _E000.OptimizedVals;
		int num = optimizedVals.Length;
		Vector3[] array = new Vector3[num];
		for (int i = 0; i < num; i++)
		{
			int num2 = (int)optimizedVals[i];
			float num3 = optimizedVals[i] - (float)num2;
			Vector3 vector = positins[num2];
			Vector3 vector2 = positins[num2 + 1];
			Vector3 vector3 = normals[num2];
			Vector3 vector4 = normals[num2 + 1];
			ref Vector3 reference = ref array[i];
			reference = _E011(num3, vector, vector3, vector4, vector2);
		}
		for (int j = 0; j < array.Length; j++)
		{
			ref Vector3 reference2 = ref array[j];
			reference2 = _E008(array[j]);
		}
		return array;
	}

	public float[] _E00B(Road _E000)
	{
		int num = _E000.Parts + 1;
		int num2 = num * (_E000.Positins.Length - 1);
		num2 -= _E000.Positins.Length - 2;
		float[] array = new float[num2];
		float num3 = 1f / (float)_E000.Parts;
		int num4 = _E000.Positins.Length;
		int i = 1;
		int num5 = 0;
		for (; i < num4; i++)
		{
			float num6 = 0f;
			int num7 = 0;
			while (num7 < num)
			{
				array[num5] = (float)(i - 1) + num6;
				num6 += num3;
				num7++;
				num5++;
			}
			num5--;
		}
		array[array.Length - 1] -= 0.0001f;
		return array;
	}

	public static Vector3[] _E00C(Vector3 _E000, Vector3 _E001, Vector3 _E002, Vector3 _E003, int _E004)
	{
		int num = _E004 + 1;
		float num2 = 1f / (float)_E004;
		Vector3[] array = new Vector3[num];
		float num3 = 0f;
		for (int i = 0; i < num; i++)
		{
			ref Vector3 reference = ref array[i];
			reference = _E011(num3, _E000, _E002, _E003, _E001);
			num3 += num2;
		}
		return array;
	}

	private static Vector3[] _E00D(Vector3[] _E000, float _E001, int _E002)
	{
		LinkedList<Vector3> linkedList = new LinkedList<Vector3>(_E000);
		int num = 0;
		int num2 = int.MaxValue;
		while (linkedList.Count < num2 && num++ < _E002)
		{
			num2 = linkedList.Count;
			_E00E(linkedList, _E001);
			_E001 *= 0.5f;
		}
		_E000 = new Vector3[linkedList.Count];
		linkedList.CopyTo(_E000, 0);
		return _E000;
	}

	private static void _E00E(LinkedList<Vector3> _E000, float _E001)
	{
		LinkedListNode<Vector3> linkedListNode = _E000.First;
		while (linkedListNode.Next != null && linkedListNode.Next.Next != null)
		{
			Vector3 value = linkedListNode.Value;
			Vector3 value2 = linkedListNode.Next.Next.Value;
			Vector3 value3 = linkedListNode.Next.Value;
			Vector3 onNormal = value2 - value;
			Vector3 vector = value3 - value;
			Vector3 vector2 = Vector3.Project(vector, onNormal);
			float num = (vector - vector2).magnitude / onNormal.magnitude;
			if (num < _E001)
			{
				_E000.Remove(linkedListNode.Next);
			}
			linkedListNode = linkedListNode.Next;
		}
	}

	private static void _E00F(ref Vector3[] _E000, ref float[] _E001, float _E002, int _E003)
	{
		LinkedList<int> linkedList = new LinkedList<int>();
		for (int i = 0; i < _E000.Length; i++)
		{
			linkedList.AddLast(i);
		}
		int num = int.MaxValue;
		int num2 = 0;
		while (linkedList.Count < num && num2++ < _E003)
		{
			num = linkedList.Count;
			_E010(_E000, linkedList, _E002);
			_E002 *= 0.5f;
		}
		Vector3[] array = new Vector3[linkedList.Count];
		float[] array2 = new float[linkedList.Count];
		LinkedListNode<int> linkedListNode = linkedList.First;
		int num3 = 0;
		while (num3 < array.Length)
		{
			int value = linkedListNode.Value;
			ref Vector3 reference = ref array[num3];
			reference = _E000[value];
			array2[num3] = _E001[value];
			num3++;
			linkedListNode = linkedListNode.Next;
		}
		_E000 = array;
		_E001 = array2;
	}

	private static void _E010(Vector3[] _E000, LinkedList<int> _E001, float _E002)
	{
		LinkedListNode<int> linkedListNode = _E001.First;
		while (linkedListNode.Next != null && linkedListNode.Next.Next != null)
		{
			Vector3 vector = _E000[linkedListNode.Value];
			Vector3 vector2 = _E000[linkedListNode.Next.Next.Value];
			Vector3 vector3 = _E000[linkedListNode.Next.Value];
			Vector3 onNormal = vector2 - vector;
			Vector3 vector4 = vector3 - vector;
			Vector3 vector5 = Vector3.Project(vector4, onNormal);
			float num = (vector4 - vector5).magnitude / onNormal.magnitude;
			if (num < _E002)
			{
				_E001.Remove(linkedListNode.Next);
			}
			linkedListNode = linkedListNode.Next;
		}
	}

	public static Vector3 _E011(float _E000, Vector3 _E001, Vector3 _E002, Vector3 _E003, Vector3 _E004)
	{
		return _E012(_E000, _E001, _E002, _E003, _E004);
	}

	private static Vector3 _E012(float _E000, Vector3 _E001, Vector3 _E002, Vector3 _E003, Vector3 _E004)
	{
		float num = _E000 * _E000;
		float num2 = num * _E000;
		float num3 = 3f * num;
		float num4 = 2f * num2;
		return (num4 - num3 + 1f) * _E001 + (num2 - 2f * num + _E000) * _E002 + (num3 - num4) * _E004 + (num2 - num) * _E003;
	}

	public static _E75C[] _E013(Vector3[] _E000, bool _E001 = true)
	{
		int num = _E000.Length;
		int num2 = num - 1;
		_E75C[] array = new _E75C[num];
		Vector3[] array2 = new Vector3[num];
		Vector3[] array3 = new Vector3[num];
		ref Vector3 reference = ref array2[0];
		reference = (_E000[1] - _E000[0]).normalized;
		ref Vector3 reference2 = ref array2[num2];
		reference2 = (_E000[num2] - _E000[num2 - 1]).normalized;
		for (int i = 1; i < num2; i++)
		{
			ref Vector3 reference3 = ref array2[i];
			reference3 = (_E000[i + 1] - _E000[i - 1]).normalized;
		}
		for (int j = 0; j < num; j++)
		{
			ref Vector3 reference4 = ref array3[j];
			reference4 = _E014(array2[j]).normalized;
		}
		for (int k = 0; k < num; k++)
		{
			ref _E75C reference5 = ref array[k];
			reference5 = new _E75C
			{
				Position = _E000[k],
				Right = array3[k]
			};
		}
		float num3 = num - 1;
		if (_E001)
		{
			for (int l = 0; (float)l < num3; l++)
			{
				array[l].NextDist = Vector3.Distance(_E000[l], _E000[l + 1]);
			}
		}
		return array;
	}

	public static Vector3 _E014(Vector3 _E000)
	{
		return new Vector3(0f - _E000.z, 0f, _E000.x);
	}

	public static void _E015(Transform _E000)
	{
		if (_E000.childCount == 0)
		{
			return;
		}
		LinkedList<GameObject> linkedList = new LinkedList<GameObject>();
		foreach (Transform item in _E000)
		{
			linkedList.AddLast(item.gameObject);
		}
		foreach (GameObject item2 in linkedList)
		{
			UnityEngine.Object.DestroyImmediate(item2);
		}
	}
}
