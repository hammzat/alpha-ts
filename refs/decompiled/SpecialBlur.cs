using UnityEngine;

public class SpecialBlur : MonoBehaviour
{
	public Shader Shader;

	public RenderTexture From;

	public RenderTexture To;

	public RectTransform Target;

	public int BlurIterations = 1;

	public float Snrength = 1f;

	public float Aspect = 1f;

	private Material m__E000;

	private void Start()
	{
		OnValidate();
	}

	private void OnValidate()
	{
		GetComponent<Camera>().aspect = Aspect;
		_E001(From, To);
	}

	private Material _E000()
	{
		if (this.m__E000 != null)
		{
			return this.m__E000;
		}
		return this.m__E000 = new Material(Shader);
	}

	private void _E001(RenderTexture _E000, RenderTexture _E001)
	{
		if (Target != null)
		{
			int num = (int)Target.rect.width;
			int num2 = (int)Target.rect.height;
			if (num != _E000.width || num2 != _E000.height)
			{
				_E000.Release();
				_E000.width = num;
				_E000.height = num2;
				_E000.Create();
				_E001.Release();
				_E001.width = num;
				_E001.height = num2;
				_E001.Create();
			}
		}
	}

	private void _E002(RenderTexture _E000, RenderTexture _E001)
	{
		this._E001(_E000, _E001);
		int num = _E001.width >> 1;
		int num2 = _E001.height >> 1;
		RenderTexture temporary = RenderTexture.GetTemporary(num, num2, 0, RenderTextureFormat.Default);
		Graphics.Blit(_E000, _E001);
		Material material = this._E000();
		for (int i = 0; i < BlurIterations; i++)
		{
			float num3 = 1 << i;
			material.SetVector(_E914._E000(93719), new Vector4(Snrength * num3 / (float)num, 0f, 0f, 0f));
			Graphics.Blit(_E001, temporary, material, 0);
			material.SetVector(_E914._E000(93719), new Vector4(0f, Snrength * num3 / (float)num2, 0f, 0f));
			Graphics.Blit(temporary, _E001, material, 0);
		}
		RenderTexture.ReleaseTemporary(temporary);
	}

	public void OnPostRender()
	{
		_E002(From, To);
	}
}
