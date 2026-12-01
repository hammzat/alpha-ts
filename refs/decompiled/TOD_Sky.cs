using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Xml;
using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.Rendering;

[RequireComponent(typeof(TOD_Components))]
[RequireComponent(typeof(TOD_Resources))]
[ExecuteInEditMode]
public class TOD_Sky : MonoBehaviour
{
	private const int m__E000 = 2;

	private const float m__E001 = (float)Math.PI;

	private const float m__E002 = (float)Math.PI * 2f;

	private static List<TOD_Sky> m__E003;

	private int m__E004 = -1;

	public TOD_ColorSpaceType ColorSpace;

	public TOD_ColorRangeType ColorRange;

	public TOD_SkyQualityType SkyQuality;

	public TOD_CloudQualityType CloudQuality = TOD_CloudQualityType.Bumped;

	public TOD_MeshQualityType MeshQuality = TOD_MeshQualityType.High;

	public TOD_CycleParameters Cycle;

	public TOD_WorldParameters World;

	public TOD_AtmosphereParameters Atmosphere;

	public TOD_DayParameters Day;

	public TOD_NightParameters Night;

	public TOD_SunParameters Sun;

	public TOD_MoonParameters Moon;

	public TOD_StarParameters Stars;

	public TOD_CloudParameters Clouds;

	public TOD_LightParameters Light;

	public TOD_FogParameters Fog;

	public TOD_AmbientParameters Ambient;

	public TOD_ReflectionParameters Reflection;

	private float m__E005 = float.MaxValue;

	private float m__E006 = float.MaxValue;

	private float m__E007 = float.MaxValue;

	private Vector3 m__E008;

	private Vector4 m__E009;

	private Vector4 m__E00A;

	private Vector4 m__E00B;

	private Vector4 m__E00C;

	[CompilerGenerated]
	private bool m__E00D;

	[CompilerGenerated]
	private TOD_Components m__E00E;

	[CompilerGenerated]
	private TOD_Resources m__E00F;

	[CompilerGenerated]
	private bool m__E010;

	[CompilerGenerated]
	private bool m__E011;

	[CompilerGenerated]
	private float m__E012;

	[CompilerGenerated]
	private float m__E013;

	[CompilerGenerated]
	private float m__E014;

	[CompilerGenerated]
	private Vector3 m__E015;

	[CompilerGenerated]
	private Vector3 m__E016;

	[CompilerGenerated]
	private Vector3 m__E017;

	[CompilerGenerated]
	private Vector3 m__E018;

	[CompilerGenerated]
	private Vector3 m__E019;

	[CompilerGenerated]
	private Vector3 m__E01A;

	[CompilerGenerated]
	private Color m__E01B;

	[CompilerGenerated]
	private Color m__E01C;

	[CompilerGenerated]
	private Color m__E01D;

	[CompilerGenerated]
	private Color m__E01E;

	[CompilerGenerated]
	private Color m__E01F;

	[CompilerGenerated]
	private Color _E020;

	[CompilerGenerated]
	private Color _E021;

	[CompilerGenerated]
	private Color _E022;

	[CompilerGenerated]
	private Color _E023;

	[CompilerGenerated]
	private Color _E024;

	[CompilerGenerated]
	private Color _E025;

	[CompilerGenerated]
	private Color _E026;

	[CompilerGenerated]
	private Color _E027;

	[CompilerGenerated]
	private ReflectionProbe _E028;

	public static List<TOD_Sky> Instances => TOD_Sky.m__E003;

	public static TOD_Sky Instance => (TOD_Sky.m__E003.Count != 0) ? TOD_Sky.m__E003[TOD_Sky.m__E003.Count - 1] : null;

	public bool Initialized
	{
		[CompilerGenerated]
		get
		{
			return this.m__E00D;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E00D = value;
		}
	}

	public bool Headless => Camera.allCamerasCount == 0;

	public TOD_Components Components
	{
		[CompilerGenerated]
		get
		{
			return this.m__E00E;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E00E = value;
		}
	}

	public TOD_Resources Resources
	{
		[CompilerGenerated]
		get
		{
			return this.m__E00F;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E00F = value;
		}
	}

	public bool IsDay
	{
		[CompilerGenerated]
		get
		{
			return this.m__E010;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E010 = value;
		}
	}

	public bool IsNight
	{
		[CompilerGenerated]
		get
		{
			return this.m__E011;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E011 = value;
		}
	}

	public float Radius => Components.DomeTransform.lossyScale.y;

	public float Diameter => Components.DomeTransform.lossyScale.y * 2f;

	public float LerpValue
	{
		[CompilerGenerated]
		get
		{
			return this.m__E012;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E012 = value;
		}
	}

	public float SunZenith
	{
		[CompilerGenerated]
		get
		{
			return this.m__E013;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E013 = value;
		}
	}

	public float MoonZenith
	{
		[CompilerGenerated]
		get
		{
			return this.m__E014;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E014 = value;
		}
	}

	public float LightZenith => Mathf.Min(SunZenith, MoonZenith);

	public float LightIntensity => Components.LightSource.intensity;

	public Vector3 SunDirection
	{
		[CompilerGenerated]
		get
		{
			return this.m__E015;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E015 = value;
		}
	}

	public Vector3 MoonDirection
	{
		[CompilerGenerated]
		get
		{
			return this.m__E016;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E016 = value;
		}
	}

	public Vector3 LightDirection
	{
		[CompilerGenerated]
		get
		{
			return this.m__E017;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E017 = value;
		}
	}

	public Vector3 LocalSunDirection
	{
		[CompilerGenerated]
		get
		{
			return this.m__E018;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E018 = value;
		}
	}

	public Vector3 LocalMoonDirection
	{
		[CompilerGenerated]
		get
		{
			return this.m__E019;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E019 = value;
		}
	}

	public Vector3 LocalLightDirection
	{
		[CompilerGenerated]
		get
		{
			return this.m__E01A;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E01A = value;
		}
	}

	public Color SunLightColor
	{
		[CompilerGenerated]
		get
		{
			return this.m__E01B;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E01B = value;
		}
	}

	public Color MoonLightColor
	{
		[CompilerGenerated]
		get
		{
			return this.m__E01C;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E01C = value;
		}
	}

	public Color LightColor => Components.LightSource.color;

	public Color SunRayColor
	{
		[CompilerGenerated]
		get
		{
			return this.m__E01D;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E01D = value;
		}
	}

	public Color MoonRayColor
	{
		[CompilerGenerated]
		get
		{
			return this.m__E01E;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E01E = value;
		}
	}

	public Color RayColor
	{
		[CompilerGenerated]
		get
		{
			return this.m__E01F;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E01F = value;
		}
	}

	public Color SunSkyColor
	{
		[CompilerGenerated]
		get
		{
			return _E020;
		}
		[CompilerGenerated]
		private set
		{
			_E020 = value;
		}
	}

