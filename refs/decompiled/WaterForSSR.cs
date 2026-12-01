using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[ExecuteInEditMode]
[_E0CE(20001)]
public class WaterForSSR : MonoBehaviour
{
	[Serializable]
	public class TextureBlendSetting
	{
		public float Scale = 0.1f;

		public Vector2 MovementDirection = Vector2.one;

		[Range(0f, 1f)]
		public float Blend = 0.5f;

		public Vector4 _E000()
		{
			return new Vector4(MovementDirection.x, MovementDirection.y, Scale, Blend);
		}
	}

	private readonly _E8C9 m__E000 = new _E8C9(_E914._E000(91563), CameraEvent.BeforeReflections);

	public Shader WaterShader;

	[Space]
	[Header("Textures")]
	public Texture Normals;

	public Texture NormalsDetails;

	public float NormalsDetailsMipMapBias;

	public Texture Foam;

	[Space(32f)]
	[Header("Layers Settings")]
	public TextureBlendSetting NormalsA;

	public TextureBlendSetting NormalsB;

	public TextureBlendSetting NormalsDetails0;

	[Space]
	public TextureBlendSetting FoamA;

	public TextureBlendSetting FoamB;

	[Header("Depth Settings")]
	[Space(32f)]
	public float BorderFade;

	public float BorderFadeDistStart;

	public float BorderFadeDistRange;

	public float DepthFade;

	public float DepthColorFade;

	public float DepthRefractions;

	[ColorUsage(false)]
	public Color DepthColorDeep;

	[ColorUsage(false)]
	public Color DepthColorShallow;

	[Header("Other")]
	[Space(32f)]
	public float Bumpiness;

	[Space]
	public float RippleScale;

	public float RippleBumpness;

	[Space]
	public float FoamSize;

	public float FoamIntensity;

	[ColorUsage(false)]
	public Color FoamColor;

	[Space]
	[Range(0f, 1f)]
	public float FresnelIntensity = 0.9f;

	public float FresnelPower = 5f;

	[Space]
	public float AdditionalCubemapReflectionMinWetting = 0.05f;

	public float AdditionalCubemapReflectionMaxWetting = 0.35f;

	public AnimationCurve ReflectionWettingFunc = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	public Color ReflectionColor;

	[ColorUsage(false)]
	public Color DiffuseColor;

	public Renderer[] WaterPlanes;

	private Material m__E001;

	private RenderTexture _E002;

	private void Start()
	{
		OnValidate();
	}

	private void Update()
	{
		if (!(this.m__E001 == null))
		{
			float t = 0f;
			if (WeatherController.Instance != null)
			{
				t = ReflectionWettingFunc.Evaluate(RainController.Intensity);
			}
			this.m__E001.SetFloat(_E914._E000(91536), Mathf.Lerp(AdditionalCubemapReflectionMinWetting, AdditionalCubemapReflectionMaxWetting, t));
		}
	}

	private void OnRenderObject()
	{
		if (_E002 == null)
		{
			_E002 = new RenderTexture(128, 128, 0)
			{
				isCubemap = true
			};
		}
		Camera current = Camera.current;
		if ((bool)current && this.m__E000.OnRenderObject(out var buffer))
		{
			_E000(buffer, current);
		}
	}

	private void OnValidate()
	{
		if (float.IsNaN(NormalsA.Blend) || float.IsNaN(NormalsB.Blend) || float.IsNaN(NormalsDetails0.Blend))
		{
			NormalsA.Blend = (NormalsB.Blend = (NormalsDetails0.Blend = 0.5f));
		}
		float num = NormalsA.Blend + NormalsB.Blend + NormalsDetails0.Blend;
		num = 1f / num;
		NormalsA.Blend *= num;
		NormalsB.Blend *= num;
		NormalsDetails0.Blend *= num;
		if (float.IsNaN(FoamA.Blend) || float.IsNaN(FoamB.Blend))
		{
			FoamA.Blend = (FoamB.Blend = 0.5f);
		}
		num = FoamA.Blend + FoamB.Blend;
		num = 1f / num;
		FoamA.Blend *= num;
		FoamB.Blend *= num;
		_E001();
		foreach (KeyValuePair<Camera, CommandBuffer> camera in this.m__E000.Cameras)
		{
			_E000(camera.Value, camera.Key);
		}
	}

