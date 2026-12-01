using UnityEngine;

[AddComponentMenu("Colorful/Analog TV")]
[ExecuteInEditMode]
public class CC_AnalogTV : CC_Base
{
	public bool autoPhase = true;

	public float phase = 0.5f;

	public bool grayscale;

	[Range(0f, 1f)]
	public float noiseIntensity = 0.5f;

	[Range(0f, 10f)]
	public float scanlinesIntensity = 2f;

	[Range(0f, 4096f)]
	public float scanlinesCount = 768f;

	public float scanlinesOffset;

	[Range(-2f, 2f)]
	public float distortion = 0.2f;

	[Range(-2f, 2f)]
	public float cubicDistortion = 0.6f;

	[Range(0.01f, 2f)]
	public float scale = 0.8f;

	protected virtual void Update()
	{
		if (autoPhase)
		{
			phase += Time.deltaTime * 0.25f;
		}
	}

	protected virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		base.material.SetFloat(_E914._E000(17390), phase);
		base.material.SetFloat(_E914._E000(17367), noiseIntensity);
		base.material.SetFloat(_E914._E000(17351), scanlinesIntensity);
		base.material.SetFloat(_E914._E000(17339), (int)scanlinesCount);
		base.material.SetFloat(_E914._E000(17323), scanlinesOffset);
		base.material.SetFloat(_E914._E000(17306), distortion);
		base.material.SetFloat(_E914._E000(17286), cubicDistortion);
		base.material.SetFloat(_E914._E000(16501), scale);
		Graphics.Blit(source, destination, base.material, grayscale ? 1 : 0);
	}
}
