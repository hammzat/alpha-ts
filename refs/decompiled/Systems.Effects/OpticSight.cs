using UnityEngine;

namespace Systems.Effects;

public class OpticSight : MonoBehaviour
{
	public Material CameraFrontWindow;

	public Camera OpticCamera;

	public float _minDot;

	public Transform LinzaPosition;

	public TOD_Scattering MainScattering;

	public TOD_Scattering Scattering;

	public CustomGlobalFog MainFog;

	public CustomGlobalFog Fog;

	public Renderer LensRenderer;

	private Mesh m__E000;

	private bool m__E001;

	private static RenderTexture m__E002;

	public static RenderTexture LazyTexture
	{
		get
		{
			if (OpticSight.m__E002 == null)
			{
				OpticSight.m__E002 = new RenderTexture(512, 512, 0, RenderTextureFormat.ARGB32);
			}
			return OpticSight.m__E002;
		}
	}

	public void _E000()
	{
		this.m__E000 = _E002();
		_E003();
		if (LinzaPosition == null)
		{
			LinzaPosition = base.transform;
		}
	}

	private void Awake()
	{
		OpticCamera.enabled = base.enabled;
		LensRenderer.material.SetTexture(_E914._E000(91657), LazyTexture);
	}

	private void OnEnable()
	{
		_E001(_E000: true);
	}

	private void OnDisable()
	{
		_E001(_E000: false);
	}

	public void _E001(bool _E000)
	{
		OpticCamera.targetTexture = ((!_E000) ? null : LazyTexture);
		OpticCamera.enabled = _E000;
	}

	private static Mesh _E002()
	{
		Vector3[] vertices = new Vector3[4]
		{
			new Vector3(-1f, -1f, 0f),
			new Vector3(-1f, 1f, 0f),
			new Vector3(1f, -1f, 0f),
			new Vector3(1f, 1f, 0f)
		};
		Vector2[] uv = new Vector2[4]
		{
			new Vector2(0f, 0f),
			new Vector2(0f, 1f),
			new Vector2(1f, 0f),
			new Vector2(1f, 1f)
		};
		int[] triangles = new int[6] { 0, 2, 3, 3, 1, 0 };
		Mesh mesh = new Mesh();
		mesh.vertices = vertices;
		mesh.uv = uv;
		mesh.triangles = triangles;
		return mesh;
	}

	private void Update()
	{
		if (!this.m__E001 && LinzaPosition != null)
		{
			MeshFilter component = LinzaPosition.GetComponent<MeshFilter>();
			if (component != null)
			{
				component.sharedMesh.bounds = new Bounds(Vector3.zero, Vector3.one * 2f);
			}
			this.m__E001 = true;
		}
		if (OpticCamera == null)
		{
			return;
		}
		if (OpticCamera.enabled)
		{
			Graphics.DrawMesh(this.m__E000, Vector3.zero, Quaternion.identity, CameraFrontWindow, 0, OpticCamera, 0, null, castShadows: false, receiveShadows: true);
			if (Scattering == null && _E6C3.Camera != null)
			{
				MainScattering = _E6C3.Camera.GetComponent<TOD_Scattering>();
				if (MainScattering != null)
				{
					Scattering = OpticCamera.gameObject.AddComponent<TOD_Scattering>();
				}
			}
			if (Scattering != null && MainScattering != null)
			{
				Scattering.enabled = MainScattering.enabled;
				Scattering.DitheringTexture = MainScattering.DitheringTexture;
				Scattering.GlobalDensity = MainScattering.GlobalDensity;
				Scattering.HeightFalloff = MainScattering.HeightFalloff;
				Scattering.Lighten = MainScattering.Lighten;
				Scattering.ScatteringShader = MainScattering.ScatteringShader;
				Scattering.SunrizeGlow = MainScattering.SunrizeGlow;
				Scattering.ZeroLevel = MainScattering.ZeroLevel;
			}
			if (Fog == null && _E6C3.Camera != null)
			{
				MainFog = _E6C3.Camera.GetComponent<CustomGlobalFog>();
				if (MainFog != null)
				{
					Fog = OpticCamera.gameObject.AddComponent<CustomGlobalFog>();
					if (Fog != null)
					{
						Fog.shader = MainFog.shader;
					}
				}
			}
			if (Fog != null && MainFog != null)
			{
				Fog.enabled = MainFog.enabled;
				Fog.BlendMode = MainFog.BlendMode;
				Fog.DirectionDifferenceThreshold = MainFog.DirectionDifferenceThreshold;
				Fog.FogColor = MainFog.FogColor;
				Fog.FogMaxDistance = MainFog.FogMaxDistance;
				Fog.FogStart = MainFog.FogStart;
				Fog.FogStrength = MainFog.FogStrength;
				Fog.FogTopIntensity = MainFog.FogTopIntensity;
				Fog.FogToplength = MainFog.FogToplength;
				Fog.FogY = MainFog.FogY;
				Fog.FuncSoftness = MainFog.FuncSoftness;
				Fog.FuncStart = MainFog.FuncStart;
			}
		}
		if (!(Camera.current == null))
		{
		}
	}

	private void _E003()
	{
	}

	private float _E004()
	{
		Vector3 normalized = (LinzaPosition.position - _E6C3.Camera.transform.position).normalized;
		Vector3 forward = base.transform.forward;
		return Vector3.Dot(normalized, forward);
	}
}
