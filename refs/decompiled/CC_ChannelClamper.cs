using UnityEngine;

[AddComponentMenu("Colorful/Channel Clamper")]
[ExecuteInEditMode]
public class CC_ChannelClamper : CC_Base
{
	public Vector2 red = new Vector2(0f, 1f);

	public Vector2 green = new Vector2(0f, 1f);

	public Vector2 blue = new Vector2(0f, 1f);

	protected virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		base.material.SetVector(_E914._E000(16477), red);
		base.material.SetVector(_E914._E000(16459), green);
		base.material.SetVector(_E914._E000(16439), blue);
		Graphics.Blit(source, destination, base.material);
	}
}