	public Color MoonSkyColor
	{
		[CompilerGenerated]
		get
		{
			return _E021;
		}
		[CompilerGenerated]
		private set
		{
			_E021 = value;
		}
	}

	public Color SunMeshColor
	{
		[CompilerGenerated]
		get
		{
			return _E022;
		}
		[CompilerGenerated]
		private set
		{
			_E022 = value;
		}
	}

	public Color MoonMeshColor
	{
		[CompilerGenerated]
		get
		{
			return _E023;
		}
		[CompilerGenerated]
		private set
		{
			_E023 = value;
		}
	}

	public Color CloudColor
	{
		[CompilerGenerated]
		get
		{
			return _E024;
		}
		[CompilerGenerated]
		private set
		{
			_E024 = value;
		}
	}

	public Color GroundColor
	{
		[CompilerGenerated]
		get
		{
			return _E025;
		}
		[CompilerGenerated]
		private set
		{
			_E025 = value;
		}
	}

	public Color AmbientColor
	{
		[CompilerGenerated]
		get
		{
			return _E026;
		}
		[CompilerGenerated]
		private set
		{
			_E026 = value;
		}
	}

	public Color MoonHaloColor
	{
		[CompilerGenerated]
		get
		{
			return _E027;
		}
		[CompilerGenerated]
		private set
		{
			_E027 = value;
		}
	}

	public ReflectionProbe Probe
	{
		[CompilerGenerated]
		get
		{
			return _E028;
		}
		[CompilerGenerated]
		private set
		{
			_E028 = value;
		}
	}

	static TOD_Sky()
	{
		TOD_Sky.m__E003 = new List<TOD_Sky>();
	}

	public Vector3 _E000(float _E000, float _E001, float _E002)
	{
		float num = Mathf.Sin(_E001);
		float num2 = Mathf.Cos(_E001);
		float num3 = Mathf.Sin(_E002);
		float num4 = Mathf.Cos(_E002);
		Vector3 result = default(Vector3);
		result.z = _E000 * num * num4;
		result.y = _E000 * num2;
		result.x = _E000 * num * num3;
		return result;
	}

	public Vector3 _E001(float _E000, float _E001)
	{
		float num = Mathf.Sin(_E000);
		float y = Mathf.Cos(_E000);
		float num2 = Mathf.Sin(_E001);
		float num3 = Mathf.Cos(_E001);
		Vector3 result = default(Vector3);
		result.z = num * num3;
		result.y = y;
		result.x = num * num2;
		return result;
	}

	public Color _E002(Vector3 _E000, bool _E001 = true)
	{
		Vector3 vector = Components.DomeTransform.InverseTransformDirection(_E000);
		Color color = _E01D(vector, _E001);
		color = _E01A(color);
		return _E01C(color);
	}

	public Color _E003(Vector3 _E000, bool _E001 = true)
	{
		Vector3 vector = Components.DomeTransform.InverseTransformDirection(_E000);
		return _E01D(vector, _E001);
	}

	public SphericalHarmonicsL2 _E004()
	{
		SphericalHarmonicsL2 result = default(SphericalHarmonicsL2);
		bool flag = true;
		Color linear = AmbientColor.linear;
		linear *= 0f;
		Vector3 vector = new Vector3(0.61237246f, 0.5f, 0.61237246f);
		Vector3 up = Vector3.up;
		Color linear2 = _E002(up, flag).linear;
		result.AddDirectionalLight(up, linear2, 0.42857143f);
		Vector3 vector2 = new Vector3(0f - vector.x, vector.y, 0f - vector.z);
		Color linear3 = _E002(vector2, flag).linear;
		result.AddDirectionalLight(vector2, linear3, 0.2857143f);
		Vector3 vector3 = new Vector3(vector.x, vector.y, 0f - vector.z);
		Color linear4 = _E002(vector3, flag).linear;
		result.AddDirectionalLight(vector3, linear4, 0.2857143f);
		Vector3 vector4 = new Vector3(0f - vector.x, vector.y, vector.z);
		Color linear5 = _E002(vector4, flag).linear;
		result.AddDirectionalLight(vector4, linear5, 0.2857143f);
		Vector3 vector5 = new Vector3(vector.x, vector.y, vector.z);
		Color linear6 = _E002(vector5, flag).linear;
		result.AddDirectionalLight(vector5, linear6, 0.2857143f);
		Vector3 left = Vector3.left;
		Color linear7 = _E002(left, flag).linear;
		result.AddDirectionalLight(left, linear7, 1f / 7f);
		Vector3 right = Vector3.right;
		Color linear8 = _E002(right, flag).linear;
		result.AddDirectionalLight(right, linear8, 1f / 7f);
		Vector3 back = Vector3.back;
		Color linear9 = _E002(back, flag).linear;
		result.AddDirectionalLight(back, linear9, 1f / 7f);
		Vector3 forward = Vector3.forward;
		Color linear10 = _E002(forward, flag).linear;
		result.AddDirectionalLight(forward, linear10, 1f / 7f);
		Vector3 direction = new Vector3(0f - vector.x, 0f - vector.y, 0f - vector.z);
		result.AddDirectionalLight(direction, linear, 0.2857143f);
		Vector3 direction2 = new Vector3(vector.x, 0f - vector.y, 0f - vector.z);
		result.AddDirectionalLight(direction2, linear, 0.2857143f);
		Vector3 direction3 = new Vector3(0f - vector.x, 0f - vector.y, vector.z);
		result.AddDirectionalLight(direction3, linear, 0.2857143f);
		Vector3 direction4 = new Vector3(vector.x, 0f - vector.y, vector.z);
		result.AddDirectionalLight(direction4, linear, 0.2857143f);
		Vector3 down = Vector3.down;
		result.AddDirectionalLight(down, linear, 0.42857143f);
		return result;
	}

	public void _E005(RenderTexture _E000 = null)
	{
		if (!Probe)
		{
			Probe = new GameObject().AddComponent<ReflectionProbe>();
			Probe.name = base.gameObject.name + _E914._E000(24540);
			Probe.mode = ReflectionProbeMode.Realtime;
		}
		if (this.m__E004 < 0 || Probe.IsFinishedRendering(this.m__E004))
		{
			float num = float.MaxValue;
			Probe.transform.position = Components.DomeTransform.position;
			Probe.size = new Vector3(num, num, num);
			Probe.intensity = RenderSettings.reflectionIntensity;
			Probe.clearFlags = Reflection.ClearFlags;
			Probe.backgroundColor = Color.black;
			Probe.cullingMask = Reflection.CullingMask;
			Probe.refreshMode = ReflectionProbeRefreshMode.ViaScripting;
			Probe.timeSlicingMode = Reflection.TimeSlicing;
			this.m__E004 = Probe.RenderProbe(_E000);
		}
	}

