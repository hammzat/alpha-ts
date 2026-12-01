using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[DisallowMultipleComponent]
[_E0CE(-100)]
[ExecuteInEditMode]
public class StencilShadow : MonoBehaviour
{
	public Color Ambient = new Color(0f, 0f, 0f, 1f);

	public AmbientLight.CullingSettings Culling;

	public static HashSet<StencilShadow> Objects = new HashSet<StencilShadow>();

	[CompilerGenerated]
	private Mesh m__E000;

	public Mesh Mesh
	{
		[CompilerGenerated]
		get
		{
			return this.m__E000;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E000 = value;
		}
	}

	[ContextMenu("Awake")]
	[_E83E]
	public void Awake()
	{
		if (Culling != null)
		{
			Culling.Update();
		}
		Mesh = _E000(base.gameObject);
		if (base.isActiveAndEnabled && !Objects.Contains(this))
		{
			Objects.Add(this);
		}
	}

	private void OnEnable()
	{
		Awake();
	}

	private void OnDisable()
	{
		Objects.Remove(this);
	}

	private void OnValidate()
	{
		Awake();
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
		Objects.Remove(this);
	}
}
