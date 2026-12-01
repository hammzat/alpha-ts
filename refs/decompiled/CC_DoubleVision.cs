using UnityEngine;

[AddComponentMenu("Colorful/Double Vision")]
[ExecuteInEditMode]
public class CC_DoubleVision : CC_Base
{
	public Vector2 displace = new Vector2(0.7f, 0f);

	[Range(0f, 1f)]
	public float amount = 1f;

	protected virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (amount == 0f)
		{
			Graphics.Blit(source, destination);
			return;
		}
		base.material.SetVector(_E914._E000(16584), new Vector2(displace.x / (float)Screen.width, displace.y / (float)Screen.height));
		base.material.SetFloat(_E914._E000(16510), amount);
		Graphics.Blit(source, destination, base.material);
	}
}