	public Color _E006(bool _E000 = true)
	{
		Vector3 vector = Vector3.forward;
		if (Components.Camera != null)
		{
			vector = Quaternion.Euler(0f, Components.Camera.transform.rotation.eulerAngles.y, 0f) * vector;
		}
		Color color = _E002(Vector3.Lerp(vector, Vector3.up, Fog.HeightBias).normalized, _E000);
		return new Color(color.r, color.g, color.b, 1f);
	}

	public Color _E007()
	{
		Vector3 sunDirection = SunDirection;
		sunDirection.y = Mathf.Abs(sunDirection.y);
		Color color = _E002(sunDirection.normalized, _E001: false);
		return new Color(color.r, color.g, color.b, 1f);
	}

	public Color _E008()
	{
		Vector3 sunDirection = SunDirection;
		sunDirection.y = 0f;
		Color color = _E002(sunDirection.normalized, _E001: false);
		return new Color(color.r, color.g, color.b, 1f);
	}

	public void _E009()
	{
		switch (Fog.Mode)
		{
		case TOD_FogType.None:
			break;
		case TOD_FogType.Color:
		{
			Color fogColor2 = _E006(_E000: false);
			RenderSettings.fogColor = fogColor2;
			break;
		}
		case TOD_FogType.Directional:
		{
			Color fogColor = _E006();
			RenderSettings.fogColor = fogColor;
			break;
		}
		}
	}

	public void _E00A()
	{
		float ambientIntensity = Mathf.Lerp(Night.AmbientMultiplier, Day.AmbientMultiplier, LerpValue);
		switch (Ambient.Mode)
		{
		case TOD_AmbientType.Color:
			RenderSettings.ambientMode = AmbientMode.Flat;
			RenderSettings.ambientLight = AmbientColor;
			RenderSettings.ambientIntensity = ambientIntensity;
			break;
		case TOD_AmbientType.Gradient:
		{
			Color color = _E008();
			Color color2 = _E007();
			Color a = (color + color2) * 0.15f;
			float num = (a.r + a.g + a.b) * 0.33333f;
			a = Color.LerpUnclamped(a, new Color(num, num, num), 0.5f);
			color = Color.LerpUnclamped(color, AmbientColor, AmbientColor.a);
			color2 = Color.LerpUnclamped(color2, AmbientColor, AmbientColor.a);
			a = Color.LerpUnclamped(a, AmbientColor, AmbientColor.a);
			RenderSettings.ambientMode = AmbientMode.Trilight;
			RenderSettings.ambientSkyColor = color2;
			RenderSettings.ambientEquatorColor = color;
			RenderSettings.ambientGroundColor = a;
			RenderSettings.ambientIntensity = ambientIntensity;
			break;
		}
		case TOD_AmbientType.Spherical:
			RenderSettings.ambientMode = AmbientMode.Skybox;
			RenderSettings.skybox = Resources.SkyboxMaterial;
			RenderSettings.ambientLight = AmbientColor;
			RenderSettings.ambientIntensity = ambientIntensity;
			RenderSettings.ambientProbe = _E004();
			break;
		}
	}

	public void _E00B()
	{
		TOD_ReflectionType mode = Reflection.Mode;
		if (mode == TOD_ReflectionType.Cubemap)
		{
			float reflectionIntensity = Mathf.Lerp(Night.ReflectionMultiplier, Day.ReflectionMultiplier, LerpValue);
			RenderSettings.defaultReflectionMode = DefaultReflectionMode.Skybox;
			RenderSettings.skybox = Resources.SkyboxMaterial;
			RenderSettings.reflectionIntensity = reflectionIntensity;
			if (Application.isPlaying)
			{
				_E005();
			}
		}
	}

