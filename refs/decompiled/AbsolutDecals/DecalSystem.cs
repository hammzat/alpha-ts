using System;
using System.Collections.Generic;
using EFT.Ballistics;
using UnityEngine;

namespace AbsolutDecals;

[Serializable]
[ExecuteInEditMode]
public class DecalSystem : MonoBehaviourSingleton<DecalSystem>
{
	public enum BakeResult
	{
		Unsuccess,
		BakedToSkinnedMesh,
		BakedToMesh
	}

	[Serializable]
	public class SingleDecal
	{
		public Material DecalMaterial;

		public int TileSheetRows = 1;

		public int TileSheetColumns = 1;

		public bool UseRandomScale = true;

		public Vector3 MaxScale = new Vector3(0.5f, 0.2f, 0.5f);

		public Vector3 MinScale = new Vector3(0.2f, 0.2f, 0.2f);

		public bool CanRotate = true;

		public MaterialType TypeOfMaterial;

		private bool _isPrecalculated;

		private Vector2[][] uvSet;

		public Vector3 _E000()
		{
			if (!UseRandomScale)
			{
				return MaxScale;
			}
			return Vector3.Lerp(MinScale, MaxScale, UnityEngine.Random.Range(0f, 1f));
		}

		public Vector2[] _E001()
		{
			if (TileSheetRows == 1 && TileSheetColumns == 1)
			{
				return new Vector2[4]
				{
					new Vector2(0f, 0f),
					new Vector2(0f, 1f),
					new Vector2(1f, 1f),
					new Vector2(1f, 0f)
				};
			}
			if (!_isPrecalculated)
			{
				_E002();
			}
			int num = UnityEngine.Random.Range(0, TileSheetColumns * TileSheetRows);
			return uvSet[num];
		}

		private void _E002()
		{
			int num = TileSheetRows * TileSheetColumns;
			uvSet = new Vector2[num][];
			float num2 = 1f / (float)TileSheetRows;
			float num3 = 1f / (float)TileSheetColumns;
			int i = 0;
			int num4 = 0;
			int num5 = 0;
			for (; i < num; i++)
			{
				float x = num2 * (float)num4;
				float x2 = num2 * (float)(num4 + 1);
				float y = num3 * (float)num5;
				float y2 = num3 * (float)(num5 + 1);
				uvSet[i] = new Vector2[4];
				ref Vector2 reference = ref uvSet[i][0];
				reference = new Vector2(x, y);
				ref Vector2 reference2 = ref uvSet[i][1];
				reference2 = new Vector2(x, y2);
				ref Vector2 reference3 = ref uvSet[i][2];
				reference3 = new Vector2(x2, y2);
				ref Vector2 reference4 = ref uvSet[i][3];
				reference4 = new Vector2(x2, y);
				num4++;
				if (num4 >= TileSheetRows)
				{
					num5++;
					num4 = 0;
				}
			}
			_isPrecalculated = true;
		}
	}

	private const string IgnoreProjectorTag = "DecalIgnore";

	private const int _maxUniqueDecalQueueCapasity = 20;

	public SingleDecal DefaultMaterial;

	public SingleDecal BloodOnWallsMaterial;

	public SingleDecal[] Decals;

	[SerializeField]
	private string bugaga;

	private List<Renderer> _renderers = new List<Renderer>();

	private List<Mesh> _meshes = new List<Mesh>();

	private List<_E867> _tmpMeshes = new List<_E867>();

	private List<Transform> _transforms = new List<Transform>();

	[SerializeField]
	private List<Renderer> _staticRenderers = new List<Renderer>();

	[SerializeField]
	private List<Mesh> _staticMeshes = new List<Mesh>();

	[SerializeField]
	private List<_E867> _staticTmpMeshes = new List<_E867>();

	[SerializeField]
	private List<Transform> _staticTransforms = new List<Transform>();

	public int count;

