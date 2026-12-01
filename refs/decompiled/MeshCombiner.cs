using System.Collections.Generic;
using UnityEngine;

public class MeshCombiner : MonoBehaviour
{
	public Material[] Materials;

	private void Awake()
	{
		Renderer[] componentsInChildren = base.gameObject.GetComponentsInChildren<Renderer>();
		Material[] materials = Materials;
		foreach (Material material in materials)
		{
			_E000(componentsInChildren, base.transform, material);
		}
	}

	private static void _E000(Renderer[] _E000, Transform _E001, Material _E002)
	{
		int num = 0;
		Renderer renderer = null;
		List<CombineInstance> list = new List<CombineInstance>();
		foreach (Renderer renderer2 in _E000)
		{
			if (renderer2.enabled && !(renderer2.sharedMaterial != _E002))
			{
				renderer2.enabled = false;
				if (renderer == null)
				{
					renderer = renderer2;
				}
				MeshFilter component = renderer2.GetComponent<MeshFilter>();
				Mesh sharedMesh = component.sharedMesh;
				num += sharedMesh.vertexCount;
				if (num > 65535)
				{
					MeshCombiner._E001(list.ToArray(), _E001, renderer);
					list.Clear();
					num = sharedMesh.vertexCount;
				}
				list.Add(new CombineInstance
				{
					mesh = sharedMesh,
					transform = component.transform.localToWorldMatrix
				});
			}
		}
		if (list.Count > 0)
		{
			MeshCombiner._E001(list.ToArray(), _E001, renderer);
			list.Clear();
		}
	}

	private static void _E001(CombineInstance[] _E000, Transform _E001, Renderer _E002)
	{
		Mesh mesh = new Mesh();
		mesh.CombineMeshes(_E000, mergeSubMeshes: true, useMatrices: true);
		GameObject gameObject = new GameObject(_E914._E000(44275) + _E002.sharedMaterial.name);
		gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
		MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
		meshRenderer.sharedMaterial = _E002.sharedMaterial;
		meshRenderer.probeAnchor = _E002.probeAnchor;
		meshRenderer.receiveShadows = _E002.receiveShadows;
		meshRenderer.reflectionProbeUsage = _E002.reflectionProbeUsage;
		meshRenderer.shadowCastingMode = _E002.shadowCastingMode;
		gameObject.transform.position = Vector3.zero;
		gameObject.transform.parent = _E001;
	}
}
