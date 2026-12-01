using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class SpeedTreeTerrainProcessor : MonoBehaviour
{
	private class _E88C
	{
		public _E88D[][] LodsRenderers;

		public float[] CullingRates;

		public _E88C(LODGroup _E000)
		{
			LOD[] lODs = _E000.GetLODs();
			CullingRates = _E88C._E000(lODs);
			LodsRenderers = _E001(lODs);
			_E002(LodsRenderers, lODs);
		}

		private static float[] _E000(LOD[] _E000)
		{
			float[] array = new float[_E000.Length];
			for (int i = 0; i < _E000.Length; i++)
			{
				array[i] = _E000[i].screenRelativeTransitionHeight;
			}
			return array;
		}

		private static _E88D[][] _E001(LOD[] _E000)
		{
			_E88D[][] array = new _E88D[_E000.Length][];
			for (int i = 0; i < _E000.Length; i++)
			{
				LOD lOD = _E000[i];
				array[i] = new _E88D[lOD.renderers.Length];
				for (int j = 0; j < lOD.renderers.Length; j++)
				{
					array[i][j] = new _E88D(lOD.renderers[j]);
				}
			}
			return array;
		}

		private static void _E002(_E88D[][] _E000, LOD[] _E001)
		{
			Dictionary<Renderer, int> dictionary = new Dictionary<Renderer, int>();
			for (int i = 0; i < _E001.Length; i++)
			{
				LOD lOD = _E001[i];
				for (int j = 0; j < lOD.renderers.Length; j++)
				{
					if (dictionary.TryGetValue(lOD.renderers[j], out var value))
					{
						_E000[i][j].SameRendererLodNum = value;
					}
					else
					{
						dictionary.Add(lOD.renderers[j], i);
					}
				}
			}
		}
	}

	private class _E88D
	{
		public int VertexCount;

		public int SubMeshCount;

		public GameObject Prefab;

		public ObjType Type;

		public int SameRendererLodNum = -1;

		public Material[] Materials;

		private ShadowCastingMode m__E000;

		private bool m__E001;

		private bool m__E002;

		private ReflectionProbeUsage _E003;

		public _E88D(Renderer _E000)
		{
			MeshFilter component = _E000.GetComponent<MeshFilter>();
			Prefab = _E002(_E000);
			if (component == null)
			{
				Type = ObjType.Billboard;
				return;
			}
			Mesh sharedMesh = component.sharedMesh;
			VertexCount = sharedMesh.vertexCount;
			SubMeshCount = sharedMesh.subMeshCount;
			Materials = _E000.materials;
			this._E000(_E000);
			Type = ((!Materials[0].shader.name.Contains(_E914._E000(92032))) ? ObjType.Mesh : ObjType.SpeedTree);
			if (Type == ObjType.SpeedTree)
			{
				Material[] materials = Materials;
				foreach (Material material in materials)
				{
					material.shader = _E88B.SpeedTreeShader;
				}
			}
		}

		private void _E000(Renderer _E000)
		{
			this.m__E000 = _E000.shadowCastingMode;
			this.m__E001 = _E000.receiveShadows;
			this.m__E002 = _E000.useLightProbes;
			_E003 = _E000.reflectionProbeUsage;
		}

		public void _E001(Renderer _E000)
		{
			_E000.sharedMaterials = Materials;
			_E000.shadowCastingMode = this.m__E000;
			_E000.receiveShadows = this.m__E001;
			_E000.useLightProbes = this.m__E002;
			_E000.reflectionProbeUsage = _E003;
		}

		private static GameObject _E002(Renderer _E000)
		{
			GameObject gameObject = Object.Instantiate(_E000.gameObject);
			Component[] components = gameObject.GetComponents<Component>();
			Component[] array = components;
			foreach (Component component in array)
			{
				if (!(component is Transform) && !(component is Tree))
				{
					Object.DestroyImmediate(component);
				}
			}
			return gameObject;
		}
	}

	private enum ObjType
	{
		SpeedTree,
		Billboard,
		Mesh
	}

	public Terrain Terrain;

	public Shader SpeedTreeShader;

	public bool SpawnTerrainPrefabs;

	public Transform SpawnTarget;

	public bool CombineOrdinaryMeshes;

	public float CellSize = 50f;

	private void Start()
	{
		_E88B.SpeedTreeShader = SpeedTreeShader;
		List<LODGroup> list = new List<LODGroup>();
		Terrain.gameObject.GetComponentsInChildren(list);
		LODGroup[,][] array = _E000(Terrain, list, CellSize);
		Dictionary<int, _E88C> dictionary = _E001(list);
		_E005(array, dictionary);
		foreach (KeyValuePair<int, _E88C> item in dictionary)
		{
			_E88D[][] lodsRenderers = item.Value.LodsRenderers;
			foreach (_E88D[] array2 in lodsRenderers)
			{
				_E88D[] array3 = array2;
				foreach (_E88D obj in array3)
				{
					Object.DestroyImmediate(obj.Prefab);
				}
			}
		}
	}

	private void OnValidate()
	{
		if (!Application.isPlaying && SpawnTerrainPrefabs)
		{
			_E003(Terrain, SpawnTarget ?? Terrain.transform);
			SpawnTerrainPrefabs = false;
		}
	}

	private void OnDrawGizmosSelected()
	{
		if (!(Terrain == null))
		{
			TerrainData terrainData = Terrain.terrainData;
			Vector3 size = terrainData.size;
			int num = (int)(size.x / CellSize);
			int num2 = (int)(size.z / CellSize);
			Vector2 vector = new Vector2(size.x / (float)num, size.z / (float)num2);
			Vector3 position = Terrain.GetPosition();
			Vector3 vector2 = position + size;
			Gizmos.color = Color.red;
			float num3 = position.x;
			for (int i = 0; i < num; i++)
			{
				Gizmos.DrawLine(new Vector3(num3, position.y, position.z), new Vector3(num3, position.y, vector2.z));
				num3 += vector.x;
			}
			float num4 = position.z;
			for (int j = 0; j < num; j++)
			{
				Gizmos.DrawLine(new Vector3(position.x, position.y, num4), new Vector3(vector2.x, position.y, num4));
				num4 += vector.y;
			}
		}
	}

	private static LODGroup[,][] _E000(Terrain _E000, IEnumerable<LODGroup> _E001, float _E002)
	{
		TerrainData terrainData = _E000.terrainData;
		Vector3 size = terrainData.size;
		int num = (int)(size.x / _E002);
		int num2 = (int)(size.z / _E002);
		Vector2 vector = new Vector2(size.x / (float)num, size.z / (float)num2);
		Vector2 vector2 = new Vector2(1f / vector.x, 1f / vector.y);
		List<LODGroup>[,] array = new List<LODGroup>[num, num2];
		foreach (LODGroup item in _E001)
		{
			Vector3 localPosition = item.transform.localPosition;
			int num3 = (int)(localPosition.x * vector2.x);
			int num4 = (int)(localPosition.z * vector2.y);
			List<LODGroup> list = array[num3, num4] ?? (array[num3, num4] = new List<LODGroup>());
			list.Add(item);
		}
		LODGroup[,][] array2 = new LODGroup[num, num2][];
		for (int i = 0; i < num2; i++)
		{
			for (int j = 0; j < num; j++)
			{
				if (array[j, i] != null)
				{
					array2[j, i] = array[j, i].ToArray();
				}
			}
		}
		return array2;
	}

	private static Dictionary<int, _E88C> _E001(IEnumerable<LODGroup> _E000)
	{
		Dictionary<int, _E88C> dictionary = new Dictionary<int, _E88C>();
		foreach (LODGroup item in _E000)
		{
			int key = _E010(item);
			if (!dictionary.ContainsKey(key))
			{
				dictionary.Add(key, new _E88C(item));
			}
		}
		return dictionary;
	}

	public static void _E002(Terrain _E000)
	{
		Vector3 size = _E000.terrainData.size;
		TerrainData terrainData = _E000.terrainData;
		TreeInstance[] treeInstances = terrainData.treeInstances;
		TreePrototype[] treePrototypes = terrainData.treePrototypes;
		string text = string.Format(_E914._E000(92155), _E000.name);
		GameObject gameObject = GameObject.Find(text);
		if (gameObject != null)
		{
			Object.DestroyImmediate(gameObject);
		}
		gameObject = new GameObject(text);
		gameObject.transform.SetParent(_E000.transform.parent, worldPositionStays: false);
		gameObject.transform.localPosition = _E000.transform.localPosition;
		gameObject.transform.localScale = _E000.transform.localScale;
		gameObject.transform.localScale = _E000.transform.localScale;
		for (int i = 0; i < treeInstances.Length; i++)
		{
			TreeInstance treeInstance = treeInstances[i];
			GameObject prefab = treePrototypes[treeInstance.prototypeIndex].prefab;
			TreeInteractivePart component = prefab.GetComponent<TreeInteractivePart>();
			if (!(component == null) && !(component.InteractivePart == null))
			{
				if (component.InteractivePart.activeSelf)
				{
					Debug.LogError(_E914._E000(92125) + prefab.name + _E914._E000(92066));
					component.InteractivePart.SetActive(value: false);
				}
				GameObject gameObject2 = new GameObject(prefab.name);
				gameObject2.transform.localPosition = Vector3.Scale(treeInstance.position, size);
				gameObject2.transform.localRotation = Quaternion.AngleAxis(treeInstance.rotation * 57.29578f, Vector3.up);
				gameObject2.transform.localScale = new Vector3(treeInstance.widthScale, treeInstance.heightScale, treeInstance.widthScale);
				gameObject2.transform.SetParent(gameObject.transform, worldPositionStays: false);
				GameObject gameObject3 = Object.Instantiate(component.InteractivePart);
				gameObject3.name = component.InteractivePart.name;
				gameObject3.transform.localPosition = component.InteractivePart.transform.localPosition;
				gameObject3.transform.localRotation = component.InteractivePart.transform.localRotation;
				gameObject3.transform.localScale = component.InteractivePart.transform.localScale;
				gameObject3.transform.SetParent(gameObject2.transform, worldPositionStays: false);
				gameObject3.SetActive(value: true);
				TreeInteractive component2 = gameObject3.GetComponent<TreeInteractive>();
				if (component2 != null)
				{
					component2.Terrain = _E000;
					component2.InstanceIndex = i;
				}
			}
		}
		_E5BD._E00D(gameObject, _E001: true);
		if (gameObject.transform.childCount == 0)
		{
			Object.DestroyImmediate(gameObject);
		}
	}

	private static void _E003(Terrain _E000, Transform _E001)
	{
		TerrainData terrainData = _E000.terrainData;
		TreePrototype[] treePrototypes = terrainData.treePrototypes;
		TreeInstance[] treeInstances = terrainData.treeInstances;
		Vector3 size = terrainData.size;
		Vector3 position = _E000.GetPosition();
		TreeInstance[] array = treeInstances;
		for (int i = 0; i < array.Length; i++)
		{
			TreeInstance treeInstance = array[i];
			GameObject prefab = treePrototypes[treeInstance.prototypeIndex].prefab;
			Vector3 position2 = Vector3.Scale(treeInstance.position, size) + position;
			Quaternion rotation = Quaternion.AngleAxis(treeInstance.rotation * 57.29578f, Vector3.up);
			GameObject gameObject = (GameObject)Object.Instantiate(prefab, position2, rotation);
			gameObject.transform.localScale = Vector3.one * treeInstance.heightScale;
			gameObject.transform.parent = _E001;
		}
	}

	private static Dictionary<int, List<LODGroup>> _E004(LODGroup[] _E000)
	{
		Dictionary<int, List<LODGroup>> dictionary = new Dictionary<int, List<LODGroup>>();
		foreach (LODGroup lODGroup in _E000)
		{
			int key = _E010(lODGroup);
			if (!dictionary.TryGetValue(key, out var value))
			{
				dictionary.Add(key, value = new List<LODGroup>());
			}
			value.Add(lODGroup);
		}
		return dictionary;
	}

	private void _E005(LODGroup[,][] _E000, Dictionary<int, _E88C> _E001)
	{
		int length = _E000.GetLength(0);
		int length2 = _E000.GetLength(1);
		for (int i = 0; i < length2; i++)
		{
			for (int j = 0; j < length; j++)
			{
				if (_E000[j, i] != null)
				{
					_E006(_E000[j, i], _E001, _E914._E000(47330) + j + _E914._E000(26671) + i + _E914._E000(10959));
				}
			}
		}
	}

	private void _E006(LODGroup[] _E000, Dictionary<int, _E88C> _E001, string _E002)
	{
		Dictionary<int, List<LODGroup>> dictionary = _E004(_E000);
		foreach (KeyValuePair<int, List<LODGroup>> item in dictionary)
		{
			_E88C obj = _E001[item.Key];
			List<LODGroup> value = item.Value;
			LOD[][] array = new LOD[value.Count][];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = value[i].GetLODs();
			}
			List<Renderer>[] array2 = _E007(obj, array);
			foreach (LODGroup item2 in value)
			{
				Object.DestroyImmediate(item2.gameObject);
			}
			_E00E(array2, obj, _E002);
		}
	}

	private List<Renderer>[] _E007(_E88C _E000, LOD[][] _E001)
	{
		List<Renderer>[] array = new List<Renderer>[_E000.LodsRenderers.Length];
		for (int i = 0; i < _E000.LodsRenderers.Length; i++)
		{
			array[i] = new List<Renderer>();
			for (int j = 0; j < _E000.LodsRenderers[i].Length; j++)
			{
				_E88D obj = _E000.LodsRenderers[i][j];
				if (obj.SameRendererLodNum >= 0)
				{
					_E008(array, i, obj);
					continue;
				}
				switch (obj.Type)
				{
				case ObjType.Billboard:
					_E00B(array, _E001, i, j, obj);
					break;
				case ObjType.SpeedTree:
					_E00C(array, _E001, i, j, obj);
					break;
				case ObjType.Mesh:
					if (CombineOrdinaryMeshes)
					{
						_E00A(array, _E001, i, j, obj);
					}
					break;
				}
			}
		}
		return array;
	}

	private static void _E008(List<Renderer>[] _E000, int _E001, _E88D _E002)
	{
		List<Renderer> list = _E000[_E002.SameRendererLodNum];
		Material material = _E002.Materials[0];
		foreach (Renderer item in list)
		{
			if (item.sharedMaterial == material)
			{
				_E000[_E001].Add(item);
			}
		}
	}

	private static Mesh _E009(MeshFilter[] _E000, Vector3 _E001)
	{
		CombineInstance[] array = new CombineInstance[_E000.Length];
		int num = 0;
		foreach (MeshFilter meshFilter in _E000)
		{
			meshFilter.transform.position -= _E001;
			ref CombineInstance reference = ref array[num++];
			reference = new CombineInstance
			{
				mesh = meshFilter.mesh,
				transform = meshFilter.transform.localToWorldMatrix
			};
		}
		Mesh mesh = new Mesh();
		mesh.CombineMeshes(array, mergeSubMeshes: true, useMatrices: true);
		return mesh;
	}

	private void _E00A(List<Renderer>[] _E000, LOD[][] _E001, int _E002, int _E003, _E88D _E004)
	{
		MeshFilter[] array = new MeshFilter[_E001.Length];
		for (int i = 0; i < _E001.Length; i++)
		{
			LOD[] array2 = _E001[i];
			array[i] = array2[_E002].renderers[_E003].GetComponent<MeshFilter>();
		}
		Vector3 zero = Vector3.zero;
		MeshFilter[] array3 = array;
		foreach (MeshFilter meshFilter in array3)
		{
			zero += meshFilter.transform.position;
		}
		zero /= (float)array.Length;
		Mesh sharedMesh = _E009(array, zero);
		GameObject gameObject = new GameObject(_E914._E000(92061));
		gameObject.AddComponent<MeshFilter>().sharedMesh = sharedMesh;
		MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
		_E004._E001(meshRenderer);
		gameObject.transform.position = zero;
		gameObject.transform.parent = Terrain.transform;
		MeshFilter[] array4 = array;
		foreach (MeshFilter meshFilter2 in array4)
		{
			Object.Destroy(meshFilter2.gameObject);
		}
		_E000[_E002].Add(meshRenderer);
	}

	private static void _E00B(List<Renderer>[] _E000, LOD[][] _E001, int _E002, int _E003, _E88D _E004)
	{
		foreach (LOD[] array in _E001)
		{
			Renderer renderer = array[_E002].renderers[_E003];
			renderer.transform.parent = null;
			_E000[_E002].Add(renderer);
		}
	}

	private void _E00C(List<Renderer>[] _E000, LOD[][] _E001, int _E002, int _E003, _E88D _E004)
	{
		LinkedList<MeshFilter> linkedList = new LinkedList<MeshFilter>();
		int num = 0;
		foreach (LOD[] array in _E001)
		{
			num += _E004.VertexCount;
			if (num > 65535)
			{
				_E000[_E002].Add(_E00D(linkedList, _E004));
				linkedList.Clear();
				num = _E004.VertexCount;
			}
			linkedList.AddLast(array[_E002].renderers[_E003].GetComponent<MeshFilter>());
		}
		if (linkedList.Count > 0)
		{
			_E000[_E002].Add(_E00D(linkedList, _E004));
			linkedList.Clear();
		}
	}

	private MeshRenderer _E00D(LinkedList<MeshFilter> _E000, _E88D _E001)
	{
		Vector3 zero = Vector3.zero;
		foreach (MeshFilter item in _E000)
		{
			zero += item.transform.position;
		}
		zero /= (float)_E000.Count;
		Mesh sharedMesh = _E88B._E000(_E000, zero, _E001.SubMeshCount);
		GameObject gameObject = Object.Instantiate(_E001.Prefab);
		gameObject.AddComponent<MeshFilter>().sharedMesh = sharedMesh;
		MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
		_E001._E001(meshRenderer);
		gameObject.transform.position = zero;
		gameObject.transform.parent = Terrain.transform;
		foreach (MeshFilter item2 in _E000)
		{
			Object.Destroy(item2.gameObject);
		}
		return meshRenderer;
	}

	private void _E00E(List<Renderer>[] _E000, _E88C _E001, string _E002)
	{
		Vector3 zero = Vector3.zero;
		int num = 0;
		foreach (List<Renderer> list in _E000)
		{
			foreach (Renderer item in list)
			{
				zero += item.transform.position;
				num++;
			}
		}
		zero /= (float)num;
		GameObject gameObject = new GameObject(_E002);
		LODGroup lODGroup = gameObject.AddComponent<LODGroup>();
		Transform transform = gameObject.transform;
		transform.position = zero;
		transform.SetParent(Terrain.transform);
		foreach (List<Renderer> list2 in _E000)
		{
			foreach (Renderer item2 in list2)
			{
				item2.transform.SetParent(transform);
			}
		}
		_E00F(lODGroup, _E000, _E001.CullingRates);
	}

	private static void _E00F(LODGroup _E000, List<Renderer>[] _E001, float[] _E002)
	{
		LOD[] array = new LOD[_E001.Length];
		for (int i = 0; i < array.Length; i++)
		{
			Renderer[] renderers = _E001[i].ToArray();
			ref LOD reference = ref array[i];
			reference = new LOD(_E002[i], renderers);
		}
		_E000.SetLODs(array);
		_E000.fadeMode = LODFadeMode.CrossFade;
		_E000.animateCrossFading = true;
		_E000.size *= 0.3f;
	}

	private static int _E010(LODGroup _E000)
	{
		MeshFilter componentInChildren = _E000.GetComponentInChildren<MeshFilter>();
		if (componentInChildren == null)
		{
			return -1;
		}
		return componentInChildren.sharedMesh.GetInstanceID();
	}
}