	private static List<SkinnedMeshRenderer> _skinnedMeshRenderers = new List<SkinnedMeshRenderer>();

	private static List<BoneWeight[]> _skinnedMeshBoneWeights = new List<BoneWeight[]>();

	private static List<Transform> _skinnedMeshTransforms = new List<Transform>();

	[SerializeField]
	private float _offset = 0.05f;

	[SerializeField]
	private string[] _ignoreProjectorTags;

	[SerializeField]
	private LayerMask _ingoreDecalsLayers = 0;

	[SerializeField]
	private int _maxDecalsOnSkinMesh = 3;

	private static _E867 _terrainMesh;

	private static GameObject _decalsParent;

	[SerializeField]
	private int MaxMeshVerticies = 60000;

	[SerializeField]
	private bool _includeTerrain = true;

	private static Dictionary<Material, List<MeshFilter>> _bakedMeshes = new Dictionary<Material, List<MeshFilter>>();

	private static Dictionary<Material, MeshFilter> _bakedReusableMeshes = new Dictionary<Material, MeshFilter>();

	private static Dictionary<MeshFilter, List<_E865>> _reusableMeshesProjectors = new Dictionary<MeshFilter, List<_E865>>();

	private static Dictionary<DecalProjector, _E865> _projectors = new Dictionary<DecalProjector, _E865>();

	private static Dictionary<DecalProjector, GameObject> _uniqueMeshes = new Dictionary<DecalProjector, GameObject>();

	private static Queue<GameObject> _uniqueMeshObjects = new Queue<GameObject>(20);

	private static Dictionary<SkinnedMeshRenderer, List<SkinnedMeshRenderer>> _skinnedDecals = new Dictionary<SkinnedMeshRenderer, List<SkinnedMeshRenderer>>();

	private static int _currentIndex = 1;

	public Action<List<Mesh>> OnAssetsReadyToSave;

	public static Action CallProjectors;

	private List<Mesh> _skinnedMeshes = new List<Mesh>();

	public GameObject ProjectorsParent { get; private set; }

	protected DecalSystem()
	{
	}

	public override void Awake()
	{
		base.Awake();
		count = _staticTmpMeshes.Count;
		_E002();
	}

	private void _E000()
	{
		OnDestroy(destroyProjectors: true);
	}

	public void Start()
	{
		_E01A();
	}

	public void _E001()
	{
		_E018();
		SkinnedMeshRenderer[] array = UnityEngine.Object.FindObjectsOfType<SkinnedMeshRenderer>();
		for (int i = 0; i < array.Length; i++)
		{
			if (!(array[i].sharedMesh == null))
			{
				_skinnedMeshRenderers.Add(array[i]);
				_skinnedMeshBoneWeights.Add(array[i].sharedMesh.boneWeights);
				_skinnedMeshTransforms.Add(array[i].transform);
			}
		}
	}

	public void _E002()
	{
		_E003(_E000: false);
	}

