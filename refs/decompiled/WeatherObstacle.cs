using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
[_E0CE(-100)]
public class WeatherObstacle : MonoBehaviour
{
	[HideInInspector]
	public Mesh Mesh;

	public static List<WeatherObstacle> Obstacles = new List<WeatherObstacle>();

	[ContextMenu("Awake")]
	private void Awake()
	{
		Mesh = _E000(base.gameObject);
		Obstacles.Add(this);
	}

	private static Mesh _E000(GameObject _E000)
	{
		MeshFilter[] componentsInChildren = _E000.GetComponentsInChildren<MeshFilter>();
		CombineInstance[] array = new CombineInstance[componentsInChildren.Length];
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			ref CombineInstance reference = ref array[i];
			reference = new CombineInstance
			{
				mesh = componentsInChildren[i].sharedMesh,
				transform = componentsInChildren[i].transform.localToWorldMatrix
			};
		}
		Mesh mesh = new Mesh();
		mesh.CombineMeshes(array, mergeSubMeshes: true, useMatrices: true);
		return mesh;
	}

	private void OnDestroy()
	{
		Obstacles.Remove(this);
	}
}
