using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("Colorful/RGB Split")]
public class CC_RGBSplit : CC_Base
{
	public float amount;

	public float angle;

	protected virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (amount == 0f)
		{
			Graphics.Blit(source, destination);
			return;
		}
		base.material.SetFloat(_E914._E000(16875), amount * 0.001f);
		base.material.SetFloat(_E914._E000(16859), Mathf.Cos(angle));
		base.material.SetFloat(_E914._E000(16841), Mathf.Sin(angle));
		Graphics.Blit(source, destination, base.material);
	}
}
