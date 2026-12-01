using System;
using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("Colorful/White Balance")]
public class CC_WhiteBalance : CC_Base
{
	public Color white = new Color(0.5f, 0.5f, 0.5f);

	public int mode = 1;

	protected virtual void Reset()
	{
		white = ((!CC_Base._E000()) ? new Color(0.5f, 0.5f, 0.5f) : new Color((float)Math.PI * 59f / 254f, (float)Math.PI * 59f / 254f, (float)Math.PI * 59f / 254f));
	}

	protected virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		base.material.SetColor(_E914._E000(18026), white);
		Graphics.Blit(source, destination, base.material, mode);
	}
}
