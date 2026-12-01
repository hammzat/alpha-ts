using UnityEngine;

public class Shard : MonoBehaviour
{
	private MeshFilter m__E000;

	private MeshCollider m__E001;

	public Mesh Mesh => this.m__E000.mesh;

	private void Awake()
	{
		base.gameObject.AddComponent<MeshRenderer>();
		base.gameObject.AddComponent<Rigidbody>();
		this.m__E000 = base.gameObject.AddComponent<MeshFilter>();
		this.m__E001 = base.gameObject.AddComponent<MeshCollider>();
		this.m__E001.convex = true;
		this.m__E000.mesh = new Mesh();
		base.gameObject.SetActive(value: false);
	}

	internal void _E000()
	{
		base.transform.parent = null;
		base.gameObject.SetActive(value: true);
	}

	private void _E001(Vector3[] _E000, int[] _E001, Vector2[] _E002)
	{
		int num = 0;
		Vector3[] array = new Vector3[_E001.Length];
		Vector2[] array2 = new Vector2[_E001.Length];
		int[] array3 = new int[_E001.Length];
		for (int i = 0; i < _E001.Length; i += 3)
		{
			ref Vector3 reference = ref array[num];
			reference = _E000[_E001[i]];
			array3[num] = num;
			ref Vector2 reference2 = ref array2[num];
			reference2 = new Vector2(1f, 0f);
			int num2 = num + 1;
			ref Vector3 reference3 = ref array[num2];
			reference3 = _E000[_E001[i + 1]];
			array3[num2] = num2;
			ref Vector2 reference4 = ref array2[num2];
			reference4 = new Vector2(0f, 0f);
			int num3 = num2 + 1;
			ref Vector3 reference5 = ref array[num3];
			reference5 = _E000[_E001[i + 2]];
			array3[num3] = num3;
			ref Vector2 reference6 = ref array2[num3];
			reference6 = new Vector2(1f, 1f);
			num = num3 + 1;
		}
		Mesh.vertices = array;
		Mesh.triangles = array3;
		Mesh.uv = array2;
		Mesh.RecalculateNormals();
		this.m__E001.sharedMesh = Mesh;
		this._E000();
	}

	internal static Shard _E002(GameObject _E000, Vector3[] _E001, int[] _E002, Vector2[] _E003)
	{
		Shard nextShard = ShardPool.NextShard;
		if (nextShard == null)
		{
			Debug.LogError(_E914._E000(91625));
			return null;
		}
		nextShard.name = _E914._E000(91593);
		nextShard._E001(_E001, _E002, _E003);
		nextShard.GetComponent<Renderer>().material = _E000.GetComponent<Renderer>().material;
		if (_E000.GetComponent<Rigidbody>() != null)
		{
			nextShard.GetComponent<Rigidbody>().mass = _E000.GetComponent<Rigidbody>().mass;
			nextShard.GetComponent<Rigidbody>().velocity = _E000.GetComponent<Rigidbody>().velocity;
		}
		return nextShard;
	}
}
