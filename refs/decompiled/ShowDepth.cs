using UnityEngine;

public class ShowDepth : MonoBehaviour
{
	private Material _E000;

	private void Start()
	{
		_E000 = new Material(Shader.Find(_E914._E000(98193)));
	}

	private void OnRenderImage(RenderTexture s, RenderTexture d)
	{
		Graphics.Blit(s, d, _E000);
	}
}
