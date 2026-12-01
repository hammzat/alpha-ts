using UnityEngine;

[AddComponentMenu("Colorful/Radial Blur")]
[ExecuteInEditMode]
public class CC_RadialBlur : CC_Base
{
	[Range(0f, 1f)]
	public float amount = 0.1f;

	[Range(2f, 24f)]
	public int samples = 10;

	public Vector2 center = new Vector2(0.5f, 0.5f);

	public int quality = 1;

	protected virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (amount == 0f)
		{
			Graphics.Blit(source, destination);
			return;
		}
		base.material.SetFloat(_E914._E000(16510), amount);
		base.material.SetVector(_E914._E000(16386), center);
		base.material.SetFloat(_E914._E000(16831), samples);
		Graphics.Blit(source, destination, base.material, quality);
	}
}
