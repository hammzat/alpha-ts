using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("Colorful/Lookup Filter (Color Grading)")]
public class CC_LookupFilter : CC_Base
{
	public Texture lookupTexture;

	[Range(0f, 1f)]
	public float amount = 1f;

	protected virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (lookupTexture == null)
		{
			Graphics.Blit(source, destination);
			return;
		}
		base.material.SetTexture(_E914._E000(16883), lookupTexture);
		base.material.SetFloat(_E914._E000(16510), amount);
		Graphics.Blit(source, destination, base.material, CC_Base._E000() ? 1 : 0);
	}
}