	public void _E003(bool _E000)
	{
		Renderer[] array = UnityEngine.Object.FindObjectsOfType<Renderer>();
		LODGroup[] array2 = UnityEngine.Object.FindObjectsOfType<LODGroup>();
		List<int> list = new List<int>();
		_E018();
		_E017();
		for (int i = 0; i < array2.Length; i++)
		{
			LOD[] lODs = array2[i].GetLODs();
			bool flag = false;
			if (lODs.Length == 1)
			{
				for (int j = 0; j < lODs[0].renderers.Length; j++)
				{
					flag = _E005(lODs[0].renderers[j], _E000);
				}
			}
			else if (lODs.Length > 1)
			{
				for (int k = 0; k < lODs[1].renderers.Length; k++)
				{
					flag = _E005(lODs[1].renderers[k], _E000);
				}
			}
			if (!flag)
			{
				continue;
			}
			for (int l = 0; l < lODs.Length; l++)
			{
				for (int m = 0; m < lODs[l].renderers.Length; m++)
				{
					if (!(lODs[l].renderers[m] == null))
					{
						list.Add(lODs[l].renderers[m].gameObject.GetInstanceID());
					}
				}
			}
		}
		for (int n = 0; n < array.Length; n++)
		{
			if (array[n].enabled && !list.Contains(array[n].gameObject.GetInstanceID()))
			{
				_E005(array[n], _E000);
			}
		}
		Terrain activeTerrain = Terrain.activeTerrain;
		TerrainData terrainData = null;
		if (activeTerrain != null && activeTerrain.transform != null && activeTerrain.terrainData != null)
		{
			terrainData = activeTerrain.terrainData;
			_terrainMesh = _E867._E002(terrainData, Terrain.activeTerrain.transform);
		}
		else
		{
			_includeTerrain = false;
		}
		GameObject gameObject = GameObject.Find(_E914._E000(94019));
		if (gameObject == null)
		{
			_decalsParent = new GameObject(_E914._E000(94019));
			_decalsParent.transform.position = Vector3.zero;
			_decalsParent.transform.rotation = Quaternion.identity;
		}
		else
		{
			_decalsParent = gameObject;
		}
		GameObject gameObject2 = GameObject.Find(_E914._E000(94030));
		if (gameObject2 == null)
		{
			ProjectorsParent = new GameObject(_E914._E000(94030));
			ProjectorsParent.transform.position = Vector3.zero;
			ProjectorsParent.transform.rotation = Quaternion.identity;
		}
		else
		{
			ProjectorsParent = gameObject2;
		}
		_transforms.AddRange(_staticTransforms);
		int num = _meshes.Count;
		_meshes.AddRange(_staticMeshes);
		_renderers.AddRange(_staticRenderers);
		for (int num2 = 0; num2 < _meshes.Count; num2++)
		{
			if (num2 < num)
			{
				_tmpMeshes.Add(new _E867(_meshes[num2]));
			}
			else
			{
				_tmpMeshes.Add(new _E867(_meshes[num2], _E001: true, _transforms[num2]));
			}
		}
	}

	public void _E004()
	{
		_E003(_E000: true);
	}

	private bool _E005(Renderer _E000, bool _E001)
	{
		int num = -1;
		if (_E000 == null)
		{
			return false;
		}
		if (_ignoreProjectorTags != null)
		{
			num = Array.IndexOf(_ignoreProjectorTags, _E000.gameObject.tag);
		}
		if (num != -1 || _E000.gameObject.tag == _E914._E000(94013) || (_E000.gameObject.layer & (int)_ingoreDecalsLayers) != 0)
		{
			return false;
		}
		SkinnedMeshRenderer component = _E000.GetComponent<SkinnedMeshRenderer>();
		if (component == null)
		{
			MeshFilter component2 = _E000.GetComponent<MeshFilter>();
			if (component2 == null)
			{
				return false;
			}
			if (_E000.gameObject.isStatic)
			{
				if (!_E001)
				{
					return false;
				}
				if (!Application.isPlaying)
				{
					_staticMeshes.Add(component2.sharedMesh);
				}
				else
				{
					_staticMeshes.Add(component2.mesh);
				}
				_staticRenderers.Add(_E000.GetComponent<Renderer>());
				_staticTransforms.Add(_E000.transform);
			}
			else
			{
				if (_E001)
				{
					return false;
				}
				if (component2.sharedMesh == null)
				{
					return false;
				}
				_meshes.Add(component2.sharedMesh);
				_transforms.Add(_E000.transform);
				_renderers.Add(_E000.GetComponent<Renderer>());
			}
		}
		else
		{
			if (_E001)
			{
				return false;
			}
			if (component.sharedMesh == null)
			{
				return false;
			}
			_skinnedMeshRenderers.Add(component);
			_skinnedMeshBoneWeights.Add(component.sharedMesh.boneWeights);
			_skinnedMeshTransforms.Add(component.transform);
			_skinnedMeshes.Add(component.sharedMesh);
		}
		return true;
	}

