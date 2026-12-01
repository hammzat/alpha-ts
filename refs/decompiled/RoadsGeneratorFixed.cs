using System;
using UnityEngine;

public class RoadsGeneratorFixed : MonoBehaviour
{
	[Serializable]
	public class RoadPoint
	{
		public Transform Point;

		public float Width;

		[HideInInspector]
		public Vector3[] Points;

		[HideInInspector]
		public Vector3[] Normals;
	}

	[SerializeField]
	private Material _material;

	[SerializeField]
	private float _textureLength = 0.5f;

	[SerializeField]
	private float _offsetAmount = 0.1f;

	[SerializeField]
	private float _halfRaycastLength = 10f;

	[SerializeField]
	public int OneSideAdditionalPointsAmount;

	[SerializeField]
	private LayerMask _mask;

	[SerializeField]
	private RoadPoint[] _roadPoints = new RoadPoint[0];

	private int m__E000;

	private void Awake()
	{
		this.m__E000 = OneSideAdditionalPointsAmount * 2 + 1;
		_E000(_roadPoints);
		RoadPoint[] roadPoints = _roadPoints;
		foreach (RoadPoint roadPoint in roadPoints)
		{
			_E001(roadPoint, roadPoint.Point.right);
			Vector3[] points = roadPoint.Points;
			foreach (Vector3 start in points)
			{
				Debug.DrawRay(start, Vector3.up, Color.green, 900f);
			}
		}
		Mesh mesh = new Mesh();
		mesh.vertices = _E002(_roadPoints);
		mesh.triangles = _E003(mesh.vertices);
		mesh.normals = _E004(_roadPoints);
		RoadPoint[] roadPoints2 = _roadPoints;
		foreach (RoadPoint roadPoint2 in roadPoints2)
		{
			for (int l = 0; l < roadPoint2.Points.Length; l++)
			{
				Debug.DrawRay(roadPoint2.Points[l], roadPoint2.Normals[l], Color.yellow, 900f);
			}
		}
		mesh.uv = _E005(_roadPoints, mesh.vertexCount);
		GameObject gameObject = new GameObject(_E914._E000(47251));
		gameObject.transform.position = Vector3.zero;
		gameObject.transform.rotation = Quaternion.identity;
		gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
		MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
		meshRenderer.material = _material;
	}

	private void _E000(RoadPoint[] _E000)
	{
	}

	private void _E001(RoadPoint _E000, Vector3 _E001)
	{
		float num = _E000.Width / (float)(2 * OneSideAdditionalPointsAmount);
		_E000.Points = new Vector3[OneSideAdditionalPointsAmount * 2 + 1];
		_E000.Normals = new Vector3[_E000.Points.Length];
		ref Vector3 reference = ref _E000.Points[_E000.Points.Length / 2 + 1];
		reference = _E000.Point.position;
		for (int i = 0; i < OneSideAdditionalPointsAmount * 2 + 1; i++)
		{
			Vector3 origin = _E000.Point.position + _E001 * num * (i - OneSideAdditionalPointsAmount) + new Vector3(0f, _halfRaycastLength);
			if (Physics.Raycast(origin, Vector3.down, out var hitInfo, _halfRaycastLength * 2f, _mask))
			{
				ref Vector3 reference2 = ref _E000.Points[i];
				reference2 = hitInfo.point + new Vector3(0f, _offsetAmount);
				ref Vector3 reference3 = ref _E000.Normals[i];
				reference3 = hitInfo.normal;
				if (i > 0)
				{
					Debug.DrawLine(_E000.Points[i - 1], _E000.Points[i], Color.red, 150f);
				}
			}
		}
	}

	private Vector3[] _E002(RoadPoint[] _E000)
	{
		Vector3[] array = new Vector3[_roadPoints.Length * OneSideAdditionalPointsAmount * 2 + _roadPoints.Length];
		int num = OneSideAdditionalPointsAmount * 2 + 1;
		for (int i = 0; i < _E000.Length; i++)
		{
			for (int j = 0; j < num; j++)
			{
				ref Vector3 reference = ref array[i * num + j];
				reference = _E000[i].Points[j];
			}
		}
		return array;
	}

	private int[] _E003(Vector3[] _E000)
	{
		int[] array = new int[(_E000.Length - this.m__E000) * 6];
		for (int i = 0; i < _E000.Length - this.m__E000; i++)
		{
			if ((i + 1) % this.m__E000 != 0 || i == 0)
			{
				array[i * 6] = i;
				array[i * 6 + 1] = i + this.m__E000;
				array[i * 6 + 2] = i + 1;
				array[i * 6 + 3] = i + 1;
				array[i * 6 + 4] = i + this.m__E000;
				array[i * 6 + 5] = i + this.m__E000 + 1;
			}
		}
		return array;
	}

	private Vector3[] _E004(RoadPoint[] _E000)
	{
		Vector3[] array = new Vector3[_roadPoints.Length * OneSideAdditionalPointsAmount * 2 + _roadPoints.Length];
		int num = OneSideAdditionalPointsAmount * 2 + 1;
		for (int i = 0; i < _E000.Length; i++)
		{
			for (int j = 0; j < num; j++)
			{
				ref Vector3 reference = ref array[i * num + j];
				reference = _E000[i].Normals[j];
			}
		}
		return array;
	}

	private Vector2[] _E005(RoadPoint[] _E000, int _E001)
	{
		int num = 0;
		float x = 0f;
		float num2 = _E000[0].Width / (float)(this.m__E000 - 1) / _textureLength;
		Vector2[] array = new Vector2[_E001];
		int num3 = 0;
		for (int i = 0; i < _E001; i++)
		{
			if (i % this.m__E000 == 0 && i != 0)
			{
				num3 = 0;
				num++;
				num2 = _E000[num].Width / (float)(this.m__E000 - 1) / _textureLength;
				if (num < _E000.Length && i != 0)
				{
					float magnitude = (_E000[num - 1].Point.position - _E000[num].Point.position).magnitude;
					x = magnitude / _textureLength;
				}
			}
			ref Vector2 reference = ref array[i];
			reference = new Vector2(x, num2 * (float)num3);
			num3++;
		}
		return array;
	}
}
