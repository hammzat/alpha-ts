using UnityEngine;
using UnityEngine.Rendering;

public class RainFallDrops : MonoBehaviour
{
	private const int m__E000 = 16383;

	[SerializeField]
	[Range(0f, 1f)]
	private float _intensity = 1f;

	[Range(0f, 1f)]
	[SerializeField]
	private float _intensityThreshold = 0.001f;

	[Range(128f, 16383f)]
	public int Count = 8191;

	public Vector2 MinSize = new Vector2(0.04f, 0.15f);

	public Vector2 MaxSize = new Vector2(0.04f, 0.15f);

	[_E170(0f, 1f, -1f)]
	public Vector2 MinMaxSideSpeed = new Vector2(0f, 1f);

	[_E170(0f, 2f, -1f)]
	public Vector2 MinMaxDensity = new Vector2(0f, 1f);

	[SerializeField]
	private Material _close;

	[SerializeField]
	[Range(0f, 1f)]
	public float DropsAlphaClose = 0.116f;

	public float SideSpeed;

	public Vector3 FallingVector = new Vector3(0f, -10f, 0f);

	private MeshRenderer m__E001;

	private GameObject m__E002;

	private Material m__E003;

	public float Intensity
	{
		get
		{
			return _intensity;
		}
		set
		{
			_intensity = Mathf.Clamp01(value);
		}
	}

	public void _E000()
	{
		this.m__E003 = new Material(_close);
		this.m__E001 = _E002(Count, this.m__E003);
		_E8A7._E000 += _E001;
		_E001();
	}

	private void _E001()
	{
		this.m__E003.SetFloat(_E914._E000(96759), DropsAlphaClose);
	}

	private void Update()
	{
		if (!(this.m__E001 == null))
		{
			this.m__E001.enabled = Intensity > _intensityThreshold;
			this.m__E003.SetVector(_E914._E000(96764), RainController.FallingVectorV3);
			this.m__E003.SetFloat(_E914._E000(62500), _intensity);
			this.m__E003.SetFloat(_E914._E000(96749), SideSpeed * Mathf.LerpUnclamped(MinMaxSideSpeed.x, MinMaxSideSpeed.y, _intensity));
			this.m__E003.SetFloat(_E914._E000(96730), Mathf.LerpUnclamped(MinMaxDensity.x, MinMaxDensity.y, _intensity));
			this.m__E003.SetVector(_E914._E000(93914), Vector2.Scale(new Vector2((float)Screen.height / (float)Screen.width, 1f), Vector2.LerpUnclamped(MinSize, MaxSize, _intensity)));
		}
	}

	private void OnDestroy()
	{
		if (this.m__E002 != null)
		{
			Object.Destroy(this.m__E002);
		}
	}

	private MeshRenderer _E002(int _E000, Material _E001)
	{
		this.m__E002 = new GameObject(_E914._E000(96709) + _E000 + _E914._E000(7275));
		this.m__E002.transform.parent = base.transform;
		this.m__E002.AddComponent<MeshFilter>().mesh = _E003(_E000);
		MeshRenderer meshRenderer = this.m__E002.AddComponent<MeshRenderer>();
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
			float num9 = Random.Range(0.1f, 0.6f);
			float num10 = Random.Range(num9, 1f);
			ref Vector2 reference5 = ref array5[num5];
			reference5 = new Vector2(0f - num9, num10);
			ref Vector2 reference6 = ref array5[num6];
			reference6 = new Vector2(0f - num9, 0f - num10);
			ref Vector2 reference7 = ref array5[num7];
			reference7 = new Vector2(num9, 0f - num10);
			ref Vector2 reference8 = ref array5[num8];
			reference8 = new Vector2(num9, num10);
			ref Vector3 reference9 = ref array[num5];
			ref Vector3 reference10 = ref array[num6];
			ref Vector3 reference11 = ref array[num7];
			ref Vector3 reference12 = ref array[num8];
			reference9 = (reference10 = (reference11 = (reference12 = new Vector3(Random.value, Random.value, Random.value))));
			ref Vector4 reference13 = ref array2[num5];
			ref Vector4 reference14 = ref array2[num6];
			ref Vector4 reference15 = ref array2[num7];
			ref Vector4 reference16 = ref array2[num8];
			reference13 = (reference14 = (reference15 = (reference16 = new Vector4((Random.value - 0.5f) * 100f, (Random.value - 0.5f) * 100f, (Random.value - 0.5f) * 100f, (Random.value - 0.5f) * 100f))));
			ref Vector3 reference17 = ref array3[num5];
			ref Vector3 reference18 = ref array3[num6];
			ref Vector3 reference19 = ref array3[num7];
			ref Vector3 reference20 = ref array3[num8];
			reference17 = (reference18 = (reference19 = (reference20 = Vector3.zero)));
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