	public void _E006(GameObject _E000)
	{
		Renderer component = _E000.GetComponent<Renderer>();
		if (!(component == null))
		{
			_renderers.Add(component);
			_meshes.Add(_E000.GetComponent<MeshFilter>().sharedMesh);
			_tmpMeshes.Add(new _E867(_meshes[_meshes.Count - 1]));
			_transforms.Add(_E000.transform);
		}
	}

	public void _E007()
	{
		foreach (KeyValuePair<DecalProjector, _E865> projector in _projectors)
		{
			DecalProjector key = projector.Key;
			if (key.gameObject.activeSelf && key.CurrentState == DecalProjector.ProjectorState.Unbaked && !key.DontBakeInEditor && _E00B(key, _E001: false) != BakeResult.Unsuccess)
			{
				key.CurrentState = DecalProjector.ProjectorState.WaitingForSaveOnDisc;
			}
		}
		GameObject gameObject = GameObject.Find(_E914._E000(93993));
		if (gameObject == null)
		{
			gameObject = new GameObject(_E914._E000(93993));
			gameObject.transform.position = Vector3.zero;
			gameObject.transform.rotation = Quaternion.identity;
		}
		List<Mesh> list = new List<Mesh>();
		foreach (KeyValuePair<Material, List<MeshFilter>> bakedMesh in _bakedMeshes)
		{
			foreach (MeshFilter item in bakedMesh.Value)
			{
				GameObject gameObject2 = item.gameObject;
				gameObject2.transform.parent = gameObject.transform;
				list.Add(item.sharedMesh);
			}
		}
		foreach (KeyValuePair<Material, MeshFilter> bakedReusableMesh in _bakedReusableMeshes)
		{
			GameObject gameObject3 = bakedReusableMesh.Value.gameObject;
			gameObject3.transform.parent = gameObject.transform;
			list.Add(bakedReusableMesh.Value.sharedMesh);
		}
		_bakedMeshes = new Dictionary<Material, List<MeshFilter>>();
		_bakedReusableMeshes = new Dictionary<Material, MeshFilter>();
		List<DecalProjector> list2 = new List<DecalProjector>();
		foreach (KeyValuePair<DecalProjector, _E865> projector2 in _projectors)
		{
			if (projector2.Key.CurrentState == DecalProjector.ProjectorState.WaitingForSaveOnDisc)
			{
				projector2.Key.ResetState();
				list2.Add(projector2.Key);
				projector2.Key.gameObject.SetActive(value: false);
			}
		}
		if (OnAssetsReadyToSave != null)
		{
			OnAssetsReadyToSave(list);
		}
		foreach (DecalProjector item2 in list2)
		{
			_E019(item2);
		}
		_E003(_E000: false);
		if (CallProjectors != null)
		{
			CallProjectors();
		}
	}

	public SingleDecal _E008(MaterialType _E000)
	{
		if (_E000 == MaterialType.None)
		{
			return DefaultMaterial;
		}
		for (int i = 0; i < Decals.Length; i++)
		{
			if (Decals[i].TypeOfMaterial == _E000)
			{
				return Decals[i];
			}
		}
		return DefaultMaterial;
	}

	public void _E009(DecalProjector _E000)
	{
		if (!_projectors.ContainsKey(_E000))
		{
			_projectors.Add(_E000, new _E865
			{
				DecalProjector = _E000
			});
		}
	}

