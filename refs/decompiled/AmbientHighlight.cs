using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[ExecuteInEditMode]
[_E0CE(19100)]
public class AmbientHighlight : MonoBehaviour
{
	[Serializable]
	private struct AmbientDirectionalLight
	{
		public Transform LightTransform;

		public Color Color;

		public float Intensity;
	}

	[Serializable]
	private class HighlightSettings
	{
		public float HighlightMinMultiplier = 0.2f;

		public float HighlightMaxMultiplier = 1.7f;

		public AnimationCurve HighlightIntensityCurve = new AnimationCurve(new Keyframe(-1f, 0f), new Keyframe(0f, 0f), new Keyframe(0.3f, 1f));

		public WetRenderer.StencilType StencilTypeToUse = WetRenderer.StencilType.Hands;

		[HideInInspector]
		public Material HighlightMaterial;
	}

	[_E83F("Use method SetSH to set spherical harmonics")]
	public Shader ScreenAmbientShader;

	public float AmbientBlur = 1f;

	[SerializeField]
	private HighlightSettings[] _highlightSettings;

	[SerializeField]
	private AmbientDirectionalLight[] _additionalLights;

	private Material m__E000;

	private _E8C9 m__E001 = new _E8C9(_E914._E000(92294), CameraEvent.AfterLighting);

	private static Mesh m__E002;

	private static readonly Matrix4x4 m__E003;

	private static int _E004;

	private static int _E005;

	private static int[] _E006;

	private static int[] _E007;

	private static int _E008;

	private static int _E009;

	static AmbientHighlight()
	{
		AmbientHighlight.m__E003 = Matrix4x4.identity;
	}

	public void OnRenderObject()
	{
		if (_highlightSettings != null && _highlightSettings.Length != 0)
		{
			Camera current = Camera.current;
			if ((bool)current && !(WeatherController.Instance == null) && !(WeatherController.Instance.PlayerCamera == null) && (current.name.Contains(_E914._E000(92532)) || !(current != WeatherController.Instance.PlayerCamera)))
			{
				this.m__E001.OnRenderObject(out var buffer);
				_E000(buffer, current);
			}
		}
	}

	private void _E000(CommandBuffer _E000, Camera _E001)
	{
		if (!AmbientHighlight.m__E002)
		{
			AmbientHighlight.m__E002 = _E003();
		}
		_E000.Clear();
		BlendMode blendMode = (_E001.hdr ? BlendMode.One : BlendMode.DstColor);
		BlendMode blendMode2 = (_E001.hdr ? BlendMode.One : BlendMode.Zero);
		_E000.SetGlobalFloat(_E004, (float)blendMode);
		_E000.SetGlobalFloat(_E005, (float)blendMode2);
		_E000.SetRenderTarget(BuiltinRenderTextureType.CurrentActive, BuiltinRenderTextureType.CurrentActive);
		if (TOD_Sky.Instance == null || this.m__E000 == null)
		{
			return;
		}
		float y = TOD_Sky.Instance.SunDirection.y;
		HighlightSettings[] highlightSettings = _highlightSettings;
		foreach (HighlightSettings highlightSettings2 in highlightSettings)
		{
			if (!(highlightSettings2.HighlightMaterial == null))
			{
				float value = Mathf.Lerp(highlightSettings2.HighlightMinMultiplier, highlightSettings2.HighlightMaxMultiplier, highlightSettings2.HighlightIntensityCurve.Evaluate(y));
				highlightSettings2.HighlightMaterial.SetFloat(_E914._E000(92536), value);
				highlightSettings2.HighlightMaterial.SetFloat(_E009, (float)highlightSettings2.StencilTypeToUse);
				_E000.DrawMesh(AmbientHighlight.m__E002, AmbientHighlight.m__E003, highlightSettings2.HighlightMaterial);
			}
		}
	}

