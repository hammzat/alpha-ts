using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class HairRenderer : MonoBehaviour
{
	public enum DebugMode
	{
		DBG_NONE,
		DBG_OCCLUSION,
		DBG_GRAYMASK,
		DBG_MASKEDALBEDO,
		DBG_SPECULAR,
		DBG_LIGHTING,
		DBG_FLOW
	}

	public enum Mode
	{
		Original,
		StaticHeightBased,
		DynamicRadialDistance
	}

	private class _E8B4
	{
		private class _E8B5
		{
			public int i0;

			public int i1;

			public int i2;

			public _E8B5(int _E000, int _E001, int _E002)
			{
				i0 = _E000;
				i1 = _E001;
				i2 = _E002;
			}
		}

		private class _E8B6
		{
			public _E8B4 owner;

			public HashSet<int> indices;

			public HashSet<_E8B5> triangles;

			public _E8B6(_E8B4 _E000, _E8B5 _E001)
			{
				owner = _E000;
				indices = new HashSet<int>();
				triangles = new HashSet<_E8B5>();
				if (_E001 != null)
				{
					this._E000(_E001);
				}
			}

			public bool _E000(_E8B5 _E000)
			{
				if (triangles.Contains(_E000))
				{
					return false;
				}
				triangles.Add(_E000);
				indices.Add(_E000.i0);
				indices.Add(_E000.i1);
				indices.Add(_E000.i2);
				return true;
			}

			public bool _E001(_E8B6 _E000)
			{
				int num = 0;
				foreach (int index in _E000.indices)
				{
					if (indices.Contains(index))
					{
						if (++num >= 1)
						{
							break;
						}
						continue;
					}
					Vector3 vector = owner.m__E000[index];
					foreach (int index2 in indices)
					{
						Vector3 vector2 = owner.m__E000[index2];
						if (Vector3.SqrMagnitude(vector - vector2) <= 1.0000001E-06f && ++num >= 1)
						{
							goto end_IL_00c5;
						}
					}
					continue;
					end_IL_00c5:
					break;
				}
				if (num >= 1)
				{
					foreach (_E8B5 triangle in _E000.triangles)
					{
						this._E000(triangle);
					}
					return true;
				}
				return false;
			}
		}

		private struct _E8B7(int[] _E000, Vector3 _E001, float _E002)
		{
			public Vector3 centroid = _E001;

			public float layer = _E002;

			public int[] indices = _E000;
		}

		private Vector3[] m__E000;

		private Vector2[] m__E001;

		private Color[] m__E002;

		private _E8B7[] _E003;

		private uint[] _E004;

		public Color[] staticPatchColors;

		public int[] staticPatchIndices;

		public _E8B4(Vector3[] _E000, Vector2[] _E001, Color[] _E002, int[] _E003, Transform _E004, Transform[] _E005)
		{
			this.m__E000 = _E000;
			this.m__E001 = _E001;
			this.m__E002 = _E002;
			List<_E8B6> list = new List<_E8B6>
			{
				new _E8B6(this, new _E8B5(_E003[0], _E003[1], _E003[2]))
			};
			_E8B6 obj = list[0];
			int i = 3;
			for (int num = _E003.Length; i < num; i += 3)
			{
				_E8B6 obj2 = new _E8B6(this, new _E8B5(_E003[i], _E003[i + 1], _E003[i + 2]));
				if (!obj._E001(obj2))
				{
					list.Add(obj2);
					obj = obj2;
				}
			}
			staticPatchColors = new Color[_E000.Length];
			List<int> list2 = new List<int>();
			int num2 = 0;
			foreach (_E8B6 item in list)
			{
				foreach (_E8B5 triangle in item.triangles)
				{
					list2.Add(triangle.i0);
					list2.Add(triangle.i1);
					list2.Add(triangle.i2);
				}
				num2++;
			}
			staticPatchIndices = list2.ToArray();
			this._E004 = new uint[list.Count];
			this._E003 = new _E8B7[list.Count];
			int j = 0;
			for (int count = list.Count; j < count; j++)
			{
				_E8B6 obj3 = list[j];
				Vector3 zero = Vector3.zero;
				float num3 = float.MaxValue;
				foreach (int index in obj3.indices)
				{
					Vector3 vector = _E000[index];
					zero += vector;
					num3 = Mathf.Min(num3, _E004.TransformPoint(vector).y - _E004.position.y);
				}
				zero /= (float)obj3.indices.Count;
				int[] array = new int[obj3.triangles.Count * 3];
				int num4 = 0;
				foreach (_E8B5 triangle2 in obj3.triangles)
				{
					array[num4++] = triangle2.i0;
					array[num4++] = triangle2.i1;
					array[num4++] = triangle2.i2;
				}
				ref _E8B7 reference = ref this._E003[j];
				reference = new _E8B7(array, zero, num3);
			}
		}

		private void _E000(int _E000, int _E001, int _E002, int[] _E003)
		{
			float num = Mathf.Ceil((float)_E000 / 3f);
			float num2 = 2f * num;
			float num3 = _E001;
			Color color = default(Color);
			if (num3 <= num)
			{
				color.r = Mathf.Clamp01(num3 / num);
			}
			else if (num3 - num <= num)
			{
				color.g = Mathf.Clamp01((num3 - num) / num);
			}
			else
			{
				color.b = Mathf.Clamp01((num3 - num2) / num);
			}
			if (_E003 != null)
			{
				int i = 0;
				for (int num4 = _E003.Length; i < num4; i++)
				{
					staticPatchColors[_E003[i]] = color;
				}
			}
			else
			{
				staticPatchColors[_E002] = color;
			}
		}

		public void _E001()
		{
			int i = 0;
			for (int num = _E003.Length; i < num; i++)
			{
				_E8B7 obj = _E003[i];
				int[] indices = obj.indices;
				float num2 = 1f;
				float num3 = 0f;
				int j = 0;
				for (int num4 = indices.Length; j < num4; j++)
				{
					Vector2 vector = this.m__E001[indices[j]];
					num2 = Mathf.Min(num2, vector.y);
					num3 = Mathf.Max(num3, vector.y);
				}
				float num5 = 1f / (num3 - num2);
				float num6 = num2;
				int k = 0;
				for (int num7 = indices.Length; k < num7; k++)
				{
					int num8 = indices[k];
					float num9 = Mathf.Clamp01((this.m__E001[num8].y - num6) * num5);
					float num10 = num9 * num9;
					float num11 = num10 * num9;
					float a = ((this.m__E002.Length <= 0) ? 1f : this.m__E002[num8].a);
					ref Color reference = ref staticPatchColors[num8];
					reference = new Color(1f - num9, 1f - num10, 1f - num11, a);
				}
			}
		}

		public void _E002(Vector3 _E000, int[] _E001, float _E002)
		{
			int i = 0;
			for (int num = _E004.Length; i < num; i++)
			{
				_E8B7 obj = _E003[i];
				float num2 = obj.layer + Vector3.SqrMagnitude(_E000 - obj.centroid) * _E002;
				int num3 = Mathf.RoundToInt(Mathf.Clamp(num2 * 100f, 0f, 1048575f));
				_E004[i] = (uint)(((num3 & 0xFFFFF) << 20) | (i & 0xFFF));
			}
			Array.Sort(_E004);
			int j = 0;
			int num4 = _E004.Length;
			int num5 = 0;
			for (; j < num4; j++)
			{
				uint num6 = _E004[j] & 0xFFF;
				int[] indices = _E003[num6].indices;
				Array.Copy(indices, 0, _E001, num5, indices.Length);
				num5 += indices.Length;
			}
		}
	}

	public Renderer sourceRenderer;

	public Mode mode = Mode.StaticHeightBased;

	public bool useOpaquePass = true;

	public float opaqueAlphaRef = 0.8f;

	public bool frontWriteDepth;

	public float frontBackAlphaRef = 0.01f;

	public DebugMode debugMode;

	[HideInInspector]
	public Transform[] headSpheres;

	[HideInInspector]
	public Transform headShell;

	[HideInInspector]
	public float sortDistanceScale = 1f;

	private Mesh m__E000;

	private Mesh m__E001;

	private int[] m__E002;

	private MeshFilter m__E003;

	private _E8B4 m__E004;

	private Material m__E005;

	private Material _E006;

	private Material _E007;

	private void Awake()
	{
		debugMode = DebugMode.DBG_NONE;
		base.gameObject.layer = sourceRenderer.gameObject.layer;
		if (sourceRenderer is MeshRenderer)
		{
			this.m__E000 = ((MeshRenderer)sourceRenderer).GetComponent<MeshFilter>().sharedMesh;
		}
		else if (sourceRenderer is SkinnedMeshRenderer)
		{
			this.m__E000 = ((SkinnedMeshRenderer)sourceRenderer).sharedMesh;
		}
		else
		{
			Debug.LogError(_E914._E000(95308));
		}
		_E000();
		_E001();
		_E002();
		_E003();
		_E005();
	}

	private void _E000()
	{
		Vector3[] vertices = this.m__E000.vertices;
		Vector2[] uv = this.m__E000.uv;
		Color[] colors = this.m__E000.colors;
		int[] triangles = this.m__E000.triangles;
		this.m__E002 = new int[triangles.Length];
		this.m__E004 = new _E8B4(vertices, uv, colors, triangles, sourceRenderer.transform, headSpheres);
		this.m__E004._E001();
		this.m__E004._E002(Vector3.zero, this.m__E002, 0f);
		this.m__E001 = new Mesh();
		this.m__E001.vertices = vertices;
		this.m__E001.uv = uv;
		this.m__E001.normals = this.m__E000.normals;
		this.m__E001.tangents = this.m__E000.tangents;
		this.m__E001.colors = this.m__E004.staticPatchColors;
		this.m__E001.triangles = this.m__E002;
		this.m__E001.bindposes = this.m__E000.bindposes;
		this.m__E001.boneWeights = this.m__E000.boneWeights;
		this.m__E000.RecalculateBounds();
	}

	private void _E001()
	{
		Material sharedMaterial = sourceRenderer.sharedMaterial;
		this.m__E005 = new Material(sharedMaterial);
		this.m__E005.name = _E914._E000(95279);
		this.m__E005.renderQueue = 2450;
		this.m__E005.shaderKeywords = sharedMaterial.shaderKeywords;
		this.m__E005.DisableKeyword(_E914._E000(18707));
		this.m__E005.EnableKeyword(_E914._E000(20210));
		this.m__E005.SetInt(_E914._E000(92499), 1);
		this.m__E005.SetInt(_E914._E000(92505), 0);
		this.m__E005.SetInt(_E914._E000(95252), 1);
		this.m__E005.SetInt(_E914._E000(17682), 4);
		this.m__E005.SetInt(_E914._E000(90941), 0);
		_E006 = new Material(sharedMaterial);
		_E006.name = _E914._E000(95260);
		_E006.renderQueue = 2501;
		_E006.shaderKeywords = sharedMaterial.shaderKeywords;
		_E006.EnableKeyword(_E914._E000(18707));
		_E006.SetInt(_E914._E000(92499), 5);
		_E006.SetInt(_E914._E000(92505), 10);
		_E006.SetInt(_E914._E000(17682), 2);
		_E006.SetInt(_E914._E000(90941), 1);
		_E007 = new Material(sharedMaterial);
		_E007.name = _E914._E000(95243);
		_E007.renderQueue = 2502;
		_E007.shaderKeywords = sharedMaterial.shaderKeywords;
		_E007.EnableKeyword(_E914._E000(18707));
		_E007.SetInt(_E914._E000(92499), 5);
		_E007.SetInt(_E914._E000(92505), 10);
		_E007.SetInt(_E914._E000(17682), 2);
		_E007.SetInt(_E914._E000(90941), 2);
	}

	private void _E002()
	{
		this.m__E005.SetFloat(_E914._E000(20203), opaqueAlphaRef);
		_E007.SetInt(_E914._E000(95252), frontWriteDepth ? 1 : 0);
		_E006.SetInt(_E914._E000(95252), 0);
		_E007.SetFloat(_E914._E000(20203), frontBackAlphaRef);
		_E006.SetFloat(_E914._E000(20203), frontBackAlphaRef);
		if (frontBackAlphaRef > 0f)
		{
			_E007.EnableKeyword(_E914._E000(20210));
			_E006.EnableKeyword(_E914._E000(20210));
		}
		else
		{
			_E007.DisableKeyword(_E914._E000(20210));
			_E006.DisableKeyword(_E914._E000(20210));
		}
	}

	private void _E003()
	{
		Material[] array = new Material[3] { this.m__E005, _E006, _E007 };
		foreach (Material material in array)
		{
			string[] names = Enum.GetNames(typeof(DebugMode));
			foreach (string keyword in names)
			{
				material.DisableKeyword(keyword);
			}
			material.EnableKeyword(debugMode.ToString());
		}
	}

	private Material _E004(Material _E000)
	{
		GameObject gameObject = new GameObject(_E000.name);
		gameObject.layer = base.gameObject.layer;
		gameObject.transform.parent = base.transform;
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localRotation = Quaternion.identity;
		gameObject.transform.localScale = Vector3.one;
		Material material = _E000;
		if (sourceRenderer is MeshRenderer)
		{
			gameObject.AddComponent<MeshFilter>().sharedMesh = this.m__E001;
			MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
			meshRenderer.material = _E000;
			material = meshRenderer.material;
			meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
			meshRenderer.receiveShadows = true;
		}
		else
		{
			SkinnedMeshRenderer skinnedMeshRenderer = gameObject.AddComponent<SkinnedMeshRenderer>();
			skinnedMeshRenderer.rootBone = (sourceRenderer as SkinnedMeshRenderer).rootBone;
			skinnedMeshRenderer.bones = (sourceRenderer as SkinnedMeshRenderer).bones;
			skinnedMeshRenderer.material = _E000;
			material = skinnedMeshRenderer.material;
			skinnedMeshRenderer.sharedMesh = this.m__E001;
		}
		return material;
	}

	private void _E005()
	{
		foreach (object item in base.transform)
		{
			UnityEngine.Object.Destroy((item as Transform).gameObject);
		}
		sourceRenderer.enabled = false;
		if (useOpaquePass)
		{
			this.m__E005 = _E004(this.m__E005);
		}
		_E006 = _E004(_E006);
		_E007 = _E004(_E007);
	}

	private void OnValidate()
	{
		if (mode == Mode.DynamicRadialDistance)
		{
			Debug.LogWarning(_E914._E000(95473));
			mode = Mode.StaticHeightBased;
		}
		if ((bool)this.m__E000)
		{
			sortDistanceScale = Mathf.Clamp01(sortDistanceScale);
			opaqueAlphaRef = Mathf.Clamp(opaqueAlphaRef, 0f, 1.001f);
			frontBackAlphaRef = Mathf.Clamp(frontBackAlphaRef, 0f, 1.001f);
			_E002();
			_E003();
			_E005();
		}
	}

	private void LateUpdate()
	{
		if (!(Camera.current == null) && mode == Mode.DynamicRadialDistance)
		{
			Vector3 position = Camera.current.transform.position;
			Vector3 direction = headShell.transform.position - position;
			Ray ray = new Ray(position, direction);
			if (headShell.GetComponent<SphereCollider>().Raycast(ray, out var hitInfo, direction.magnitude))
			{
				this.m__E004._E002(base.transform.InverseTransformPoint(hitInfo.point), this.m__E002, sortDistanceScale);
				Debug.DrawLine(position, hitInfo.point, Color.red, 3f);
				this.m__E001.triangles = this.m__E002;
				this.m__E001.colors = this.m__E004.staticPatchColors;
			}
			else
			{
				Debug.LogWarning(_E914._E000(95602));
			}
		}
	}
}
