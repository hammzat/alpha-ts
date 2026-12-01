using UnityEngine;

[RequireComponent(typeof(Camera))]
[ExecuteInEditMode]
[AddComponentMenu("Time of Day/Camera God Rays")]
public class TOD_Rays : TOD_ImageEffect
{
	public enum ResolutionType
	{
		Low,
		Normal,
		High
	}

	public enum BlendModeType
	{
		Screen,
		Add
	}

	private const int _E000 = 2;

	private const int _E001 = 3;

	private const int _E002 = 1;

	private const int _E003 = 0;

	private const int _E004 = 4;

	public Shader GodRayShader;

	public Shader ScreenClearShader;

	public ResolutionType Resolution = ResolutionType.Normal;

	public BlendModeType BlendMode;

	[_E019(0f, 4f)]
	public int BlurIterations = 2;

	[_E017(0f)]
	public float BlurRadius = 2f;

	[_E017(0f)]
	public float Intensity = 1f;

	[_E017(0f)]
	public float MaxRadius = 0.5f;

	public bool UseDepthTexture = true;

	private Material _E005;

	private Material _E006;

	protected void OnEnable()
	{
		if (!GodRayShader)
		{
			GodRayShader = Shader.Find(_E914._E000(22597));
		}
		if (!ScreenClearShader)
		{
			ScreenClearShader = Shader.Find(_E914._E000(22561));
		}
		_E005 = CreateMaterial(GodRayShader);
		_E006 = CreateMaterial(ScreenClearShader);
	}

	protected void OnDisable()
	{
		if ((bool)_E005)
		{
			Object.DestroyImmediate(_E005);
		}
		if ((bool)_E006)
		{
			Object.DestroyImmediate(_E006);
		}
	}

	protected void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (!CheckSupport(UseDepthTexture))
		{
			Graphics.Blit(source, destination);
			return;
		}
		sky.Components.Rays = this;
		int width;
		int height;
		int depthBuffer;
		if (Resolution == ResolutionType.High)
		{
			width = source.width;
			height = source.height;
			depthBuffer = 0;
		}
		else if (Resolution == ResolutionType.Normal)
		{
			width = source.width / 2;
			height = source.height / 2;
			depthBuffer = 0;
		}
		else
		{
			width = source.width / 4;
			height = source.height / 4;
			depthBuffer = 0;
		}
		Vector3 vector = cam.WorldToViewportPoint(sky.Components.LightTransform.position);
		_E005.SetVector(_E914._E000(22529), new Vector4(1f, 1f, 0f, 0f) * BlurRadius);
		_E005.SetVector(_E914._E000(22540), new Vector4(vector.x, vector.y, vector.z, MaxRadius));
		RenderTexture temporary = RenderTexture.GetTemporary(width, height, depthBuffer);
		RenderTexture renderTexture = null;
		if (UseDepthTexture)
		{
			Graphics.Blit(source, temporary, _E005, 2);
		}
		else
		{
			Graphics.Blit(source, temporary, _E005, 3);
		}
		DrawBorder(temporary, _E006);
		float num = BlurRadius * 0.0013020834f;
		_E005.SetVector(_E914._E000(22529), new Vector4(num, num, 0f, 0f));
		_E005.SetVector(_E914._E000(22540), new Vector4(vector.x, vector.y, vector.z, MaxRadius));
		for (int i = 0; i < BlurIterations; i++)
		{
			renderTexture = RenderTexture.GetTemporary(width, height, depthBuffer);
			Graphics.Blit(temporary, renderTexture, _E005, 1);
			RenderTexture.ReleaseTemporary(temporary);
			num = BlurRadius * (((float)i * 2f + 1f) * 6f) / 768f;
			_E005.SetVector(_E914._E000(22529), new Vector4(num, num, 0f, 0f));
			temporary = RenderTexture.GetTemporary(width, height, depthBuffer);
			Graphics.Blit(renderTexture, temporary, _E005, 1);
			RenderTexture.ReleaseTemporary(renderTexture);
			num = BlurRadius * (((float)i * 2f + 2f) * 6f) / 768f;
			_E005.SetVector(_E914._E000(22529), new Vector4(num, num, 0f, 0f));
		}
		Vector4 vector2 = ((!((double)vector.z >= 0.0)) ? Vector4.zero : (Intensity * (Vector4)sky.RayColor));
		_E005.SetVector(_E914._E000(17444), vector2);
		_E005.SetTexture(_E914._E000(22781), temporary);
		if (BlendMode == BlendModeType.Screen)
		{
			Graphics.Blit(source, destination, _E005, 0);
		}
		else
		{
			Graphics.Blit(source, destination, _E005, 4);
		}
		RenderTexture.ReleaseTemporary(temporary);
	}
}
