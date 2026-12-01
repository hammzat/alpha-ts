using UnityEngine;
using UnityEngine.Rendering;

public class MaskAndShadow : MonoBehaviour
{
	public Shader Shader;

	public Texture2D Mask;

	[Header("Shadow")]
	public Vector2 ShadowShift;

	public int ShadowBlurIterations = 1;

	public float ShadowBlurStrength = 1f;

	[Range(0f, 1f)]
	public float ShadowStrength = 1f;

	private Camera m__E000;

	private Material m__E001;

	private CommandBuffer m__E002;

	private Material _E000()
	{
		if (this.m__E001 != null)
		{
			return this.m__E001;
		}
		return this.m__E001 = new Material(Shader);
	}

	private void OnValidate()
	{
		if (this.m__E000 == null)
		{
			this.m__E000 = GetComponent<Camera>();
		}
		if (this.m__E002 == null)
		{
			this.m__E002 = new CommandBuffer
			{
				name = _E914._E000(90489)
			};
		}
		_E001();
		_E000().SetTexture(_E914._E000(90477), Mask);
	}

	private void Awake()
	{
		OnValidate();
		this.m__E000 = GetComponent<Camera>();
		CommandBuffer commandBuffer = new CommandBuffer();
		commandBuffer.name = _E914._E000(90460);
		CommandBuffer commandBuffer2 = commandBuffer;
		CameraEvent evt = ((this.m__E000.actualRenderingPath != RenderingPath.DeferredShading) ? CameraEvent.BeforeForwardOpaque : CameraEvent.BeforeGBuffer);
		int num = Shader.PropertyToID(_E914._E000(90444));
		commandBuffer2.GetTemporaryRT(num, -1, -1, 0, FilterMode.Bilinear, RenderTextureFormat.Default);
		commandBuffer2.Blit(BuiltinRenderTextureType.CurrentActive, num);
		commandBuffer2.ClearRenderTarget(clearDepth: false, clearColor: true, Color.clear);
		commandBuffer2.SetGlobalTexture(_E914._E000(90444), num);
		this.m__E000.AddCommandBuffer(evt, commandBuffer2);
		_E001();
	}

	private void _E001()
	{
		if (this.m__E002 == null)
		{
			this.m__E002 = new CommandBuffer
			{
				name = _E914._E000(90489)
			};
		}
		this.m__E000.RemoveCommandBuffer(CameraEvent.BeforeImageEffectsOpaque, this.m__E002);
		this.m__E002.Clear();
		Material material = _E000();
		int num = Shader.PropertyToID(_E914._E000(90428));
		this.m__E002.GetTemporaryRT(num, -1, -1, 0, FilterMode.Bilinear, RenderTextureFormat.Default);
		this.m__E002.Blit(BuiltinRenderTextureType.CurrentActive, num);
		int num2 = _E002(this.m__E002, material, num);
		this.m__E002.SetGlobalTexture(_E914._E000(90409), num2);
		this.m__E002.SetGlobalVector(_E914._E000(90392), ShadowShift);
		this.m__E002.SetGlobalFloat(_E914._E000(90383), ShadowStrength);
		this.m__E002.Blit(num, BuiltinRenderTextureType.CameraTarget, material, 2);
		this.m__E000.AddCommandBuffer(CameraEvent.BeforeImageEffectsOpaque, this.m__E002);
	}

	private int _E002(CommandBuffer _E000, Material _E001, int _E002)
	{
		int pixelWidth = this.m__E000.pixelWidth;
		int pixelHeight = this.m__E000.pixelHeight;
		int num = Shader.PropertyToID(_E914._E000(90595));
		int num2 = Shader.PropertyToID(_E914._E000(90605));
		_E000.GetTemporaryRT(num, -2, -2, 0, FilterMode.Bilinear, RenderTextureFormat.R8);
		_E000.GetTemporaryRT(num2, -2, -2, 0, FilterMode.Bilinear, RenderTextureFormat.R8);
		_E000.Blit(_E002, num, _E001, 1);
		for (int i = 0; i < ShadowBlurIterations; i++)
		{
			float num3 = (float)(1 << i) * ShadowBlurStrength;
			_E000.SetGlobalVector(_E914._E000(90591), new Vector4(num3 / (float)pixelWidth, 0f, 0f, 0f));
			_E000.Blit(num, num2, _E001, 0);
			_E000.SetGlobalVector(_E914._E000(90591), new Vector4(0f, num3 / (float)pixelHeight, 0f, 0f));
			_E000.Blit(num2, num, _E001, 0);
		}
		_E000.ReleaseTemporaryRT(num2);
		return num;
	}
}
