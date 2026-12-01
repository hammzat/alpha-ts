using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("Colorful/Technicolor")]
public class CC_Technicolor : CC_Base
{
	[Range(0f, 8f)]
	public float exposure = 4f;

	public Vector3 balance = new Vector3(0.25f, 0.25f, 0.25f);

	[Range(0f, 1f)]
	public float amount = 0.5f;

	protected virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		base.material.SetFloat(_E914._E000(16789), 8f - exposure);
		base.material.SetVector(_E914._E000(16771), Vector3.one - balance);
		base.material.SetFloat(_E914._E000(16510), amount);
		Graphics.Blit(source, destination, base.material);
	}
}