	public void _E00C(string _E000)
	{
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(TOD_Parameters));
		XmlTextReader xmlReader = new XmlTextReader(new StringReader(_E000));
		TOD_Parameters tOD_Parameters = xmlSerializer.Deserialize(xmlReader) as TOD_Parameters;
		tOD_Parameters._E000(this);
	}

	private void _E00D()
	{
		if (!Headless)
		{
			Mesh mesh = null;
			Mesh mesh2 = null;
			Mesh mesh3 = null;
			Mesh mesh4 = null;
			Mesh mesh5 = null;
			Mesh mesh6 = null;
			switch (MeshQuality)
			{
			case TOD_MeshQualityType.Low:
				mesh = Resources.IcosphereLow;
				mesh2 = Resources.IcosphereLow;
				mesh3 = Resources.IcosphereLow;
				mesh4 = Resources.HalfIcosphereLow;
				mesh5 = Resources.Quad;
				mesh6 = Resources.SphereLow;
				break;
			case TOD_MeshQualityType.Medium:
				mesh = Resources.IcosphereMedium;
				mesh2 = Resources.IcosphereMedium;
				mesh3 = Resources.IcosphereLow;
				mesh4 = Resources.HalfIcosphereMedium;
				mesh5 = Resources.Quad;
				mesh6 = Resources.SphereMedium;
				break;
			case TOD_MeshQualityType.High:
				mesh = Resources.IcosphereHigh;
				mesh2 = Resources.IcosphereHigh;
				mesh3 = Resources.IcosphereLow;
				mesh4 = Resources.HalfIcosphereHigh;
				mesh5 = Resources.Quad;
				mesh6 = Resources.SphereHigh;
				break;
			}
			mesh5.bounds = new Bounds(Vector3.zero, Vector3.one * 1000000f);
			if ((bool)Components.SpaceRenderer && Components.SpaceMaterial != Resources.SpaceMaterial)
			{
				TOD_Components components = Components;
				Material spaceMaterial = Resources.SpaceMaterial;
				Components.SpaceRenderer.sharedMaterial = spaceMaterial;
				components.SpaceMaterial = spaceMaterial;
			}
			if ((bool)Components.AtmosphereRenderer && Components.AtmosphereMaterial != Resources.AtmosphereMaterial)
			{
				TOD_Components components2 = Components;
				Material spaceMaterial = Resources.AtmosphereMaterial;
				Components.AtmosphereRenderer.sharedMaterial = spaceMaterial;
				components2.AtmosphereMaterial = spaceMaterial;
			}
			if ((bool)Components.ClearRenderer && Components.ClearMaterial != Resources.ClearMaterial)
			{
				TOD_Components components3 = Components;
				Material spaceMaterial = Resources.ClearMaterial;
				Components.ClearRenderer.sharedMaterial = spaceMaterial;
				components3.ClearMaterial = spaceMaterial;
			}
			if ((bool)Components.CloudRenderer && Components.CloudMaterial != Resources.CloudMaterial)
			{
				TOD_Components components4 = Components;
				Material spaceMaterial = Resources.CloudMaterial;
				Components.CloudRenderer.sharedMaterial = spaceMaterial;
				components4.CloudMaterial = spaceMaterial;
			}
			if ((bool)Components.ShadowProjector && Components.ShadowMaterial != Resources.ShadowMaterial)
			{
				TOD_Components components5 = Components;
				Material spaceMaterial = Resources.ShadowMaterial;
				Components.ShadowProjector.material = spaceMaterial;
				components5.ShadowMaterial = spaceMaterial;
			}
			if ((bool)Components.SunRenderer && Components.SunMaterial != Resources.SunMaterial)
			{
				TOD_Components components6 = Components;
				Material spaceMaterial = Resources.SunMaterial;
				Components.SunRenderer.sharedMaterial = spaceMaterial;
				components6.SunMaterial = spaceMaterial;
			}
			if ((bool)Components.MoonRenderer && Components.MoonMaterial != Resources.MoonMaterial)
			{
				TOD_Components components7 = Components;
				Material spaceMaterial = Resources.MoonMaterial;
				Components.MoonRenderer.sharedMaterial = spaceMaterial;
				components7.MoonMaterial = spaceMaterial;
			}
			if ((bool)Components.SpaceMeshFilter && Components.SpaceMeshFilter.sharedMesh != mesh)
			{
				Components.SpaceMeshFilter.mesh = mesh;
			}
			if ((bool)Components.AtmosphereMeshFilter && Components.AtmosphereMeshFilter.sharedMesh != mesh2)
			{
				Components.AtmosphereMeshFilter.mesh = mesh2;
			}
			if ((bool)Components.ClearMeshFilter && Components.ClearMeshFilter.sharedMesh != mesh3)
			{
				Components.ClearMeshFilter.mesh = mesh3;
			}
			if ((bool)Components.CloudMeshFilter && Components.CloudMeshFilter.sharedMesh != mesh4)
			{
				Components.CloudMeshFilter.mesh = mesh4;
			}
			if ((bool)Components.SunMeshFilter && Components.SunMeshFilter.sharedMesh != mesh5)
			{
				Components.SunMeshFilter.mesh = mesh5;
			}
			if ((bool)Components.MoonMeshFilter && Components.MoonMeshFilter.sharedMesh != mesh6)
			{
				Components.MoonMeshFilter.mesh = mesh6;
			}
		}
	}

	private void _E00E()
	{
		if (!Headless)
		{
			_E009();
			if (!Application.isPlaying || this.m__E006 >= Ambient.UpdateInterval)
			{
				this.m__E006 = 0f;
				_E00A();
			}
			else
			{
				this.m__E006 += Time.deltaTime;
			}
			if (!Application.isPlaying || this.m__E007 >= Reflection.UpdateInterval)
			{
				this.m__E007 = 0f;
				_E00B();
			}
			else
			{
				this.m__E007 += Time.deltaTime;
			}
		}
	}

	private void _E00F()
	{
		if (!Headless)
		{
			if ((bool)Resources.CloudMaterial)
			{
				_E014(Resources.CloudMaterial);
				_E011(Resources.CloudMaterial);
				_E012(Resources.CloudMaterial);
			}
			if ((bool)Resources.BillboardMaterial)
			{
				_E014(Resources.BillboardMaterial);
				_E011(Resources.BillboardMaterial);
				_E012(Resources.BillboardMaterial);
			}
			if ((bool)Resources.ShadowMaterial)
			{
				_E014(Resources.ShadowMaterial);
			}
			if ((bool)Resources.AtmosphereMaterial)
			{
				_E013(Resources.AtmosphereMaterial);
				_E011(Resources.AtmosphereMaterial);
				_E012(Resources.AtmosphereMaterial);
			}
			if ((bool)Resources.SkyboxMaterial)
			{
				_E011(Resources.SkyboxMaterial);
				_E012(Resources.SkyboxMaterial);
			}
		}
	}

	private void _E010()
	{
		if (!Headless)
		{
			Vector4 vec = Components.Animation.CloudUV + Components.Animation.OffsetUV;
			Vector4 vec2 = new Vector4(Clouds.Scale1.x, Clouds.Scale1.y, Clouds.Scale2.x, Clouds.Scale2.y);
			float value = Clouds.ShadowStrength * Mathf.Clamp01(1f - LightZenith / 90f);
			Shader.SetGlobalColor(Resources.ID_SunSkyColor, SunSkyColor);
			Shader.SetGlobalColor(Resources.ID_MoonSkyColor, MoonSkyColor);
			Shader.SetGlobalColor(Resources.ID_SunCloudColor, CloudColor * SunLightColor);
			Shader.SetGlobalColor(Resources.ID_MoonCloudColor, CloudColor * MoonLightColor);
			Shader.SetGlobalColor(Resources.ID_SunLightColor, SunLightColor);
			Shader.SetGlobalColor(Resources.ID_MoonLightColor, MoonLightColor);
			Shader.SetGlobalColor(Resources.ID_SunMeshColor, SunMeshColor);
			Shader.SetGlobalColor(Resources.ID_MoonMeshColor, MoonMeshColor);
			Shader.SetGlobalColor(Resources.ID_CloudColor, CloudColor);
			Shader.SetGlobalColor(Resources.ID_GroundColor, GroundColor);
			Shader.SetGlobalColor(Resources.ID_AmbientColor, AmbientColor);
			Shader.SetGlobalColor(Resources.ID_MoonHaloColor, MoonHaloColor);
			Shader.SetGlobalVector(Resources.ID_SunDirection, SunDirection);
			Shader.SetGlobalVector(Resources.ID_MoonDirection, MoonDirection);
			Shader.SetGlobalVector(Resources.ID_LightDirection, LightDirection);
			Shader.SetGlobalVector(Resources.ID_LocalSunDirection, LocalSunDirection);
			Shader.SetGlobalVector(Resources.ID_LocalMoonDirection, LocalMoonDirection);
			Shader.SetGlobalVector(Resources.ID_LocalLightDirection, LocalLightDirection);
			Shader.SetGlobalFloat(Resources.ID_Contrast, Atmosphere.Contrast);
			Shader.SetGlobalFloat(Resources.ID_Brightness, Atmosphere.Brightness);
			Shader.SetGlobalFloat(Resources.ID_Fogginess, Atmosphere.Fogginess);
			Shader.SetGlobalFloat(Resources.ID_Directionality, Atmosphere.Directionality);
			Shader.SetGlobalFloat(Resources.ID_MoonHaloPower, 1f / Moon.HaloSize);
			Shader.SetGlobalFloat(Resources.ID_CloudDensity, Clouds.Density);
			Shader.SetGlobalFloat(Resources.ID_CloudSharpness, Clouds.Sharpness);
			Shader.SetGlobalFloat(Resources.ID_CloudShadow, value);
			Shader.SetGlobalVector(Resources.ID_CloudScale, vec2);
			Shader.SetGlobalVector(Resources.ID_CloudUV, vec);
			Shader.SetGlobalFloat(Resources.ID_SpaceTiling, Stars.Tiling);
			Shader.SetGlobalFloat(Resources.ID_SpaceBrightness, Stars.Brightness * (1f - Atmosphere.Fogginess) * (1f - LerpValue));
			Shader.SetGlobalFloat(Resources.ID_SunMeshContrast, 1f / Mathf.Max(0.001f, Sun.MeshContrast));
			Shader.SetGlobalFloat(Resources.ID_SunMeshBrightness, Sun.MeshBrightness * (1f - Atmosphere.Fogginess));
			Shader.SetGlobalFloat(Resources.ID_MoonMeshContrast, 1f / Mathf.Max(0.001f, Moon.MeshContrast));
			Shader.SetGlobalFloat(Resources.ID_MoonMeshBrightness, Moon.MeshBrightness * (1f - Atmosphere.Fogginess));
			Shader.SetGlobalVector(Resources.ID_kBetaMie, this.m__E008);
			Shader.SetGlobalVector(Resources.ID_kSun, this.m__E009);
			Shader.SetGlobalVector(Resources.ID_k4PI, this.m__E00A);
			Shader.SetGlobalVector(Resources.ID_kRadius, this.m__E00B);
			Shader.SetGlobalVector(Resources.ID_kScale, this.m__E00C);
			Shader.SetGlobalMatrix(Resources.ID_World2Sky, Components.DomeTransform.worldToLocalMatrix);
			Shader.SetGlobalMatrix(Resources.ID_Sky2World, Components.DomeTransform.localToWorldMatrix);
			if ((bool)Components.ShadowProjector)
			{
				float farClipPlane = Radius * 2f;
				float radius = Radius;
				Components.ShadowProjector.farClipPlane = farClipPlane;
				Components.ShadowProjector.orthographicSize = radius;
			}
		}
	}

	private void _E011(Material _E000)
	{
		switch (ColorSpace)
		{
		case TOD_ColorSpaceType.Auto:
			if (QualitySettings.activeColorSpace == UnityEngine.ColorSpace.Linear)
			{
				_E000.EnableKeyword(_E914._E000(24498));
				_E000.DisableKeyword(_E914._E000(24507));
			}
			else
			{
				_E000.DisableKeyword(_E914._E000(24498));
				_E000.EnableKeyword(_E914._E000(24507));
			}
			break;
		case TOD_ColorSpaceType.Linear:
			_E000.EnableKeyword(_E914._E000(24498));
			_E000.DisableKeyword(_E914._E000(24507));
			break;
		case TOD_ColorSpaceType.Gamma:
			_E000.DisableKeyword(_E914._E000(24498));
			_E000.EnableKeyword(_E914._E000(24507));
			break;
		}
	}

	private void _E012(Material _E000)
	{
		switch (ColorRange)
		{
		case TOD_ColorRangeType.Auto:
			if ((bool)Components.Camera && Components.Camera.HDR)
			{
				_E000.EnableKeyword(_E914._E000(24509));
				_E000.DisableKeyword(_E914._E000(24481));
			}
			else
			{
				_E000.DisableKeyword(_E914._E000(24509));
				_E000.EnableKeyword(_E914._E000(24481));
			}
			break;
		case TOD_ColorRangeType.HDR:
			_E000.EnableKeyword(_E914._E000(24509));
			_E000.DisableKeyword(_E914._E000(24481));
			break;
		case TOD_ColorRangeType.LDR:
			_E000.DisableKeyword(_E914._E000(24509));
			_E000.EnableKeyword(_E914._E000(24481));
			break;
		}
	}

	private void _E013(Material _E000)
	{
		switch (SkyQuality)
		{
		case TOD_SkyQualityType.PerVertex:
			_E000.EnableKeyword(_E914._E000(24485));
			_E000.DisableKeyword(_E914._E000(24466));
			break;
		case TOD_SkyQualityType.PerPixel:
			_E000.DisableKeyword(_E914._E000(24485));
			_E000.EnableKeyword(_E914._E000(24466));
			break;
		}
	}

	private void _E014(Material _E000)
	{
		switch (CloudQuality)
		{
		case TOD_CloudQualityType.Fastest:
			_E000.EnableKeyword(_E914._E000(24472));
			_E000.DisableKeyword(_E914._E000(24448));
			_E000.DisableKeyword(_E914._E000(24456));
			break;
		case TOD_CloudQualityType.Density:
			_E000.DisableKeyword(_E914._E000(24472));
			_E000.EnableKeyword(_E914._E000(24448));
			_E000.DisableKeyword(_E914._E000(24456));
			break;
		case TOD_CloudQualityType.Bumped:
			_E000.DisableKeyword(_E914._E000(24472));
			_E000.DisableKeyword(_E914._E000(24448));
			_E000.EnableKeyword(_E914._E000(24456));
			break;
		}
	}

	private float _E015(float _E000)
	{
		float num = 1f - _E000;
		return 0.25f * Mathf.Exp(-0.00287f + num * (0.459f + num * (3.83f + num * (-6.8f + num * 5.25f))));
	}

	private float _E016(float _E000, float _E001)
	{
		return this.m__E008.x * (1f + _E001) / Mathf.Pow(this.m__E008.y + this.m__E008.z * _E000, 1.5f);
	}

	private float _E017(float _E000)
	{
		return 0.75f + 0.75f * _E000;
	}

	private Color _E018(Vector3 _E000)
	{
		return Color.Lerp(MoonSkyColor, Color.black, _E000.y);
	}

	private Color _E019(Vector3 _E000)
	{
		return MoonHaloColor * Mathf.Pow(Mathf.Max(0f, Vector3.Dot(_E000, LocalMoonDirection)), 1f / Moon.HaloSize);
	}

	private Color _E01A(Color _E000)
	{
		return new Color(1f - Mathf.Pow(2f, (0f - Atmosphere.Brightness) * _E000.r), 1f - Mathf.Pow(2f, (0f - Atmosphere.Brightness) * _E000.g), 1f - Mathf.Pow(2f, (0f - Atmosphere.Brightness) * _E000.b), _E000.a);
	}

	private Color _E01B(Color _E000)
	{
		return new Color(_E000.r * _E000.r, _E000.g * _E000.g, _E000.b * _E000.b, _E000.a);
	}

	private Color _E01C(Color _E000)
	{
		return new Color(Mathf.Sqrt(_E000.r), Mathf.Sqrt(_E000.g), Mathf.Sqrt(_E000.b), _E000.a);
	}

	private Color _E01D(Vector3 _E000, bool _E001 = true)
	{
		_E000.y = Mathf.Clamp01(_E000.y);
		float x = this.m__E00B.x;
		float y = this.m__E00B.y;
		float w = this.m__E00B.w;
		float x2 = this.m__E00C.x;
		float z = this.m__E00C.z;
		float w2 = this.m__E00C.w;
		float x3 = this.m__E00A.x;
		float y2 = this.m__E00A.y;
		float z2 = this.m__E00A.z;
		float w3 = this.m__E00A.w;
		float x4 = this.m__E009.x;
		float y3 = this.m__E009.y;
		float z3 = this.m__E009.z;
		float w4 = this.m__E009.w;
		Vector3 vector = new Vector3(0f, x + w2, 0f);
		float num = Mathf.Sqrt(w + y * _E000.y * _E000.y - y) - x * _E000.y;
		float num2 = Mathf.Exp(z * (0f - w2));
		float num3 = Vector3.Dot(_E000, vector) / (x + w2);
		float num4 = num2 * _E015(num3);
		float num5 = num / 2f;
		float num6 = num5 * x2;
		Vector3 vector2 = _E000 * num5;
		Vector3 rhs = vector + vector2 * 0.5f;
		float num7 = 0f;
		float num8 = 0f;
		float num9 = 0f;
		for (int i = 0; i < 2; i++)
		{
			float magnitude = rhs.magnitude;
			float num10 = 1f / magnitude;
			float num11 = Mathf.Exp(z * (x - magnitude));
			float num12 = num11 * num6;
			float num13 = Vector3.Dot(_E000, rhs) * num10;
			float num14 = Vector3.Dot(LocalSunDirection, rhs) * num10;
			float num15 = num4 + num11 * (_E015(num14) - _E015(num13));
			float num16 = Mathf.Exp((0f - num15) * (x3 + w3));
			float num17 = Mathf.Exp((0f - num15) * (y2 + w3));
			float num18 = Mathf.Exp((0f - num15) * (z2 + w3));
			num7 += num16 * num12;
			num8 += num17 * num12;
			num9 += num18 * num12;
			rhs += vector2;
		}
		float num19 = SunSkyColor.r * num7 * x4;
		float num20 = SunSkyColor.g * num8 * y3;
		float num21 = SunSkyColor.b * num9 * z3;
		float num22 = SunSkyColor.r * num7 * w4;
		float num23 = SunSkyColor.g * num8 * w4;
		float num24 = SunSkyColor.b * num9 * w4;
		float num25 = 0f;
		float num26 = 0f;
		float num27 = 0f;
		float num28 = Vector3.Dot(LocalSunDirection, _E000);
		float num29 = num28 * num28;
		float num30 = _E017(num29);
		num25 += num30 * num19;
		num26 += num30 * num20;
		num27 += num30 * num21;
		if (_E001)
		{
			float num31 = _E016(num28, num29);
			num25 += num31 * num22;
			num26 += num31 * num23;
			num27 += num31 * num24;
		}
		Color color = _E018(_E000);
		num25 += color.r;
		num26 += color.g;
		num27 += color.b;
		if (_E001)
		{
			Color color2 = _E019(_E000);
			num25 += color2.r;
			num26 += color2.g;
			num27 += color2.b;
		}
		num25 = Mathf.Lerp(num25, CloudColor.r, Atmosphere.Fogginess);
		num26 = Mathf.Lerp(num26, CloudColor.g, Atmosphere.Fogginess);
		num27 = Mathf.Lerp(num27, CloudColor.b, Atmosphere.Fogginess);
		num25 = Mathf.Lerp(num25, AmbientColor.r, 0.5f);
		num26 = Mathf.Lerp(num26, AmbientColor.g, 0.5f);
		num27 = Mathf.Lerp(num27, AmbientColor.b, 0.5f);
		num25 = Mathf.Pow(num25 * Atmosphere.Brightness, Atmosphere.Contrast);
		num26 = Mathf.Pow(num26 * Atmosphere.Brightness, Atmosphere.Contrast);
		num27 = Mathf.Pow(num27 * Atmosphere.Brightness, Atmosphere.Contrast);
		return new Color(num25, num26, num27, 1f);
	}

	protected void OnEnable()
	{
		Components = GetComponent<TOD_Components>();
		Components._E000();
		Resources = GetComponent<TOD_Resources>();
		Resources._E000();
		LateUpdate();
		TOD_Sky.m__E003.Add(this);
		Initialized = true;
	}

	protected void OnDisable()
	{
		TOD_Sky.m__E003.Remove(this);
		if ((bool)Probe)
		{
			UnityEngine.Object.Destroy(Probe.gameObject);
		}
	}

	protected void Start()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		Vector2 mainTextureScale = Resources.BillboardMaterial.mainTextureScale;
		int num = Mathf.RoundToInt(1f / mainTextureScale.x);
		int num2 = Mathf.RoundToInt(1f / mainTextureScale.y);
		Mesh[] array = new Mesh[2 * num * num2];
		for (int i = 0; i < num2; i++)
		{
			for (int j = 0; j < num; j++)
			{
				array[i * num + j] = TOD_Resources._E001(new Vector2(j, i), new Vector2(j + 1, i + 1));
			}
		}
		for (int k = 0; k < num2; k++)
		{
			for (int l = 0; l < num; l++)
			{
				array[num * num2 + k * num + l] = TOD_Resources._E001(new Vector2(l + 1, k), new Vector2(l, k + 1));
			}
		}
		for (int m = 0; m < Clouds.Billboards; m++)
		{
			GameObject gameObject = new GameObject(_E914._E000(23665) + m);
			gameObject.transform.parent = Components.Billboards.transform;
			float num3 = UnityEngine.Random.Range(0.3f, 0.4f);
			gameObject.transform.localScale = new Vector3(num3, num3 * 0.5f, 1f);
			float f = (float)Math.PI * 2f * ((float)m / (float)Clouds.Billboards);
			gameObject.transform.localPosition = 0.95f * new Vector3(Mathf.Sin(f), UnityEngine.Random.Range(0.1f, 0.2f), Mathf.Cos(f)).normalized;
			gameObject.transform.LookAt(Components.DomeTransform.position);
			MeshFilter meshFilter = gameObject.AddComponent<MeshFilter>();
			meshFilter.sharedMesh = array[UnityEngine.Random.Range(0, array.Length)];
			MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
			meshRenderer.sharedMaterial = Resources.BillboardMaterial;
		}
	}

	protected void LateUpdate()
	{
		_E01E();
		_E01F();
		_E00D();
		_E00E();
		_E00F();
		_E010();
	}

	protected void OnValidate()
	{
		Cycle.DateTime = Cycle.DateTime;
	}

	private void _E01E()
	{
		float num = 0f - Atmosphere.Directionality;
		float num2 = num * num;
		this.m__E008.x = 1.5f * ((1f - num2) / (2f + num2));
		this.m__E008.y = 1f + num2;
		this.m__E008.z = 2f * num;
		float num3 = 0.002f * Atmosphere.MieMultiplier;
		float num4 = 0.002f * Atmosphere.RayleighMultiplier;
		float x = num4 * 40f * 5.2701645f;
		float y = num4 * 40f * 9.473284f;
		float z = num4 * 40f * 19.643803f;
		float w = num3 * 40f;
		this.m__E009.x = x;
		this.m__E009.y = y;
		this.m__E009.z = z;
		this.m__E009.w = w;
		float x2 = num4 * 4f * (float)Math.PI * 5.2701645f;
		float y2 = num4 * 4f * (float)Math.PI * 9.473284f;
		float z2 = num4 * 4f * (float)Math.PI * 19.643803f;
		float w2 = num3 * 4f * (float)Math.PI;
		this.m__E00A.x = x2;
		this.m__E00A.y = y2;
		this.m__E00A.z = z2;
		this.m__E00A.w = w2;
		this.m__E00B.x = 1f;
		this.m__E00B.y = 1f;
		this.m__E00B.z = 1.025f;
		this.m__E00B.w = 1.050625f;
		this.m__E00C.x = 40.00004f;
		this.m__E00C.y = 0.25f;
		this.m__E00C.z = 160.00015f;
		this.m__E00C.w = 0.0001f;
	}

	private void _E01F()
	{
		float f = (float)Math.PI / 180f * World.Latitude;
		float num = Mathf.Sin(f);
		float num2 = Mathf.Cos(f);
		float longitude = World.Longitude;
		float num3 = (float)Math.PI / 2f;
		int year = Cycle.Year;
		int month = Cycle.Month;
		int day = Cycle.Day;
		float num4 = Cycle.Hour - World.UTC;
		float num5 = (float)(367 * year - 7 * (year + (month + 9) / 12) / 4 + 275 * month / 9 + day - 730530) + num4 / 24f;
		float num6 = 23.4393f - 3.563E-07f * num5;
		float f2 = (float)Math.PI / 180f * num6;
		float num7 = Mathf.Sin(f2);
		float num8 = Mathf.Cos(f2);
		float num9 = 282.9404f + 4.70935E-05f * num5;
		float num10 = 0.016709f - 1.151E-09f * num5;
		float num11 = 356.047f + 0.98560023f * num5;
		float num12 = (float)Math.PI / 180f * num11;
		float num13 = Mathf.Sin(num12);
		float num14 = Mathf.Cos(num12);
		float f3 = num12 + num10 * num13 * (1f + num10 * num14);
		float num15 = Mathf.Sin(f3);
		float num16 = Mathf.Cos(f3);
		float num17 = num16 - num10;
		float num18 = Mathf.Sqrt(1f - num10 * num10) * num15;
		float num19 = 57.29578f * Mathf.Atan2(num18, num17);
		float num20 = Mathf.Sqrt(num17 * num17 + num18 * num18);
		float num21 = num19 + num9;
		float f4 = (float)Math.PI / 180f * num21;
		float num22 = Mathf.Sin(f4);
		float num23 = Mathf.Cos(f4);
		float num24 = num20 * num23;
		float num25 = num20 * num22;
		float num26 = num24;
		float num27 = num25 * num8;
		float y = num25 * num7;
		float num28 = Mathf.Atan2(num27, num26);
		float f5 = Mathf.Atan2(y, Mathf.Sqrt(num26 * num26 + num27 * num27));
		float num29 = Mathf.Sin(f5);
		float num30 = Mathf.Cos(f5);
		float num31 = num19 + num9;
		float num32 = num31 + 180f;
		float num33 = num32 + 15f * num4;
		float num34 = (float)Math.PI / 180f * (num33 + longitude);
		float f6 = num34 - num28;
		float num35 = Mathf.Sin(f6);
		float num36 = Mathf.Cos(f6);
		float num37 = num36 * num30;
		float num38 = num35 * num30;
		float num39 = num29;
		float num40 = num37 * num - num39 * num2;
		float num41 = num38;
		float y2 = num37 * num2 + num39 * num;
		float num42 = Mathf.Atan2(num41, num40) + (float)Math.PI;
		float num43 = Mathf.Atan2(y2, Mathf.Sqrt(num40 * num40 + num41 * num41));
		float num44 = num3 - num43;
		float num45 = num42;
		float num88;
		float num89;
		if (Moon.Position == TOD_MoonPositionType.Realistic)
		{
			float num46 = 125.1228f - 0.05295381f * num5;
			float num47 = 5.1454f;
			float num48 = 318.0634f + 0.16435732f * num5;
			float num49 = 60.2666f;
			float num50 = 0.0549f;
			float num51 = 115.3654f + 13.064993f * num5;
			float f7 = (float)Math.PI / 180f * num46;
			float num52 = Mathf.Sin(f7);
			float num53 = Mathf.Cos(f7);
			float f8 = (float)Math.PI / 180f * num47;
			float num54 = Mathf.Sin(f8);
			float num55 = Mathf.Cos(f8);
			float num56 = (float)Math.PI / 180f * num51;
			float num57 = Mathf.Sin(num56);
			float num58 = Mathf.Cos(num56);
			float f9 = num56 + num50 * num57 * (1f + num50 * num58);
			float num59 = Mathf.Sin(f9);
			float num60 = Mathf.Cos(f9);
			float num61 = num49 * (num60 - num50);
			float num62 = num49 * (Mathf.Sqrt(1f - num50 * num50) * num59);
			float num63 = 57.29578f * Mathf.Atan2(num62, num61);
			float num64 = Mathf.Sqrt(num61 * num61 + num62 * num62);
			float num65 = num63 + num48;
			float f10 = (float)Math.PI / 180f * num65;
			float num66 = Mathf.Sin(f10);
			float num67 = Mathf.Cos(f10);
			float num68 = num64 * (num53 * num67 - num52 * num66 * num55);
			float num69 = num64 * (num52 * num67 + num53 * num66 * num55);
			float num70 = num64 * (num66 * num54);
			float num71 = num68;
			float num72 = num69;
			float num73 = num70;
			float num74 = num71;
			float num75 = num72 * num8 - num73 * num7;
			float y3 = num72 * num7 + num73 * num8;
			float num76 = Mathf.Atan2(num75, num74);
			float f11 = Mathf.Atan2(y3, Mathf.Sqrt(num74 * num74 + num75 * num75));
			float num77 = Mathf.Sin(f11);
			float num78 = Mathf.Cos(f11);
			float f12 = num34 - num76;
			float num79 = Mathf.Sin(f12);
			float num80 = Mathf.Cos(f12);
			float num81 = num80 * num78;
			float num82 = num79 * num78;
			float num83 = num77;
			float num84 = num81 * num - num83 * num2;
			float num85 = num82;
			float y4 = num81 * num2 + num83 * num;
			float num86 = Mathf.Atan2(num85, num84) + (float)Math.PI;
			float num87 = Mathf.Atan2(y4, Mathf.Sqrt(num84 * num84 + num85 * num85));
			num88 = num3 - num87;
			num89 = num86;
		}
		else
		{
			num88 = num44 - (float)Math.PI;
			num89 = num45;
		}
		SunZenith = 57.29578f * num44;
		MoonZenith = 57.29578f * num88;
		Quaternion quaternion = Quaternion.Euler(90f - World.Latitude, 0f, 0f) * Quaternion.Euler(0f, World.Longitude, 0f) * Quaternion.Euler(0f, num34 * 57.29578f, 0f);
		if (Stars.Position == TOD_StarsPositionType.Rotating)
		{
			Components.SpaceTransform.localRotation = quaternion;
		}
		else
		{
			Components.SpaceTransform.localRotation = Quaternion.identity;
		}
		Vector3 localPosition = _E001(num44, num45);
		Components.SunTransform.localPosition = localPosition;
		Components.SunTransform.LookAt(Components.DomeTransform.position, Components.SunTransform.up);
		Vector3 localPosition2 = _E001(num88, num89);
		Vector3 worldUp = quaternion * -Vector3.right;
		Components.MoonTransform.localPosition = localPosition2;
		Components.MoonTransform.LookAt(Components.DomeTransform.position, worldUp);
		float num90 = 2f * Mathf.Tan((float)Math.PI / 90f * Sun.MeshSize);
		Vector3 localScale = new Vector3(num90, num90, num90);
		Components.SunTransform.localScale = localScale;
		float num91 = 2f * Mathf.Tan((float)Math.PI / 180f * Moon.MeshSize);
		Vector3 localScale2 = new Vector3(num91, num91, num91);
		Components.MoonTransform.localScale = localScale2;
		bool flag = Components.SunTransform.localPosition.y > 0f - num90;
		Components.SunRenderer.enabled = flag;
		bool flag2 = Components.MoonTransform.localPosition.y > 0f - num91;
		Components.MoonRenderer.enabled = flag2;
		bool flag3 = Clouds.Density > 0f;
		Components.CloudRenderer.enabled = flag3;
		bool flag4 = Components.ShadowMaterial != null && Clouds.ShadowStrength != 0f;
		Components.ShadowProjector.enabled = flag4;
		bool flag5 = true;
		Components.SpaceRenderer.enabled = flag5;
		bool flag6 = true;
		Components.AtmosphereRenderer.enabled = flag6;
		bool flag7 = Components.Rays != null;
		Components.ClearRenderer.enabled = flag7;
		LerpValue = Mathf.InverseLerp(110f, 80f, SunZenith);
		float time = 1f - LerpValue;
		float num92 = 1f - Atmosphere.Fogginess;
		float num93 = ((Moon.Position != TOD_MoonPositionType.Realistic) ? Mathf.Clamp01((90f + num88 * 57.29578f) / 5f) : Mathf.Clamp01((90f - num88 * 57.29578f) / 5f));
		float num94 = Mathf.Clamp01(num92 * (LerpValue - 0.1f) / 0.9f);
		float num95 = Mathf.Clamp01(num92 * num93 * (0.1f - LerpValue) / 0.1f);
		num95 = Mathf.Clamp01(num92 * num93);
		float num96 = Day.ColorMultiplier * num94;
		SunLightColor = global::_E01A._E000(Day.LightColor.Evaluate(time), num96);
		float num97 = Night.ColorMultiplier * num95;
		MoonLightColor = global::_E01A._E000(Night.LightColor.Evaluate(time), num97);
		float num98 = Day.ColorMultiplier * num94;
		SunRayColor = global::_E01A._E000(Day.RayColor.Evaluate(time), num98);
		float num99 = 0.25f * Night.ColorMultiplier * num95;
		MoonRayColor = global::_E01A._E000(Night.RayColor.Evaluate(time), num99);
		float colorMultiplier = Day.ColorMultiplier;
		SunSkyColor = global::_E01A._E000(Day.SkyColor.Evaluate(time), colorMultiplier);
		float num100 = 0.25f * Night.ColorMultiplier;
		MoonSkyColor = global::_E01A._E000(Night.SkyColor.Evaluate(time), num100);
		float colorMultiplier2 = Day.ColorMultiplier;
		SunMeshColor = global::_E01A._E000(Sun.MeshColor.Evaluate(time), colorMultiplier2);
		float colorMultiplier3 = Night.ColorMultiplier;
		MoonMeshColor = global::_E01A._E000(Moon.MeshColor.Evaluate(time), colorMultiplier3);
		float num101 = Day.ColorMultiplier * Clouds.Brightness;
		Color b = global::_E01A._E000(Day.CloudColor.Evaluate(time), num101);
		float num102 = 0.25f * Night.ColorMultiplier * Clouds.Brightness;
		Color a = global::_E01A._E000(Night.CloudColor.Evaluate(time), num102);
		CloudColor = Color.Lerp(a, b, LerpValue);
		float colorMultiplier4 = Day.ColorMultiplier;
		Color b2 = global::_E01A._E000(Day.AmbientColor.Evaluate(time), colorMultiplier4);
		float num103 = 0.25f * Night.ColorMultiplier;
		Color a2 = global::_E01A._E000(Night.AmbientColor.Evaluate(time), num103);
		GroundColor = Color.Lerp(a2, b2, LerpValue);
		float colorMultiplier5 = Day.ColorMultiplier;
		Color b3 = global::_E01A._E000(Day.AmbientColor.Evaluate(time), colorMultiplier5);
		float num104 = 0.5f * Night.ColorMultiplier;
		Color a3 = global::_E01A._E000(Night.AmbientColor.Evaluate(time), num104);
		AmbientColor = Color.Lerp(a3, b3, LerpValue);
		float num105 = 0.25f * Night.ColorMultiplier * num93;
		MoonHaloColor = global::_E01A._E000(Moon.HaloColor.Evaluate(time), num105);
		float shadowStrength;
		float intensity;
		if (LerpValue > 0.1f)
		{
			IsDay = true;
			IsNight = false;
			shadowStrength = Day.ShadowStrength;
			intensity = Mathf.Lerp(0f, Day.LightIntensity, num94);
			Color sunLightColor = SunLightColor;
			RayColor = SunRayColor;
		}
		else
		{
			IsDay = false;
			IsNight = true;
			shadowStrength = Night.ShadowStrength;
			intensity = Mathf.Lerp(0f, Night.LightIntensity, num95);
			Color sunLightColor = MoonLightColor;
			RayColor = MoonRayColor;
		}
		Components.LightSource.intensity = intensity;
		Components.LightSource.shadowStrength = shadowStrength;
		if (!Application.isPlaying || this.m__E005 >= Light.UpdateInterval)
		{
			this.m__E005 = 0f;
			Vector3 vector = ((!IsNight) ? _E001(Mathf.Min(num44, (1f - Light.MinimumHeight) * (float)Math.PI / 2f), num45) : _E001(Mathf.Min(num88, (1f - Light.MinimumHeight) * (float)Math.PI / 2f), num89));
			Components.LightTransform.rotation = Quaternion.LookRotation(Components.DomeTransform.position - vector);
		}
		else
		{
			this.m__E005 += Time.deltaTime;
		}
		SunDirection = -Components.SunTransform.forward;
		LocalSunDirection = Components.DomeTransform.InverseTransformDirection(SunDirection);
		MoonDirection = -Components.MoonTransform.forward;
		LocalMoonDirection = Components.DomeTransform.InverseTransformDirection(MoonDirection);
		LightDirection = Vector3.Lerp(MoonDirection, SunDirection, LerpValue * LerpValue);
		LocalLightDirection = Components.DomeTransform.InverseTransformDirection(LightDirection);
	}
}
