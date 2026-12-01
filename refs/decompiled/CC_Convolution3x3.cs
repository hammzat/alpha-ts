using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("Colorful/Convolution Matrix 3x3")]
public class CC_Convolution3x3 : CC_Base
{
	public Vector3 kernelTop = Vector3.zero;

	public Vector3 kernelMiddle = Vector3.up;

	public Vector3 kernelBottom = Vector3.zero;

	public float divisor = 1f;

	[Range(0f, 1f)]
	public float amount = 1f;

	protected virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		base.material.SetFloat(_E914._E000(16394), 1f / (float)Screen.width);
		base.material.SetFloat(_E914._E000(16398), 1f / (float)Screen.height);
		base.material.SetFloat(_E914._E000(16510), amount);
		base.material.SetVector(_E914._E000(16626), kernelTop / divisor);
		base.material.SetVector(_E914._E000(16633), kernelMiddle / divisor);
		base.material.SetVector(_E914._E000(16608), kernelBottom / divisor);
		Graphics.Blit(source, destination, base.material);
	}
}
