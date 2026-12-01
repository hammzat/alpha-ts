using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using EFT.Ballistics;
using UnityEngine;
using UnityEngine.Rendering;

namespace DeferredDecals;

public class DeferredDecalRenderer : MonoBehaviour
{
	public class _E85F
	{
		private const int m__E000 = 10000;

		public int VertexCount;

		public Mesh Mesh;

		public Vector3[] Vertices;

		public Vector3[] Normals;

		public Vector4[] Tangents;

		public List<Vector4> Uvs0;

		public List<Vector4> Uvs1;

		public List<Vector4> Uvs2;

		private static int[] m__E001;

		private static int _E002;

		public _E85F(int _E000)
		{
			int num = _E000 * 24;
			Vertices = new Vector3[num];
			Normals = new Vector3[num];
			Tangents = new Vector4[num];
			Uvs0 = new List<Vector4>(num);
			Uvs1 = new List<Vector4>(num);
			Uvs2 = new List<Vector4>(num);
			for (int i = 0; i < num; i++)
			{
				Uvs0.Add(_E5BD.Vector4Zero);
				Uvs1.Add(_E5BD.Vector4Zero);
				Uvs2.Add(_E5BD.Vector4Zero);
			}
			if (_E85F.m__E001 == null || _E002 != _E000)
			{
				_E85F.m__E001 = new int[_E000 * 36];
				DeferredDecalMeshHelper._E000(_E85F.m__E001);
			}
			_E002 = _E000;
			Mesh = new Mesh();
			Mesh.MarkDynamic();
			this._E000();
			Mesh.triangles = _E85F.m__E001;
			Mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 10000f);
		}

		public void _E000()
		{
			Mesh.vertices = Vertices;
			Mesh.normals = Normals;
			Mesh.tangents = Tangents;
			Mesh.SetUVs(0, Uvs0);
			Mesh.SetUVs(1, Uvs1);
			Mesh.SetUVs(2, Uvs2);
		}