	private void _E000(CommandBuffer _E000, Camera _E001)
	{
		_E000.Clear();
		int num = Shader.PropertyToID(_E914._E000(96883));
		_E000.GetTemporaryRT(num, -1, -1, 16, FilterMode.Point, RenderTextureFormat.ARGB32);
		_E000.Blit(BuiltinRenderTextureType.GBuffer0, num);
		_E000.SetGlobalTexture(num, num);
		RenderTargetIdentifier[] colors = new RenderTargetIdentifier[4]
		{
			BuiltinRenderTextureType.GBuffer0,
			BuiltinRenderTextureType.GBuffer1,
			BuiltinRenderTextureType.GBuffer2,
			(!_E001.hdr) ? BuiltinRenderTextureType.GBuffer3 : BuiltinRenderTextureType.CameraTarget
		};
		_E000.SetRenderTarget(colors, BuiltinRenderTextureType.CameraTarget);
		this._E001();
		Renderer[] waterPlanes = WaterPlanes;
		foreach (Renderer renderer in waterPlanes)
		{
			_E000.DrawRenderer(renderer, this.m__E001, 0, 0);
		}
		_E000.SetRenderTarget(BuiltinRenderTextureType.CameraTarget, BuiltinRenderTextureType.CameraTarget);
		Renderer[] waterPlanes2 = WaterPlanes;
		foreach (Renderer renderer2 in waterPlanes2)
		{
			_E000.DrawRenderer(renderer2, this.m__E001, 0, 1);
		}
		_E000.ReleaseTemporaryRT(num);
	}

	private void _E001()
	{
		if (this.m__E001 == null)
		{
			this.m__E001 = new Material(WaterShader);
		}
		NormalsDetails.mipMapBias = NormalsDetailsMipMapBias;
		this.m__E001.SetTexture(_E914._E000(96870), Normals);
		this.m__E001.SetTexture(_E914._E000(96877), NormalsDetails);
		this.m__E001.SetTexture(_E914._E000(96861), Foam);
		this.m__E001.SetVector(_E914._E000(96836), new Vector4(DepthFade, DepthRefractions, DepthColorFade, BorderFade));
		this.m__E001.SetVector(_E914._E000(96817), new Vector4(BorderFadeDistStart, 1f / BorderFadeDistRange));
		this.m__E001.SetFloat(_E914._E000(96805), Bumpiness);
		this.m__E001.SetColor(_E914._E000(96786), DepthColorDeep);
		this.m__E001.SetColor(_E914._E000(96770), DepthColorShallow);
		this.m__E001.SetVector(_E914._E000(97015), new Vector4(FoamSize, 1f / FoamSize, FoamIntensity));
		this.m__E001.SetColor(_E914._E000(97021), FoamColor);
		this.m__E001.SetColor(_E914._E000(97002), ReflectionColor);
		this.m__E001.SetColor(_E914._E000(96985), DiffuseColor);
		this.m__E001.SetVector(_E914._E000(96971), NormalsA._E000());
		this.m__E001.SetVector(_E914._E000(96944), NormalsB._E000());
		this.m__E001.SetVector(_E914._E000(96957), NormalsDetails0._E000());
		this.m__E001.SetVector(_E914._E000(96938), FoamA._E000());
		this.m__E001.SetVector(_E914._E000(96919), FoamB._E000());
		float t = 0f;
		if (WeatherController.Instance != null)
		{
			t = ReflectionWettingFunc.Evaluate(RainController.Intensity);
		}
		this.m__E001.SetFloat(_E914._E000(91536), Mathf.Lerp(AdditionalCubemapReflectionMinWetting, AdditionalCubemapReflectionMaxWetting, t));
		this.m__E001.SetFloat(_E914._E000(96924), RippleScale);
		this.m__E001.SetFloat(_E914._E000(96911), RippleBumpness);
		this.m__E001.SetVector(_E914._E000(97151), new Vector4(FresnelIntensity, FresnelPower));
	}
}
