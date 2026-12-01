using UnityEngine;

public class LaserBeam : MonoBehaviour
{
	public float RayStart = 0.1f;

	public float MaxDistance = 100f;

	public bool UsePointLight = true;

	public Material BeamMaterial;

	public Material PointMaterial;

	public LayerMask Mask;

	public float BeamSize;

	public float PointSizeClose;

	public float PointSizeFar;

	public float SurfaceOffsetForLight;

	public Color LightColor;

	public float LightRange;

	public float LightIntensity;

	private Mesh m__E000;

	private Mesh _E001;

	private Transform _E002;

	private Light _E003;

	private float _E004;

	private void OnValidate()
	{
		if (Application.isPlaying)
		{
			Awake();
			if (_E003 == null && UsePointLight)
			{
				_E000();
			}
			if (_E003 != null)
			{
				_E003.color = LightColor;
				_E003.range = LightRange;
			}
			_E004 = PointSizeClose - PointSizeFar;
		}
	}

	private void Awake()
	{
		this.m__E000 = new Mesh();
		this.m__E000.vertices = new Vector3[4]
		{
			new Vector3(-1f, -1f),
			new Vector3(1f, -1f),
			new Vector3(-1f, 1f),
			new Vector3(1f, 1f)
		};
		this.m__E000.uv = new Vector2[4]
		{
			new Vector2(0f, 0f),
			new Vector2(1f, 0f),
			new Vector2(0f, 1f),
			new Vector2(1f, 1f)
		};
		this.m__E000.triangles = new int[6] { 0, 1, 3, 3, 2, 0 };
		this.m__E000.RecalculateBounds();
		_E001 = new Mesh();
		_E001.vertices = new Vector3[4]
		{
			new Vector3(0f - BeamSize, 0f),
			new Vector3(BeamSize, 0f),
			new Vector3(0f - BeamSize, 1f),
			new Vector3(BeamSize, 1f)
		};
		_E001.uv = new Vector2[4]
		{
			new Vector2(0f, 0f),
			new Vector2(1f, 0f),
			new Vector2(0f, 1f),
			new Vector2(1f, 1f)
		};
		_E001.triangles = new int[6] { 0, 1, 3, 3, 2, 0 };
		_E001.bounds = new Bounds(new Vector3(BeamSize, BeamSize, MaxDistance * 0.5f), new Vector3(BeamSize * 2f, BeamSize * 2f, MaxDistance));
	}

	private void OnDisable()
	{
		if (_E002 != null && _E002.gameObject != null)
		{
			Object.Destroy(_E002.gameObject);
		}
	}

	private void OnDestroy()
	{
		OnDisable();
	}

	private void _E000()
	{
		GameObject gameObject = new GameObject(_E914._E000(90177));
		_E002 = gameObject.transform;
		_E003 = gameObject.AddComponent<Light>();
		_E003.color = LightColor;
		_E003.range = LightRange;
		_E003.enabled = false;
	}

	private void LateUpdate()
	{
		if (!base.gameObject.activeInHierarchy && _E003 != null)
		{
			_E003.enabled = false;
			return;
		}
		Vector3 position = base.transform.position;
		Vector3 forward = base.transform.forward;
		if (Physics.Raycast(position + forward * RayStart, forward, out var hitInfo, MaxDistance, Mask))
		{
			Vector3 normal = hitInfo.normal;
			Graphics.DrawMesh(this.m__E000, hitInfo.point, Quaternion.LookRotation(normal), PointMaterial, LayerMask.NameToLayer(_E914._E000(47120)));
			float num = 1f - hitInfo.distance / MaxDistance;
			BeamMaterial.SetFloat(_E914._E000(90162), hitInfo.distance + RayStart);
			BeamMaterial.SetFloat(_E914._E000(62500), num);
			PointMaterial.SetFloat(_E914._E000(62500), num);
			PointMaterial.SetFloat(_E914._E000(93914), PointSizeFar + _E004 * num);
			if ((_E003 == null || _E002 == null) && UsePointLight)
			{
				_E000();
			}
			if (_E003 != null && _E002 != null)
			{
				_E003.enabled = true;
				_E002.position = hitInfo.point + normal * SurfaceOffsetForLight;
				_E003.intensity = num * LightIntensity;
			}
		}
		else
		{
			if (_E003 != null)
			{
				_E003.intensity = 0f;
				_E003.enabled = false;
			}
			BeamMaterial.SetFloat(_E914._E000(90162), MaxDistance);
			BeamMaterial.SetFloat(_E914._E000(62500), 1f);
		}
		Graphics.DrawMesh(_E001, base.transform.position, base.transform.rotation, BeamMaterial, LayerMask.NameToLayer(_E914._E000(47120)));
	}
}