	public bool _E00A(DecalProjector _E000)
	{
		_E867 obj = _E014(_E000, _E001: false);
		if (obj != null && obj.IsSkinned)
		{
			BakeResult bakeResult = _E00D(obj, _E000);
			if (bakeResult == BakeResult.BakedToSkinnedMesh)
			{
				return true;
			}
			return false;
		}
		if (obj == null)
		{
			return false;
		}
		GameObject gameObject;
		MeshFilter meshFilter;
		MeshRenderer meshRenderer;
		if (_uniqueMeshObjects.Count > 0)
		{
			gameObject = _uniqueMeshObjects.Dequeue();
			meshFilter = gameObject.GetComponent<MeshFilter>();
			meshRenderer = gameObject.GetComponent<MeshRenderer>();
		}
		else
		{
			gameObject = new GameObject(_E914._E000(93983) + _E000.GetHashCode());
			gameObject.transform.parent = _decalsParent.transform;
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.rotation = Quaternion.identity;
			gameObject.tag = _E914._E000(94013);
			meshFilter = gameObject.AddComponent<MeshFilter>();
			meshRenderer = gameObject.AddComponent<MeshRenderer>();
		}
		meshFilter.sharedMesh = obj._E003();
		meshRenderer.sharedMaterial = _E000.Decal.DecalMaterial;
		_uniqueMeshes.Add(_E000, gameObject);
		gameObject.SetActive(value: true);
		return true;
	}

	public BakeResult _E00B(DecalProjector _E000, bool _E001)
	{
		Material decalMaterial = _E000.Decal.DecalMaterial;
		_E865 obj = _projectors[_E000];
		if (!_E001)
		{
			return _E010(decalMaterial, obj, _E000);
		}
		return _E00C(decalMaterial, obj, _E000);
	}

	private BakeResult _E00C(Material _E000, _E865 _E001, DecalProjector _E002)
	{
		_E867 obj = _E014(_E002, _E001: false);
		if (obj != null && obj.IsSkinned)
		{
			return _E00D(obj, _E002);
		}
		if (!_bakedReusableMeshes.ContainsKey(_E000))
		{
			if (!_E012(_E002, _E914._E000(93960), _E000, _E001, out var meshFilter, obj))
			{
				return BakeResult.Unsuccess;
			}
			_bakedReusableMeshes.Add(_E000, meshFilter);
			_reusableMeshesProjectors.Add(meshFilter, new List<_E865> { _E001 });
		}
		else
		{
			MeshFilter meshFilter2 = _bakedReusableMeshes[_E000];
			Mesh mesh = meshFilter2.sharedMesh;
			if (obj == null)
			{
				return BakeResult.Unsuccess;
			}
			int vertexCount = mesh.vertexCount;
			int vertexCount2 = obj.VertexCount;
			if (vertexCount + vertexCount2 >= MaxMeshVerticies)
			{
				List<_E865> list = _reusableMeshesProjectors[meshFilter2];
				float num = 0f;
				int i;
				for (i = 0; i < list.Count; i++)
				{
					Vector2 vertsStartEnd = list[i].VertsStartEnd;
					num += vertsStartEnd.y - vertsStartEnd.x;
					if (num >= (float)vertexCount2)
					{
						break;
					}
				}
				if (i == list.Count)
				{
					return BakeResult.Unsuccess;
				}
				List<_E865> list2 = new List<_E865>();
				for (int num2 = i; num2 >= 0; num2--)
				{
					mesh = _E85D._E000(list[num2].VertsStartEnd, list[num2].TrigsStartEnd, mesh);
					list2.Add(list[num2]);
					list[num2].DecalProjector.gameObject.SetActive(value: false);
					_E01B(list[num2], _projectors);
				}
				foreach (_E865 item in list2)
				{
					_projectors.Remove(item.DecalProjector);
					_reusableMeshesProjectors[meshFilter2].Remove(item);
				}
			}
			_E011(_E001, meshFilter2, mesh, obj);
			_reusableMeshesProjectors[meshFilter2].Add(_E001);
		}
		return BakeResult.BakedToMesh;
	}

