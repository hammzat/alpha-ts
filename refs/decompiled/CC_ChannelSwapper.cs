using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("Colorful/Channel Swapper")]
public class CC_ChannelSwapper : CC_Base
{
	public int red;

	public int green = 1;

	public int blue = 2;

	private new static Vector4[] _E000 = new Vector4[3]
	{
		new Vector4(1f, 0f, 0f, 0f),
		new Vector4(0f, 1f, 0f, 0f),
		new Vector4(0f, 0f, 1f, 0f)
	};

	protected virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		base.material.SetVector(_E914._E000(16444), _E000[red]);
		base.material.SetVector(_E914._E000(16423), _E000[green]);
		base.material.SetVector(_E914._E000(16424), _E000[blue]);
		Graphics.Blit(source, destination, base.material);
	}
}
