using UnityEngine;
using UnityEngine.Rendering;

public class SnowFlakes : MonoBehaviour
{
	private const int m__E000 = 16383;

	private const int m__E001 = 8191;

	private const int m__E002 = 4095;

	public float CloseSize;

	public float FarSize;

	public Material Close;

	public Material Far;

	private MeshRenderer[] m__E003;

	private bool _E004;

	private bool _E005;

	private string _E000(string _E000, object _E001)
	{
		return string.Format(_E914._E000(94385), _E000, _E001);
	}

	private void Start()
	{
		_E005 = SystemInfo.systemMemorySize < 2000;
		if (!_E005)
		{
			this.m__E003 = new MeshRenderer[4];
			this.m__E003[0] = _E002(8191, Close);
			this.m__E003[1] = _E002(16383, Close);
			this.m__E003[2] = _E002(16383, Far);
			this.m__E003[3] = _E002(16383, Far);
		}
		else
		{
			this.m__E003 = new MeshRenderer[2];
			this.m__E003[0] = _E002(8191, Close);
			this.m__E003[1] = _E002(16383, Close);
		}
		_E8A7._E000 += _E001;
		_E001();
	}

	private void _E001()
	{
		Close.SetVector(_E914._E000(93914), new Vector2((float)Screen.height / (float)Screen.width, 1f) * CloseSize);
		Far.SetVector(_E914._E000(93914), new Vector2((float)Screen.height / (float)Screen.width, 1f) * FarSize);
	}

	private void Update()
	{
	}

	private MeshRenderer _E002(int _E000, Material _E001)
	{
		GameObject gameObject = new GameObject(_E914._E000(94372) + _E000 + _E914._E000(7275));
		gameObject.transform.parent = base.transform;
		gameObject.AddComponent<MeshFilter>().mesh = _E003(_E000);
		MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
		meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
		meshRenderer.material = _E001;
		return meshRenderer;
	}

	private static Mesh _E003(int _E000)
	{
		int num = _E000 << 2;
		Vector3[] array = new Vector3[num];
		Vector4[] array2 = new Vector4[num];
		Vector3[] array3 = new Vector3[num];
		Vector2[] array4 = new Vector2[num];
		Vector2[] array5 = new Vector2[num];
		int[] array6 = new int[_E000 * 6];
		int i = 0;
		int num2 = 0;
		for (; i < _E000; i++)
		{
			int num3 = i << 2;
			array6[num2++] = num3;
			array6[num2++] = num3 + 1;
			array6[num2++] = num3 + 2;
			array6[num2++] = num3 + 2;
			array6[num2++] = num3 + 3;
			array6[num2++] = num3;
		}
		int j = 0;
		int num4 = 0;
		for (; j < _E000; j++)
		{
			int num5 = num4++;
			int num6 = num4++;
			int num7 = num4++;
			int num8 = num4++;
			ref Vector2 reference = ref array4[num5];
			reference = new Vector2(0f, 1f);
			ref Vector2 reference2 = ref array4[num6];
			reference2 = new Vector2(0f, 0f);
			ref Vector2 reference3 = ref array4[num7];
			reference3 = new Vector2(1f, 0f);
			ref Vector2 reference4 = ref array4[num8];
			reference4 = new Vector2(1f, 1f);
			Vector2 vector = new Vector2(Random.value - 0.5f, 0f);
			float num9 = (Random.value - 0.5f) * 0.3f;
			vector.y = ((!(vector.x > 0f)) ? (-1f - vector.x) : (1f - vector.x));
			Vector2 vector2 = new Vector2(0f - vector.y, vector.x + num9);
			array5[num5] = vector;
			array5[num6] = vector2;
			vector.y -= num9;
			ref Vector2 reference5 = ref array5[num7];
			reference5 = -vector;
			vector2.x += num9;
			ref Vector2 reference6 = ref array5[num8];
			reference6 = -vector2;
			ref Vector3 reference7 = ref array[num5];
			ref Vector3 reference8 = ref array[num6];
			ref Vector3 reference9 = ref array[num7];
			ref Vector3 reference10 = ref array[num8];
			reference7 = (reference8 = (reference9 = (reference10 = new Vector3(Random.value, Random.value, Random.value))));
			ref Vector4 reference11 = ref array2[num5];
			ref Vector4 reference12 = ref array2[num6];
			ref Vector4 reference13 = ref array2[num7];
			ref Vector4 reference14 = ref array2[num8];
			reference11 = (reference12 = (reference13 = (reference14 = new Vector4((Random.value - 0.5f) * 100f, (Random.value - 0.5f) * 100f, (Random.value - 0.5f) * 100f, (Random.value - 0.5f) * 100f))));
			ref Vector3 reference15 = ref array3[num5];
			ref Vector3 reference16 = ref array3[num6];
			ref Vector3 reference17 = ref array3[num7];
			ref Vector3 reference18 = ref array3[num8];
			reference15 = (reference16 = (reference17 = (reference18 = Vector3.zero)));
		}
		Mesh mesh = new Mesh();
		mesh.vertices = array;
		mesh.normals = array3;
		mesh.tangents = array2;
		mesh.uv = array4;
		mesh.uv2 = array5;
		mesh.triangles = array6;
		mesh.bounds = new Bounds(Vector3.zero, Vector3.one * float.MaxValue);
		return mesh;
	}
}
