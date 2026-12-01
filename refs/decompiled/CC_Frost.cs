using UnityEngine;

[AddComponentMenu("Colorful/Frost")]
[ExecuteInEditMode]
public class CC_Frost : CC_Base
{
	[Range(0f, 16f)]
	public float scale = 1.2f;

	[Range(-100f, 100f)]
	public float sharpness = 40f;

	[Range(0f, 100f)]
	public float darkness = 35f;

	public bool enableVignette = true;

	protected virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (scale == 0f)
		{
			Graphics.Blit(source, destination);
			return;
		}
		base.material.SetFloat(_E914._E000(16501), scale);
		base.material.SetFloat(_E914._E000(16566), sharpness * 0.01f);
		base.material.SetFloat(_E914._E000(16547), darkness * 0.02f);
		Graphics.Blit(source, destination, base.material, enableVignette ? 1 : 0);
	}
}
