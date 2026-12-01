using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class DistortNBlurCameraFX : MonoBehaviour
{
	private static readonly HashSet<DistortNBlurRenderer> m__E000;

	public Shader Shader;

	public float Distortion = 8f;

	[Range(1f, 4f)]
	public int BlurIterations = 1;

	[Range(0f, 4f)]
	public int BlurValuesIterations = 1;

	public float BlurValuesStrength = 1f;

	private Material m__E001;

	private Camera m__E002;

	private CommandBuffer m__E003;

	private bool m__E004;

	private RenderTexture _E005;

	private Vector4 _E006;

	private Material _E000
	{
		get
		{
			if (this.m__E001 != null)
			{
				return this.m__E001;
			}
			return this.m__E001 = new Material(Shader);
		}
	}

	static DistortNBlurCameraFX()
	{
		DistortNBlurCameraFX.m__E000 = new HashSet<DistortNBlurRenderer>();
	}

	private void Awake()
	{
		this.m__E002 = GetComponent<Camera>();
		OnEnable();
		OnValidate();
	}

	private void OnValidate()
	{
		_E006 = new Vector4(Distortion / (float)Screen.width, Distortion / (float)Screen.height, 0f, 0f);
	}

	public void OnPreCull()
	{
		if (base.gameObject.activeInHierarchy && base.enabled)
		{
			this.m__E003.Clear();
			this.m__E004 = DistortNBlurCameraFX.m__E000.Count == 0;
			if (!this.m__E004)
			{
				this.m__E004 = !_E002(this.m__E003, this.m__E002);
			}
		}
	}

	private void OnEnable()
	{
		OnDisable();
		if (this.m__E003 == null)
		{
			this.m__E003 = new CommandBuffer
			{
				name = _E914._E000(93313)
			};
		}
		this.m__E002.AddCommandBuffer(CameraEvent.BeforeImageEffectsOpaque, this.m__E003);
	}

	private void OnDisable()
	{
		if (this.m__E003 != null)
		{
			this.m__E002.RemoveCommandBuffer(CameraEvent.BeforeImageEffectsOpaque, this.m__E003);
		}
	}

	private void _E000(RenderTexture _E000)
	{
		int num = Screen.width >> 1;
		int num2 = Screen.height >> 1;
		if (_E005 == null)
		{
			_E005 = new RenderTexture(num, num2, 0, RenderTextureFormat.Default);
			_E005.Create();
		}
		RenderTexture temporary = RenderTexture.GetTemporary(num, num2, 0, RenderTextureFormat.Default);
		Graphics.Blit(_E000, _E005);
		Material mat = this._E000;
		for (int i = 0; i < BlurIterations; i++)
		{
			float num3 = 1 << i;
			Shader.SetGlobalVector(_E914._E000(93557), new Vector4(num3 / (float)num, 0f, 0f, 0f));
			Graphics.Blit(_E005, temporary, mat, 0);
			Shader.SetGlobalVector(_E914._E000(93557), new Vector4(0f, num3 / (float)num2, 0f, 0f));
			Graphics.Blit(temporary, _E005, mat, 0);
		}
		RenderTexture.ReleaseTemporary(temporary);
	}

	private void _E001(CommandBuffer _E000, int _E001)
	{
		if (_E001 >= 1)
		{
			int num = Shader.PropertyToID(_E914._E000(93541));
			int num2 = Shader.PropertyToID(_E914._E000(93535));
			_E000.GetTemporaryRT(num2, -1, -1, 0, FilterMode.Bilinear, RenderTextureFormat.Default);
			int num3 = Screen.width >> 1;
			int num4 = Screen.height >> 1;
			Material mat = this._E000;
			for (int i = 0; i < _E001; i++)
			{
				float num5 = (float)(1 << i) * BlurValuesStrength;
				_E000.SetGlobalVector(_E914._E000(93557), new Vector4(num5 / (float)num3, 0f, 0f, 0f));
				_E000.Blit(num, num2, mat, 0);
				_E000.SetGlobalVector(_E914._E000(93557), new Vector4(0f, num5 / (float)num4, 0f, 0f));
				_E000.Blit(num2, num, mat, 0);
			}
			_E000.ReleaseTemporaryRT(num2);
			_E000.SetGlobalTexture(_E914._E000(93541), num);
		}
	}

	private void OnRenderImage(RenderTexture src, RenderTexture dest)
	{
		if (this.m__E004)
		{
			Graphics.Blit(src, dest);
			return;
		}
		_E000(src);
		Material material = this._E000;
		material.SetVector(_E914._E000(17306), _E006);
		material.SetTexture(_E914._E000(93513), src);
		material.SetTexture(_E914._E000(93496), _E005);
		Graphics.Blit(src, dest, material, 1);
	}

	private bool _E002(CommandBuffer _E000, Camera _E001)
	{
		int num = Shader.PropertyToID(_E914._E000(93541));
		_E000.GetTemporaryRT(num, -1, -1, 0, FilterMode.Bilinear, RenderTextureFormat.Default);
		_E000.SetRenderTarget(num, BuiltinRenderTextureType.CurrentActive);
		_E000.ClearRenderTarget(clearDepth: false, clearColor: true, new Color(0.5f, 0.5f, 0f, 0f));
		Plane[] planes = GeometryUtility.CalculateFrustumPlanes(_E001);
		bool result = false;
		foreach (DistortNBlurRenderer item in DistortNBlurCameraFX.m__E000)
		{
			if (GeometryUtility.TestPlanesAABB(planes, item.Renderer.bounds))
			{
				_E000.DrawRenderer(item.Renderer, item.MeterialToRender);
				result = true;
			}
		}
		_E000.SetGlobalTexture(_E914._E000(93541), num);
		this._E001(_E000, BlurValuesIterations);
		return result;
	}

	public static void _E003(DistortNBlurRenderer _E000)
	{
		DistortNBlurCameraFX.m__E000.Add(_E000);
	}

	public static void _E004(DistortNBlurRenderer _E000)
	{
		DistortNBlurCameraFX.m__E000.Remove(_E000);
	}
}