	public BakeResult _E00D(_E867 _E000, DecalProjector _E001)
	{
		SkinnedMeshRenderer component = _E000.DecalTransform.GetComponent<SkinnedMeshRenderer>();
		component.bones = _E000.Bones;
		component.material = _E001.Decal.DecalMaterial;
		Mesh mesh = _E000._E003();
		mesh.RecalculateBounds();
		component.sharedMesh = _E000._E003();
		component.enabled = true;
		return BakeResult.BakedToSkinnedMesh;
	}

	public Transform _E00E(SkinnedMeshRenderer _E000, out bool _E001)
	{
		SkinnedMeshRenderer skinnedMeshRenderer;
		if (_skinnedDecals.ContainsKey(_E000))
		{
			foreach (SkinnedMeshRenderer item in _skinnedDecals[_E000])
			{
				if (!item.enabled)
				{
					_E001 = true;
					return item.transform;
				}
			}
			if (_skinnedDecals[_E000].Count >= _maxDecalsOnSkinMesh)
			{
				_E001 = false;
				return null;
			}
			skinnedMeshRenderer = _E00F(_E000);
			_skinnedDecals[_E000].Add(skinnedMeshRenderer);
			_E001 = true;
			return skinnedMeshRenderer.transform;
		}
		skinnedMeshRenderer = _E00F(_E000);
		_E001 = true;
		_skinnedDecals.Add(_E000, new List<SkinnedMeshRenderer> { skinnedMeshRenderer });
		return skinnedMeshRenderer.transform;
	}

	private SkinnedMeshRenderer _E00F(SkinnedMeshRenderer _E000)
	{
		GameObject gameObject = new GameObject(_E914._E000(94203) + _E000.name);
		gameObject.tag = _E914._E000(94013);
		SkinnedMeshRenderer skinnedMeshRenderer = gameObject.AddComponent<SkinnedMeshRenderer>();
		gameObject.transform.parent = _E000.transform.parent;
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localRotation = Quaternion.identity;
		skinnedMeshRenderer.enabled = false;
		return skinnedMeshRenderer;
	}

	private BakeResult _E010(Material _E000, _E865 _E001, DecalProjector _E002)
	{
		_E867 obj = _E014(_E002, _E001: false);
		if (obj != null && obj.IsSkinned)
		{
			return _E00D(obj, _E002);
		}
		if (!_bakedMeshes.ContainsKey(_E000))
		{
			if (!_E012(_E002, _E914._E000(93960), _E000, _E001, out var item, obj))
			{
				return BakeResult.Unsuccess;
			}
			_bakedMeshes.Add(_E000, new List<MeshFilter> { item });
		}
		else
		{
			List<MeshFilter> list = _bakedMeshes[_E000];
			MeshFilter meshFilter = list[list.Count - 1];
			Mesh sharedMesh = meshFilter.sharedMesh;
			if (obj == null)
			{
				return BakeResult.Unsuccess;
			}
			int vertexCount = sharedMesh.vertexCount;
			int vertexCount2 = obj.VertexCount;
			if (vertexCount + vertexCount2 < MaxMeshVerticies)
			{
				_E011(_E001, meshFilter, sharedMesh, obj);
			}
			else
			{
				_E012(_E002, _E914._E000(93960) + _currentIndex, _E000, _E001, out var item2, obj);
				list.Add(item2);
			}
		}
		return BakeResult.BakedToMesh;
	}

	private void _E011(_E865 _E000, MeshFilter _E001, Mesh _E002, _E867 _E003)
	{
		_E000.ParentMesh = _E001.sharedMesh;
		_E000.ParentFilter = _E001;
		int num = _E002.triangles.Length;
		int vertexCount = _E002.vertexCount;
		_E002 += _E003;
		_E000.TrigsStartEnd = new Vector2(num, _E002.triangles.Length);
		_E000.VertsStartEnd = new Vector2(vertexCount, _E002.vertexCount);
		_E001.sharedMesh = _E002;
		_E000.Index = _currentIndex;
		_currentIndex++;
	}

