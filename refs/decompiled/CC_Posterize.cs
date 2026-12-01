using UnityEngine;

[AddComponentMenu("Colorful/Posterize")]
[ExecuteInEditMode]
public class CC_Posterize : CC_Base
{
	[Range(2f, 255f)]
	public int levels = 4;

	protected virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		base.material.SetFloat(_E914._E000(16867), levels);
		Graphics.Blit(source, destination, base.material);
	}
}
