using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("Colorful/Blend")]
public class CC_Blend : CC_Base
{
	public Texture texture;

	[Range(0f, 1f)]
	public float amount = 1f;

	public int mode;

	protected virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (texture == null || amount == 0f)
		{
			Graphics.Blit(source, destination);
			return;
		}
		base.material.SetTexture(_E914._E000(16486), texture);
		base.material.SetFloat(_E914._E000(16510), amount);
		Graphics.Blit(source, destination, base.material, mode);
	}
}
