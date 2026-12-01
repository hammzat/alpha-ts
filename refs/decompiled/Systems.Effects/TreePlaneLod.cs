using System.Collections.Generic;
using UnityEngine;

namespace Systems.Effects;

public class TreePlaneLod : MonoBehaviour
{
	private static LinkedList<TreePlaneLod> m__E000;

	private static TreePlaneLod[] m__E001;

	private static Vector3[] _E002;

	private static Vector3[] _E003;

	private static Vector4[] _E004;

	private static Vector2[] _E005;

	private static Vector2[] _E006;

	private static int[] _E007;

	private static Mesh _E008;

	private static Vector3 _E009;

	private static Vector3 _E00A;

	private static bool _E00B;

	public float Height;

	public float Width;

	public Material Mat;

	private int _E00C;

	static TreePlaneLod()
	{
		TreePlaneLod.m__E000 = new LinkedList<TreePlaneLod>();
		_E009 = Vector3.zero;
		_E00A = Vector3.zero;
		_E00B = false;
	}

	private void Awake()
	{
		TreePlaneLod.m__E000.AddLast(this);
	}

	private void Start()
	{
		if (_E00B)
		{
			return;
		}
		_E00B = true;
		int count = TreePlaneLod.m__E000.Count;
		TreePlaneLod.m__E001 = new TreePlaneLod[count];
		int num = 0;
		foreach (TreePlaneLod item in TreePlaneLod.m__E000)
		{
			TreePlaneLod.m__E001[num] = item;
			item._E00C = num++;
		}
		int num2 = count << 2;
		_E002 = new Vector3[num2];
		_E003 = new Vector3[num2];
		_E004 = new Vector4[num2];
		_E005 = new Vector2[num2];
		_E006 = new Vector2[num2];
		_E007 = new int[count * 6];
		int i = 0;
		int num3 = 0;
		for (; i < count; i++)
		{
			int num4 = i << 2;
			_E007[num3++] = num4;
			_E007[num3++] = num4 + 1;
			_E007[num3++] = num4 + 2;
			_E007[num3++] = num4 + 2;
			_E007[num3++] = num4 + 3;
			_E007[num3++] = num4;
		}
		int j = 0;
		int num5 = 0;
		for (; j < count; j++)
		{
			TreePlaneLod treePlaneLod = TreePlaneLod.m__E001[j];
			int num6 = num5++;
			int num7 = num5++;
			int num8 = num5++;
			int num9 = num5++;
			ref Vector2 reference = ref _E005[num6];
			reference = new Vector2(0f, 0f);
			ref Vector2 reference2 = ref _E005[num7];
			reference2 = new Vector2(0f, 1f);
			ref Vector2 reference3 = ref _E005[num8];
			reference3 = new Vector2(1f, 1f);
			ref Vector2 reference4 = ref _E005[num9];
			reference4 = new Vector2(1f, 0f);
			float y = ((!treePlaneLod.GetComponent<Renderer>().isVisible) ? 1f : 0f);
			ref Vector2 reference5 = ref _E006[num6];
			reference5 = new Vector2(0f - treePlaneLod.Width, y);
			ref Vector2 reference6 = ref _E006[num7];
			reference6 = new Vector2(0f - treePlaneLod.Width, y);
			ref Vector2 reference7 = ref _E006[num8];
			reference7 = new Vector2(treePlaneLod.Width, y);
			ref Vector2 reference8 = ref _E006[num9];
			reference8 = new Vector2(treePlaneLod.Width, y);
			Vector3 position = treePlaneLod.transform.position;
			Vector3 vector = new Vector3(position.x, position.y + treePlaneLod.Height, position.z);
			_E002[num6] = position;
			_E002[num7] = vector;
			_E002[num8] = vector;
			_E002[num9] = position;
			_E000(position);
		}
		Mesh mesh = new Mesh();
		mesh.vertices = _E002;
		mesh.normals = _E003;
		mesh.tangents = _E004;
		mesh.uv = _E005;
		mesh.uv2 = _E006;
		mesh.triangles = _E007;
		_E008 = mesh;
		_E008.MarkDynamic();
		_E008.bounds = new Bounds
		{
			min = _E009 - new Vector3(50f, 50f, 50f),
			max = _E00A + new Vector3(50f, 50f, 50f)
		};
		GameObject gameObject = new GameObject(_E914._E000(91382));
		gameObject.hideFlags = HideFlags.HideAndDontSave;
		MeshFilter meshFilter = gameObject.AddComponent<MeshFilter>();
		MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
		meshFilter.mesh = _E008;
		meshRenderer.sharedMaterial = Mat;
	}

	private static void _E000(Vector3 _E000)
	{
		if (_E000.x < _E009.x)
		{
			_E009.x = _E000.x;
		}
		if (_E000.y < _E009.y)
		{
			_E009.y = _E000.y;
		}
		if (_E000.z < _E009.z)
		{
			_E009.z = _E000.z;
		}
		if (_E000.x > _E00A.x)
		{
			_E00A.x = _E000.x;
		}
		if (_E000.y > _E00A.y)
		{
			_E00A.y = _E000.y;
		}
		if (_E000.z > _E00A.z)
		{
			_E00A.z = _E000.z;
		}
	}

	private static void _E001()
	{
		_E008.uv2 = _E006;
	}

	private void OnBecameVisible()
	{
		int num = _E00C << 2;
		ref Vector2 reference = ref _E006[num++];
		reference = new Vector2(0f - Width, 0f);
		ref Vector2 reference2 = ref _E006[num++];
		reference2 = new Vector2(0f - Width, 0f);
		ref Vector2 reference3 = ref _E006[num++];
		reference3 = new Vector2(Width, 0f);
		ref Vector2 reference4 = ref _E006[num];
		reference4 = new Vector2(Width, 0f);
		_E001();
	}

	private void OnBecameInvisible()
	{
		int num = _E00C << 2;
		ref Vector2 reference = ref _E006[num++];
		reference = new Vector2(0f - Width, 1f);
		ref Vector2 reference2 = ref _E006[num++];
		reference2 = new Vector2(0f - Width, 1f);
		ref Vector2 reference3 = ref _E006[num++];
		reference3 = new Vector2(Width, 1f);
		ref Vector2 reference4 = ref _E006[num];
		reference4 = new Vector2(Width, 1f);
		_E001();
	}
}