		public void _E001(int _E000, Vector3[] _E001, Vector4[] _E002, Vector3[] _E003, Vector4[] _E004, Vector4[] _E005, Vector4[] _E006)
		{
			for (int i = _E000; i < _E000 + 24; i++)
			{
				ref Vector3 reference = ref Vertices[i];
				reference = _E001[i - _E000];
				ref Vector4 reference2 = ref Tangents[i];
				reference2 = _E002[i - _E000];
				ref Vector3 reference3 = ref Normals[i];
				reference3 = _E003[i - _E000];
				Uvs0[i] = _E004[i - _E000];
				Uvs1[i] = _E005[i - _E000];
				Uvs2[i] = _E006[i - _E000];
			}
			this._E000();
		}
	}

	[Serializable]
	public class SingleDecal
	{
		public bool RandomizeRotation;

		[_E170(0f, 2f, -1f)]
		public Vector2 DecalSize = new Vector2(0.1f, 0.15f);

		[Range(1f, 10f)]
		public int TileSheetRows = 1;

		[Range(1f, 10f)]
		public int TileSheetColumns = 1;

		public MaterialType[] DecalMaterialType;

		public Material DecalMaterial;

		public Material DynamicDecalMaterial;

		[HideInInspector]
		public float TileUSize;

		[HideInInspector]
		public float TileVSize;
	}

	private class _E860
	{
		public CommandBuffer StaticDecalsBuffer;

		public CommandBuffer DynamicDecalsBuffer;

		public CullingGroup CullGroup;
	}

	private const int m__E000 = 15;

	private const float m__E001 = 0.4f;

	[SerializeField]
	[Range(0.001f, 3f)]
	private float _decalProjectorHeight = 0.5f;

	[Range(0.001f, 3f)]
	[SerializeField]
	private float _decalProjectorHeightForGrenade = 0.7f;

	[Range(1f, 1024f)]
	[SerializeField]
	private int _maxDecals = 500;

	[SerializeField]
	[Range(1f, 1024f)]
	private int _maxDynamicDecals = 500;

	[Range(1f, 1000f)]
	[SerializeField]
	private int _cullDistance = 100;

	[SerializeField]
	private SingleDecal[] _decals;

	[SerializeField]
	private SingleDecal _environmentBlood;

	[SerializeField]
	private SingleDecal _grenadeDecal;

	[SerializeField]
	private SingleDecal _genericDecal;

	[SerializeField]
	private Mesh _cube;

	private Dictionary<Material, _E85F> m__E002 = new Dictionary<Material, _E85F>();

	private Dictionary<MaterialType, SingleDecal> m__E003 = new Dictionary<MaterialType, SingleDecal>(default(_E5AE<MaterialType>));

	private int m__E004;

	private int m__E005;

	private int m__E006;

	private int m__E007;

	private Dictionary<Camera, _E860> m__E008 = new Dictionary<Camera, _E860>();

	private BoundingSphere[] m__E009;

	private int m__E00A;

	private int m__E00B;

	private List<DynamicDeferredDecalRenderer> m__E00C;

	private bool m__E00D;

	private bool m__E00E;

	private Vector4[] m__E00F;

	private Vector4[] m__E010;

	private Vector4[] m__E011;

	private Vector3[] _E012;

	private Vector3[] _E013;

	private Vector4[] _E014;

	private Transform _E015;

	private int _E016;

	private int _E017;

	private CommandBuffer _E018;

	private CommandBuffer _E019;

	private bool _E01A;

	private void Awake()
	{
		this.m__E005 = 24 * _maxDecals;
		this.m__E007 = Shader.PropertyToID(_E914._E000(47319));
		SingleDecal[] decals = _decals;
		foreach (SingleDecal singleDecal in decals)
		{
			MaterialType[] decalMaterialType = singleDecal.DecalMaterialType;
			foreach (MaterialType key in decalMaterialType)
			{
				this.m__E003.Add(key, singleDecal);
			}
		}
		this.m__E00C = new List<DynamicDeferredDecalRenderer>(_maxDynamicDecals);
		this.m__E009 = new BoundingSphere[_maxDynamicDecals];
		this.m__E00F = new Vector4[24];
		this.m__E010 = new Vector4[24];
		this.m__E011 = new Vector4[24];
		_E012 = new Vector3[24];
		_E013 = new Vector3[24];
		_E014 = new Vector4[24];
		_E015 = new GameObject(_E914._E000(94083)).transform;
		_E015.position = Vector3.zero;
		_E015.rotation = Quaternion.identity;
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Combine(Camera.onPreCull, new Camera.CameraCallback(_E009));
		Camera.onPreRender = (Camera.CameraCallback)Delegate.Combine(Camera.onPreRender, new Camera.CameraCallback(_E00A));
	}

	public void _E000(RaycastHit _E000, BallisticCollider _E001)
	{
		_E004(_E000.point, _E000.normal, _E001, _E003: false);
	}

	public void _E001(int _E000)
	{
		_maxDecals = _E000;
		this.m__E005 = 24 * _maxDecals;
		Material[] array = this.m__E002.Keys.ToArray();
		foreach (Material key in array)
		{
			this.m__E002[key] = new _E85F(this.m__E005);
		}
	}

	public void _E002(int _E000)
	{
		_maxDynamicDecals = _E000;
		foreach (DynamicDeferredDecalRenderer item in this.m__E00C)
		{
			UnityEngine.Object.Destroy(item.gameObject);
		}
		this.m__E00C.Clear();
	}

	public void _E003(Vector3 _E000, Vector3 _E001)
	{
		if (!this.m__E002.ContainsKey(_environmentBlood.DecalMaterial))
		{
			this.m__E00D = true;
			_E007(_environmentBlood);
		}
		_E006(_E000, _E001, this.m__E002[_environmentBlood.DecalMaterial], _environmentBlood, _decalProjectorHeight);
	}

	public void _E004(Vector3 _E000, Vector3 _E001, BallisticCollider _E002, bool _E003)
	{
		this.m__E006++;
		if (this.m__E006 > 15)
		{
			return;
		}
		MaterialType key = ((!(_E002 == null)) ? _E002.TypeOfMaterial : MaterialType.None);
		bool flag = _E002 == null || _E002.gameObject.isStatic;
		SingleDecal singleDecal = ((!this.m__E003.ContainsKey(key)) ? _genericDecal : this.m__E003[key]);
		if (_E003)
		{
			singleDecal = _grenadeDecal;
		}
		Material material = ((!flag) ? singleDecal.DynamicDecalMaterial : singleDecal.DecalMaterial);
		float num = ((!_E003) ? _decalProjectorHeight : _decalProjectorHeightForGrenade);
		if (flag)
		{
			if (!this.m__E002.ContainsKey(material))
			{
				_E007(singleDecal);
				this.m__E00D = true;
			}
			_E006(_E000, _E001, this.m__E002[material], singleDecal, num);
		}
		else
		{
			singleDecal.TileUSize = 1f / (float)singleDecal.TileSheetColumns;
			singleDecal.TileVSize = 1f / (float)singleDecal.TileSheetRows;
			_E005(_E000, _E001, _E002, singleDecal, material, num);
			this.m__E00E = true;
		}
	}

	private void _E005(Vector3 _E000, Vector3 _E001, BallisticCollider _E002, SingleDecal _E003, Material _E004, float _E005)
	{
		int num = this.m__E00A;
		GameObject gameObject = null;
		DynamicDeferredDecalRenderer dynamicDeferredDecalRenderer = null;
		if (this.m__E00C.Count >= _maxDynamicDecals)
		{
			num = this.m__E00C[0].CullingGroupSphereIndex;
			this.m__E00C[0]._E001();
			dynamicDeferredDecalRenderer = this.m__E00C[0];
			gameObject = dynamicDeferredDecalRenderer.gameObject;
			this.m__E00C.RemoveAt(0);
		}
		if (gameObject == null)
		{
			gameObject = new GameObject();
			dynamicDeferredDecalRenderer = gameObject.AddComponent<DynamicDeferredDecalRenderer>();
			GameObject gameObject2 = (dynamicDeferredDecalRenderer.GameObjectHelper = new GameObject());
			dynamicDeferredDecalRenderer.TransformHelper = gameObject2.transform;
			gameObject.transform.parent = _E015;
		}
		float num2 = UnityEngine.Random.Range(_E003.DecalSize.x, _E003.DecalSize.y);
		float num3 = num2 * 2f;
		float rad = Mathf.Sqrt(num2 * num2 + num2 * num2);
		ref BoundingSphere reference = ref this.m__E009[num];
		reference = new BoundingSphere(_E000, rad);
		gameObject.name = _E002.name + _E914._E000(93301) + Time.timeSinceLevelLoad;
		gameObject.transform.localScale = new Vector3(num3, _E005, num3);
		gameObject.transform.up = _E001;
		gameObject.transform.position = _E000;
		if (_E003.RandomizeRotation)
		{
			gameObject.transform.Rotate(Vector3.up, UnityEngine.Random.Range(0f, 359f), Space.Self);
		}
		int num4 = UnityEngine.Random.Range(0, _E003.TileSheetColumns);
		int num5 = UnityEngine.Random.Range(0, _E003.TileSheetRows);
		Vector4 vector = new Vector4((float)num5 * _E003.TileUSize, (float)num4 * _E003.TileVSize, (float)num5 * _E003.TileUSize + _E003.TileUSize, (float)num4 * _E003.TileVSize + _E003.TileVSize);
		dynamicDeferredDecalRenderer.GameObjectHelper.name = gameObject.name + _E914._E000(93309);
		dynamicDeferredDecalRenderer._E000(_E004, _cube, _E001, vector, _E003.TileSheetColumns != 1 || _E003.TileSheetRows != 1, num, _E011);
		dynamicDeferredDecalRenderer.TransformHelper.position = gameObject.transform.position;
		dynamicDeferredDecalRenderer.TransformHelper.rotation = gameObject.transform.rotation;
		dynamicDeferredDecalRenderer.TransformHelper.parent = _E002.transform;
		this.m__E00C.Add(dynamicDeferredDecalRenderer);
		this.m__E00B = Mathf.Min(this.m__E00B + 1, _maxDynamicDecals);
		if (this.m__E00B <= _maxDynamicDecals)
		{
			foreach (KeyValuePair<Camera, _E860> item in this.m__E008)
			{
				item.Value.CullGroup.SetBoundingSphereCount(this.m__E00B);
			}
		}
		this.m__E00A = (this.m__E00A + 1) % _maxDynamicDecals;
	}

	private void _E006(Vector3 _E000, Vector3 _E001, _E85F _E002, SingleDecal _E003, float _E004)
	{
		float value = UnityEngine.Random.Range(_E003.DecalSize.x, _E003.DecalSize.y);
		value = Mathf.Clamp(value, 0f, 0.4f);
		Vector3 vector = new Vector3(value, _E004, value);
		Vector3 normalized = _E001.normalized;
		float num = Mathf.Abs(Vector3.Dot(normalized, Vector3.up));
		Vector3 vector2 = Vector3.Cross(normalized, (!(num > 0.999f)) ? Vector3.up : Vector3.right).normalized;
		Vector3 vector3 = Vector3.Cross(normalized, vector2).normalized;
		if (_E003.RandomizeRotation)
		{
			Quaternion quaternion = Quaternion.AngleAxis(UnityEngine.Random.Range(0, 359), normalized);
			vector2 = quaternion * vector2;
			vector3 = quaternion * vector3;
		}
		_E012 = DeferredDecalMeshHelper._E002(_E012, _E000, vector, vector2, normalized, vector3);
		_E014 = DeferredDecalMeshHelper._E001(_E014, _E003);
		_E013._E00A(vector);
		this.m__E00F._E00A(new Vector4(vector2.x, vector2.y, vector2.z, _E000.x));
		this.m__E010._E00A(new Vector4(normalized.x, normalized.y, normalized.z, _E000.y));
		this.m__E011._E00A(new Vector4(vector3.x, vector3.y, vector3.z, _E000.z));
		_E002._E001(this.m__E004 * 24, _E012, _E014, _E013, this.m__E00F, this.m__E010, this.m__E011);
		this.m__E004 = (this.m__E004 + 1) % _maxDecals;
	}

	private void _E007(SingleDecal _E000)
	{
		_E000.TileUSize = 1f / (float)_E000.TileSheetColumns;
		_E000.TileVSize = 1f / (float)_E000.TileSheetRows;
		this.m__E002.Add(_E000.DecalMaterial, new _E85F(_maxDecals));
	}

	public void OnDisable()
	{
		_E008();
	}

	private void _E008()
	{
		foreach (KeyValuePair<Camera, _E860> item in this.m__E008)
		{
			if (item.Key != null)
			{
				item.Key.RemoveCommandBuffer(CameraEvent.BeforeLighting, item.Value.StaticDecalsBuffer);
				item.Key.RemoveCommandBuffer(CameraEvent.BeforeLighting, item.Value.DynamicDecalsBuffer);
				item.Value.CullGroup.Dispose();
				item.Value.CullGroup = null;
			}
		}
		this.m__E008.Clear();
	}

	public void _E009(Camera _E000)
	{
		if (!_E00E(_E000))
		{
			return;
		}
		_E018 = null;
		_E019 = null;
		_E01A = false;
		if (this.m__E008.ContainsKey(_E000))
		{
			_E018 = this.m__E008[_E000].StaticDecalsBuffer;
			_E019 = this.m__E008[_E000].DynamicDecalsBuffer;
		}
		else
		{
			_E018 = new CommandBuffer();
			_E018.name = _E914._E000(93285);
			_E000.AddCommandBuffer(CameraEvent.BeforeLighting, _E018);
			_E019 = new CommandBuffer();
			_E019.name = _E914._E000(93278);
			_E000.AddCommandBuffer(CameraEvent.BeforeLighting, _E019);
			_E01A = true;
			this.m__E008.Add(_E000, new _E860
			{
				StaticDecalsBuffer = _E018,
				DynamicDecalsBuffer = _E019,
				CullGroup = new CullingGroup()
			});
			this.m__E008[_E000].CullGroup.targetCamera = _E000;
			this.m__E008[_E000].CullGroup.SetBoundingSpheres(this.m__E009);
		}
		if (this.m__E00D || _E01A)
		{
			if (_E016 == 0)
			{
				StartCoroutine(_E00F());
			}
			_E016++;
			_E00B(_E018, _E000, _E00D);
		}
	}

	public void _E00A(Camera _E000)
	{
		if (_E00E(_E000) && (this.m__E00E || _E01A))
		{
			if (_E017 == 0)
			{
				StartCoroutine(_E010());
			}
			_E017++;
			_E00B(_E019, _E000, _E00C);
		}
	}

	private void _E00B(CommandBuffer _E000, Camera _E001, Action<Camera, CommandBuffer> _E002)
	{
		_E000.Clear();
		_E000.GetTemporaryRT(this.m__E007, -1, -1);
		_E000.Blit(BuiltinRenderTextureType.GBuffer2, this.m__E007);
		_E000.SetRenderTarget(new RenderTargetIdentifier[4]
		{
			BuiltinRenderTextureType.GBuffer0,
			BuiltinRenderTextureType.GBuffer1,
			BuiltinRenderTextureType.GBuffer2,
			(!_E001.hdr) ? BuiltinRenderTextureType.GBuffer3 : BuiltinRenderTextureType.CameraTarget
		}, BuiltinRenderTextureType.CameraTarget);
		_E002(_E001, _E000);
		_E000.ReleaseTemporaryRT(this.m__E007);
	}

	private void Update()
	{
		this.m__E006 = 0;
	}

	private void _E00C(Camera _E000, CommandBuffer _E001)
	{
		foreach (DynamicDeferredDecalRenderer item in this.m__E00C)
		{
			if (this.m__E008[_E000].CullGroup.GetDistance(item.CullingGroupSphereIndex) < _cullDistance)
			{
				_E001.DrawMesh(_cube, item.ModelMatrix, item.DecalMaterial);
			}
		}
	}

	private void _E00D(Camera _E000, CommandBuffer _E001)
	{
		foreach (KeyValuePair<Material, _E85F> item in this.m__E002)
		{
			_E001.DrawMesh(item.Value.Mesh, Matrix4x4.identity, item.Key);
		}
	}

	private bool _E00E(Camera _E000)
	{
		if (_E000 == null || !EFTHardSettings.Instance.DEFERRED_DECALS_ENABLED)
		{
			return false;
		}
		if (!_E000.isActiveAndEnabled)
		{
			return false;
		}
		bool flag = _E000.name.Contains(_E914._E000(47294));
		if (_E000.renderingPath != RenderingPath.DeferredShading && !flag)
		{
			return false;
		}
		if ((!(_E6C3.Camera != null) || !(_E6C3.Camera == _E000)) && !flag)
		{
			return false;
		}
		if (this.m__E002.Count == 0 && this.m__E00C.Count == 0)
		{
			return false;
		}
		return true;
	}

	public IEnumerator _E00F()
	{
		yield return new WaitForEndOfFrame();
		_E016 = 0;
		this.m__E00D = false;
	}

	public IEnumerator _E010()
	{
		yield return new WaitForEndOfFrame();
		_E017 = 0;
		this.m__E00E = false;
	}

	private void _E011()
	{
		this.m__E00E = true;
	}

	private void OnDestroy()
	{
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Remove(Camera.onPreCull, new Camera.CameraCallback(_E009));
		Camera.onPreRender = (Camera.CameraCallback)Delegate.Remove(Camera.onPreRender, new Camera.CameraCallback(_E00A));
		_E008();
	}
}
