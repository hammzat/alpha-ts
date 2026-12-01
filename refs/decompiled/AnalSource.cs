using UnityEngine;

[ExecuteInEditMode]
public class AnalSource : MonoBehaviour
{
	[_E83F("If you want to update settings or transform wile plaing, you should call UpdateSettins manually")]
	public float LightIntensity = 7f;

	public float FadeNormals;

	public float AddAmbient;

	public Vector2 DoorSize = new Vector2(0.25f, 0.25f);

	public Vector3 CubeScale = new Vector4(1f, 1f, 1f);

	public Vector3 CubeShift = new Vector4(0f, 0f, 0f);

	public Vector3 FadeOut = new Vector3(0.25f, 0.25f, 0.25f);

	public Transform CubeControlHelper;

	public AmbientLight.CullingSettings Culling;

	[HideInInspector]
	public Bounds Bounds;

	[HideInInspector]
	public MaterialPropertyBlock MaterialPropertyBlock;

	[HideInInspector]
	public Matrix4x4 LocalToWorldMatrix;

	[HideInInspector]
	public int ShaderPath;

	private void Start()
	{
		AmbientLight.AnalSources.Add(this);
		_E000();
	}

	private void OnEnable()
	{
		AmbientLight.AnalSources.Add(this);
		_E000();
	}

	private void OnDisable()
	{
		AmbientLight.AnalSources.Remove(this);
	}

	public void _E000()
	{
		if (CubeControlHelper != null)
		{
			CubeScale = CubeControlHelper.localScale * 0.5f;
			CubeShift = CubeControlHelper.localPosition;
			CubeControlHelper.localRotation = Quaternion.identity;
		}
		if (MaterialPropertyBlock == null)
		{
			MaterialPropertyBlock = new MaterialPropertyBlock();
		}
		MaterialPropertyBlock.SetVector(_E914._E000(91107), CubeScale);
		MaterialPropertyBlock.SetVector(_E914._E000(91112), CubeShift);
		MaterialPropertyBlock.SetVector(_E914._E000(91093), DoorSize);
		MaterialPropertyBlock.SetVector(_E914._E000(91075), new Vector4(1f / FadeOut.x, 1f / FadeOut.y, 1f / FadeOut.z));
		MaterialPropertyBlock.SetFloat(_E914._E000(91082), 1f / FadeNormals);
		MaterialPropertyBlock.SetFloat(_E914._E000(91061), LightIntensity);
		MaterialPropertyBlock.SetFloat(_E914._E000(91045), AddAmbient);
		MaterialPropertyBlock.SetFloat(_E914._E000(91025), CubeShift.z - CubeScale.z);
		Vector3 vector = CubeScale * 2f + CubeShift;
		float num = Mathf.Max(vector.x, Mathf.Max(vector.y, vector.z)) * 0.5f;
		num += 0.2f;
		num = Mathf.Sqrt(num * num * 3f) * 2f;
		Bounds = new Bounds(base.transform.position, new Vector3(num, num, num));
		LocalToWorldMatrix = base.transform.localToWorldMatrix;
		if (Culling != null)
		{
			Culling.Update();
		}
	}
}