	private void _E001()
	{
		this.m__E000 = new Material(ScreenAmbientShader);
		_E004 = Shader.PropertyToID(_E914._E000(92499));
		_E005 = Shader.PropertyToID(_E914._E000(92505));
		_E009 = Shader.PropertyToID(_E914._E000(92487));
		_E006 = new int[3]
		{
			Shader.PropertyToID(_E914._E000(92466)),
			Shader.PropertyToID(_E914._E000(92468)),
			Shader.PropertyToID(_E914._E000(92478))
		};
		_E007 = new int[3]
		{
			Shader.PropertyToID(_E914._E000(92448)),
			Shader.PropertyToID(_E914._E000(92458)),
			Shader.PropertyToID(_E914._E000(92460))
		};
		_E008 = Shader.PropertyToID(_E914._E000(92438));
		this.m__E000.SetFloat(_E914._E000(92441), 1f / AmbientBlur);
		HighlightSettings[] highlightSettings = _highlightSettings;
		foreach (HighlightSettings highlightSettings2 in highlightSettings)
		{
			if (highlightSettings2.HighlightMaterial == null)
			{
				highlightSettings2.HighlightMaterial = new Material(this.m__E000);
			}
		}
		foreach (KeyValuePair<Camera, CommandBuffer> camera in this.m__E001.Cameras)
		{
			_E000(camera.Value, camera.Key);
		}
	}

	private void OnValidate()
	{
		_E001();
	}

	private void Start()
	{
		_E001();
	}

	private void OnEnable()
	{
		_E001();
	}

	private void OnDisable()
	{
		this.m__E001._E002();
		HighlightSettings[] highlightSettings = _highlightSettings;
		foreach (HighlightSettings highlightSettings2 in highlightSettings)
		{
			if (highlightSettings2.HighlightMaterial != null)
			{
				UnityEngine.Object.DestroyImmediate(highlightSettings2.HighlightMaterial);
				highlightSettings2.HighlightMaterial = null;
			}
		}
	}

	public void _E002(SphericalHarmonicsL2 _E000)
	{
		AmbientDirectionalLight[] additionalLights = _additionalLights;
		for (int i = 0; i < additionalLights.Length; i++)
		{
			AmbientDirectionalLight ambientDirectionalLight = additionalLights[i];
			if (!(ambientDirectionalLight.LightTransform == null))
			{
				_E000.AddDirectionalLight(-ambientDirectionalLight.LightTransform.forward, ambientDirectionalLight.Color, ambientDirectionalLight.Intensity);
			}
		}
		HighlightSettings[] highlightSettings = _highlightSettings;
		foreach (HighlightSettings highlightSettings2 in highlightSettings)
		{
			if (!(highlightSettings2.HighlightMaterial == null))
			{
				highlightSettings2.HighlightMaterial.SetVector(_E008, new Vector4(_E000[0, 8], _E000[1, 8], _E000[2, 8], 1f));
				for (int k = 0; k < 3; k++)
				{
					highlightSettings2.HighlightMaterial.SetVector(_E006[k], new Vector4(_E000[k, 3], _E000[k, 1], _E000[k, 2], _E000[k, 0] - _E000[k, 6]));
					highlightSettings2.HighlightMaterial.SetVector(_E007[k], new Vector4(_E000[k, 4], _E000[k, 5], _E000[k, 6] * 3f, _E000[k, 7]));
				}
			}
		}
	}

	public static Mesh _E003()
	{
		float z = 0.1f;
		Vector3[] vertices = new Vector3[4]
		{
			new Vector3(-1f, -1f, z),
			new Vector3(1f, -1f, z),
			new Vector3(-1f, 1f, z),
			new Vector3(1f, 1f, z)
		};
		Vector2[] uv = new Vector2[4]
		{
			new Vector2(0f, 0f),
			new Vector2(1f, 0f),
			new Vector2(0f, 1f),
			new Vector2(1f, 1f)
		};
		int[] triangles = new int[6] { 0, 1, 3, 3, 2, 0 };
		Mesh mesh = new Mesh();
		mesh.vertices = vertices;
		mesh.uv = uv;
		mesh.triangles = triangles;
		Mesh mesh2 = mesh;
		mesh2.RecalculateBounds();
		mesh2.name = _E914._E000(92420);
		return mesh2;
	}
}
