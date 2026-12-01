using UnityEngine;

public class CreateDepthTexture : MonoBehaviour
{
	private Material _E000;

	public RenderTexture _rt;

	private void Start()
	{
		_E000 = new Material(Shader.Find(_E914._E000(98193)));
		_rt = new RenderTexture(1024, 1024, 0);
		_rt.wrapMode = TextureWrapMode.Clamp;
		_rt.filterMode = FilterMode.Point;
		_rt.format = RenderTextureFormat.RFloat;
	}

	private void OnRenderImage(RenderTexture s, RenderTexture d)
	{
		Graphics.Blit(s, _rt, _E000);
		Shader.SetGlobalTexture(_E914._E000(98176), _rt);
		Graphics.Blit(s, d);
	}
}
