using UnityEngine;

[AddComponentMenu("Colorful/Photo Filter")]
[ExecuteInEditMode]
public class CC_PhotoFilter : CC_Base
{
	public Color color = new Color(1f, 0.5f, 0.2f, 1f);

	[Range(0f, 1f)]
	public float density = 0.35f;

	protected virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (density == 0f)
		{
			Graphics.Blit(source, destination);
			return;
		}
		base.material.SetColor(_E914._E000(16888), color);
		base.material.SetFloat(_E914._E000(16536), density);
		Graphics.Blit(source, destination, base.material);
	}
}
