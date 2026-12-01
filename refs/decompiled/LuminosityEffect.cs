using UnityEngine;

[AddComponentMenu("Image Effects/Luminosity")]
[ExecuteInEditMode]
public class LuminosityEffect : ImageEffectBase
{
	public float desaturateAmount;

	public Texture textureRamp;

	public float rampOffsetR;

	public float rampOffsetG;

	public float rampOffsetB;

	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		base.material.SetTexture(_E914._E000(16529), textureRamp);
		base.material.SetFloat(_E914._E000(17904), desaturateAmount);
		base.material.SetVector(_E914._E000(17913), new Vector4(rampOffsetR, rampOffsetG, rampOffsetB, 0f));
		Graphics.Blit(source, destination, base.material);
	}
}
