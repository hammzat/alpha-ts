using System;
using UnityEngine;

public class SplinePrefabInstantiator : MonoBehaviour
{
	[Serializable]
	public class PrefabContainer
	{
		public GameObject Prefab;

		[Range(0f, 100f)]
		public float Probability;
	}

	public struct _E8CC
	{
		public Vector3 Position;

		public Vector3 Upward;

		public Vector3 Forward;

		public float Length;
	}

	public enum Flip
	{
		None,
		Flip180,
		Flip90
	}

	public SplinePrefabInstantiator Parent;

	public Vector3 ShiftRelativeToParent;

	public PrefabContainer[] Prefabs;

	public Vector3[] Positins = new Vector3[2]
	{
		Vector3.zero,
		Vector3.forward
	};

	public Vector3[] Normals = new Vector3[2]
	{
		Vector3.forward,
		Vector3.forward
	};

	public float DistanceBetweenPoints = 0.2f;

	public float Shift;

	public int Parts = 16;

	public bool PlaceBetweenPoints;

	public Vector3 EulerRotation;

	public bool HoldSplineRotation;

	public Vector3 RandomRotationEulers;

	public float Scale = 1f;

	public Vector3 RandomScale = Vector3.zero;

	public Flip FlipX;

	public Flip FlipY;

	public Flip FlipZ;

	public bool ProjectOnTerrain;

	public LayerMask Layer;

	public float CheckRange = 200f;

	public float TerrainOffset = 0.01f;

	protected Vector3 _transformPosition;

	protected Vector3 _parentFixPosition;

	public _E8CC[] QuantizedPoints;

	public event Action _E000;

	public event Action<Transform, _E8CC, int> _E001;
}