	private bool _E012(DecalProjector _E000, string _E001, Material _E002, _E865 _E003, out MeshFilter _E004, _E867 _E005 = null)
	{
		if (_E005 == null)
		{
			_E004 = null;
			return false;
		}
		Mesh mesh = _E005._E003();
		GameObject gameObject = new GameObject(_E001 + _E002.name + _E002.GetHashCode());
		gameObject.transform.parent = _decalsParent.transform;
		gameObject.tag = _E914._E000(94013);
		gameObject.transform.localPosition = Vector3.zero;
		_E004 = gameObject.AddComponent<MeshFilter>();
		MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
		_E004.mesh = mesh;
		meshRenderer.sharedMaterial = _E002;
		_E003.ParentMesh = mesh;
		_E003.ParentFilter = _E004;
		_E003.TrigsStartEnd = new Vector2(0f, mesh.triangles.Length);
		_E003.VertsStartEnd = new Vector2(0f, mesh.vertexCount);
		_E003.Index = _currentIndex;
		_currentIndex++;
		return true;
	}

	public void _E013(DecalProjector _E000)
	{
		if (_E000.CurrentState == DecalProjector.ProjectorState.BakedToUniqueMesh)
		{
			GameObject gameObject = _uniqueMeshes[_E000];
			_uniqueMeshes.Remove(_E000);
			_uniqueMeshObjects.Enqueue(gameObject);
			gameObject.SetActive(value: false);
		}
		else if (_E000.CurrentState != DecalProjector.ProjectorState.BakedInProjectorSpace && _projectors.ContainsKey(_E000))
		{
			_E865 obj = _projectors[_E000];
			MeshFilter parentFilter = obj.ParentFilter;
			if (parentFilter != null)
			{
				parentFilter.sharedMesh = _E85D._E000(obj.VertsStartEnd, obj.TrigsStartEnd, parentFilter.sharedMesh);
			}
			if (_E000.BakedInReusableMesh)
			{
				_reusableMeshesProjectors[obj.ParentFilter].Remove(obj);
			}
			_E01B(obj, _projectors);
		}
	}

	public _E867 _E014(DecalProjector _E000, bool _E001)
	{
		_E867 obj = _E866._E000(_E000, _skinnedMeshRenderers, _skinnedMeshBoneWeights, _skinnedMeshTransforms, null, _skinnedMeshes, _E000.Decal._E001(), _offset);
		if (obj != null)
		{
			return obj;
		}
		return _E864._E000(_E000, _E001, _terrainMesh, _renderers, _transforms, _meshes, _tmpMeshes, _offset, _E000.Decal._E001(), _includeTerrain);
	}

	public override void OnDestroy()
	{
		base.OnDestroy();
		OnDestroy(destroyProjectors: false);
	}

	private void _E015()
	{
		_bakedMeshes = new Dictionary<Material, List<MeshFilter>>();
		_bakedReusableMeshes = new Dictionary<Material, MeshFilter>();
		_reusableMeshesProjectors = new Dictionary<MeshFilter, List<_E865>>();
		_projectors = new Dictionary<DecalProjector, _E865>();
		_uniqueMeshes = new Dictionary<DecalProjector, GameObject>();
		_uniqueMeshObjects = new Queue<GameObject>();
		_projectors = new Dictionary<DecalProjector, _E865>();
		if (Application.isPlaying)
		{
			_E016();
		}
		_E017();
		_E018();
	}

	public void _E016()
	{
		Debug.Log(_E914._E000(94181));
		_staticTransforms = new List<Transform>();
		_staticRenderers = new List<Renderer>();
		_staticMeshes = new List<Mesh>();
		_staticTmpMeshes = new List<_E867>();
	}

	private void _E017()
	{
		_renderers = new List<Renderer>();
		_meshes = new List<Mesh>();
		_tmpMeshes = new List<_E867>();
		_transforms = new List<Transform>();
	}

