using UnityEngine;

[AddComponentMenu("Colorful/Gradient Ramp")]
[ExecuteInEditMode]
public class CC_GradientRamp : CC_Base
{
	public Texture rampTexture;

	[Range(0f, 1f)]
	public float amount = 1f;

	protected virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (rampTexture == null || amount == 0f)
		{
			Graphics.Blit(source, destination);
			return;
		}
		base.material.SetTexture(_E914._E000(16529), rampTexture);
		base.material.SetFloat(_E914._E000(16510), amount);
		Graphics.Blit(source, destination, base.material);
	}
}
