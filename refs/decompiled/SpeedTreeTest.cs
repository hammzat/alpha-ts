using UnityEngine;

public class SpeedTreeTest : MonoBehaviour
{
	public Shader BShader;

	private void Start()
	{
		MeshFilter[] componentsInChildren = GetComponentsInChildren<MeshFilter>();
		int subMeshCount = componentsInChildren[0].sharedMesh.subMeshCount;
		Mesh sharedMesh = _E88B._E000(componentsInChildren, Vector3.zero, subMeshCount);
		base.gameObject.AddComponent<MeshFilter>().sharedMesh = sharedMesh;
		Material[] sharedMaterials = componentsInChildren[0].GetComponent<Renderer>().sharedMaterials;
		base.gameObject.AddComponent<MeshRenderer>().sharedMaterials = sharedMaterials;
		Material[] array = sharedMaterials;
		foreach (Material material in array)
		{
			material.shader = BShader;
		}
		MeshFilter[] array2 = componentsInChildren;
		foreach (MeshFilter meshFilter in array2)
		{
			meshFilter.gameObject.SetActive(value: false);
		}
	}

	private static void _E000(Mesh[] _E000, Renderer _E001 = null)
	{
		for (int i = 0; i < _E000.Length; i++)
		{
			SpeedTreeTest._E001(_E000[i], _E914._E000(92046) + i, _E001, i);
		}
	}

	private static GameObject _E001(Mesh _E000, string _E001, Renderer _E002 = null, int _E003 = -1)
	{
		GameObject gameObject = new GameObject(_E001);
		gameObject.AddComponent<MeshFilter>().sharedMesh = _E000;
		MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
		if (_E002 != null)
		{
			if (_E003 == -1)
			{
				meshRenderer.sharedMaterials = _E002.sharedMaterials;
			}
			else
			{
				meshRenderer.sharedMaterial = _E002.sharedMaterials[_E003];
			}
		}
		return gameObject;
	}
}
