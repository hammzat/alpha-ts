using System;
using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
[ExecuteInEditMode]
public class MeshProjector : MonoBehaviour
{
	private const float _E000 = 50f;

	private LayerMask _E001 = -1;

	[Range(0f, 1f)]
	[SerializeField]
	private float _offset = 0.05f;

	[SerializeField]
	private float _raycastOffset = 10f;

	[HideInInspector]
	public bool UpdateByTimer;

	[HideInInspector]
	public float UpdateTime = 2f;

	private Transform _E002;

	private MeshFilter _E003;

	private float _E004;

	public static Action<int> OnMeshUpdated;
}