	private void _E018()
	{
		_skinnedMeshRenderers = new List<SkinnedMeshRenderer>();
		_skinnedMeshBoneWeights = new List<BoneWeight[]>();
		_skinnedMeshTransforms = new List<Transform>();
	}

	private void OnDestroy(bool destroyProjectors)
	{
		List<DecalProjector> list = new List<DecalProjector>(_projectors.Keys);
		foreach (DecalProjector item in list)
		{
			if (item.CurrentState != DecalProjector.ProjectorState.Unbaked)
			{
				item.ResetState();
				_E019(item, _E001: true);
			}
			if (destroyProjectors)
			{
				UnityEngine.Object.Destroy(item.gameObject);
			}
		}
		_E015();
		if (_decalsParent != null)
		{
			UnityEngine.Object.Destroy(_decalsParent);
		}
		if (ProjectorsParent != null)
		{
			UnityEngine.Object.Destroy(ProjectorsParent);
		}
		GameObject gameObject = GameObject.Find(_E914._E000(94019));
		if (gameObject != null)
		{
			UnityEngine.Object.Destroy(gameObject);
		}
		GameObject gameObject2 = GameObject.Find(_E914._E000(94030));
		if (gameObject2 != null)
		{
			UnityEngine.Object.Destroy(gameObject2);
		}
		if (destroyProjectors && base.gameObject != null)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	public void _E019(DecalProjector _E000, bool _E001 = false)
	{
		if (!_projectors.ContainsKey(_E000))
		{
			return;
		}
		if (_E000.CurrentState == DecalProjector.ProjectorState.BakedToCommonMesh)
		{
			_E865 obj = _projectors[_E000];
			if (_E001)
			{
				Mesh sharedMesh = _E85D._E000(obj.VertsStartEnd, obj.TrigsStartEnd, obj.ParentFilter.sharedMesh);
				obj.ParentFilter.sharedMesh = sharedMesh;
				_E01B(obj, _projectors);
			}
			_projectors.Remove(_E000);
		}
		else if (_E000.CurrentState == DecalProjector.ProjectorState.BakedToUniqueMesh)
		{
			if (_uniqueMeshes.ContainsKey(_E000))
			{
				GameObject gameObject = _uniqueMeshes[_E000];
				if (_E001)
				{
					gameObject.GetComponent<MeshRenderer>().enabled = false;
				}
				_projectors.Remove(_E000);
			}
		}
		else
		{
			_projectors.Remove(_E000);
		}
	}

	public void _E01A()
	{
		DecalProjector[] array = UnityEngine.Object.FindObjectsOfType<DecalProjector>();
		DecalProjector[] array2 = array;
		foreach (DecalProjector decalProjector in array2)
		{
			_E009(decalProjector);
		}
	}

	private static void _E01B(_E865 _E000, Dictionary<DecalProjector, _E865> _E001)
	{
		Vector2 vector = new Vector2(_E000.TrigsStartEnd.y - _E000.TrigsStartEnd.x, _E000.TrigsStartEnd.y - _E000.TrigsStartEnd.x);
		Vector2 vector2 = new Vector2(_E000.VertsStartEnd.y - _E000.VertsStartEnd.x, _E000.VertsStartEnd.y - _E000.VertsStartEnd.x);
		MeshFilter parentFilter = _E000.ParentFilter;
		foreach (_E865 value in _E001.Values)
		{
			if (value.Index > 0 && value.Index > _E000.Index && value.ParentFilter == parentFilter)
			{
				value.TrigsStartEnd -= vector;
				value.VertsStartEnd -= vector2;
			}
		}
		_E000.TrigsStartEnd = -Vector3.one;
		_E000.VertsStartEnd = -Vector3.one;
		_E000.ParentFilter = null;
		_E000.ParentMesh = null;
		_E000.Index = -1;
	}
}
