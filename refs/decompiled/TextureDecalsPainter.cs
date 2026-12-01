using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class TextureDecalsPainter : MonoBehaviour
{
	[SerializeField]
	[Header("Render textures settings")]
	private PowOfTwoDimensions _renderTexDimension = PowOfTwoDimensions._256;

	[SerializeField]
	private DepthSize _renderTexDepthSize;

	[SerializeField]
	[Header("Shaders")]
	private Shader _drawInterceptionShader;

	[SerializeField]
	private Shader _blitShader;

	[SerializeField]
	[Header("Textures")]
	private Texture2D _bloodDecalTexture;

	[SerializeField]
	private Texture2D _vestDecalTexture;

	[SerializeField]
	private Texture2D _backDecalTexture;

	[SerializeField]
	[Header("Decal settings")]
	private float _projectorHeight = 0.2f;

	[SerializeField]
	[_E170(0f, 0.5f, -1f)]
	private Vector2 _decalSize = new Vector2(0.1f, 0.17f);

	private Material m__E000;

	private Material m__E001;

	private RenderTexture m__E002;

	private CommandBuffer m__E003;

	private RenderTargetIdentifier m__E004;

	private RenderTargetIdentifier _E005;

	private Dictionary<Renderer, RenderTexture> _E006 = new Dictionary<Renderer, RenderTexture>();

	public void Awake()
	{
		this.m__E000 = new Material(_drawInterceptionShader);
		this.m__E001 = new Material(_blitShader);
		this.m__E002 = new RenderTexture((int)_renderTexDimension, (int)_renderTexDimension, (int)_renderTexDepthSize);
		RenderTexture active = RenderTexture.active;
		Graphics.SetRenderTarget(this.m__E002);
		GL.Clear(clearDepth: true, clearColor: true, new Color(0f, 0f, 0f, 0f));
		RenderTexture.active = active;
		this.m__E004 = new RenderTargetIdentifier(this.m__E002);
		_E005 = default(RenderTargetIdentifier);
		this.m__E003 = new CommandBuffer();
	}

	public void _E000(Vector3 _E000, Vector3 _E001, Renderer _E002)
	{
		bool flag = _E006.ContainsKey(_E002);
		RenderTexture renderTexture;
		if (!flag || !_E006[_E002].IsCreated())
		{
			renderTexture = new RenderTexture((int)_renderTexDimension, (int)_renderTexDimension, (int)_renderTexDepthSize);
			renderTexture.useMipMap = false;
			renderTexture.Create();
			this._E001(renderTexture);
			if (!renderTexture.IsCreated())
			{
				return;
			}
			Material material = (_E002.material = new Material(_E002.material));
			material.SetTexture(_E914._E000(93402), renderTexture);
			material.SetFloat(_E914._E000(93383), 1f);
			if (!flag)
			{
				_E006.Add(_E002, renderTexture);
			}
		}
		else
		{
			renderTexture = _E006[_E002];
		}
		this.m__E003.Clear();
		this._E001(this.m__E002);
		this.m__E003.SetRenderTarget(this.m__E002);
		this.m__E003.ClearRenderTarget(clearDepth: true, clearColor: true, new Color(0f, 0f, 0f, 0f));
		this.m__E003.DrawRenderer(_E002, this.m__E000);
		this.m__E001.SetTexture(_E914._E000(93363), renderTexture);
		RenderTexture temporary = RenderTexture.GetTemporary(renderTexture.width, renderTexture.height, renderTexture.depth);
		this.m__E003.Blit(this.m__E004, temporary, this.m__E001);
		_E005 = temporary;
		this.m__E003.Blit(_E005, renderTexture);
		Graphics.ExecuteCommandBuffer(this.m__E003);
		RenderTexture.ReleaseTemporary(temporary);
	}

	private void _E001(RenderTexture _E000)
	{
		RenderTexture active = RenderTexture.active;
		Graphics.SetRenderTarget(_E000);
		GL.Clear(clearDepth: true, clearColor: true, new Color(0f, 0f, 0f, 0f));
		RenderTexture.active = active;
	}

	private void _E002(Vector3 _E000, Vector3 _E001)
	{
		Vector4 vector = _E001.normalized;
		float num = Mathf.Abs(Vector3.Dot(vector, Vector3.up));
		Vector4 vector2 = Vector3.Cross(vector, (!(num > 0.999f)) ? Vector3.up : Vector3.right).normalized;
		Vector4 vector3 = Vector3.Cross(vector, vector2).normalized;
		float w = (vector2.w = Random.Range(_decalSize.x, _decalSize.y));
		vector.w = _projectorHeight;
		vector3.w = w;
		this.m__E000.SetVector(_E914._E000(93351), vector2);
		this.m__E000.SetVector(_E914._E000(93352), vector);
		this.m__E000.SetVector(_E914._E000(93356), vector3);
		this.m__E000.SetVector(_E914._E000(93335), _E000);
	}

	private Texture2D _E003(EDecalTextureType _E000)
	{
		return _E000 switch
		{
			EDecalTextureType.Blood => _bloodDecalTexture, 
			EDecalTextureType.Metal => _vestDecalTexture, 
			EDecalTextureType.Fabric => _backDecalTexture, 
			_ => _backDecalTexture, 
		};
	}

	public void _E004(IEnumerable<_E457> _E000, Vector3 _E001, Vector3 _E002)
	{
		this._E002(_E001, -_E002);
		foreach (_E457 item in _E000)
		{
			this.m__E000.SetTexture(_E914._E000(93336), _E003(item.DecalType));
			Renderer[] renderers = item.Renderers;
			foreach (Renderer renderer in renderers)
			{
				this._E000(_E001, _E002, renderer);
			}
		}
	}

	private void OnDestroy()
	{
		Graphics.SetRenderTarget(this.m__E002);
		GL.Clear(clearDepth: true, clearColor: true, new Color(0f, 0f, 0f, 0f));
		Graphics.SetRenderTarget(null);
		foreach (KeyValuePair<Renderer, RenderTexture> item in _E006)
		{
			item.Value.Release();
		}
		_E006.Clear();
	}
}
