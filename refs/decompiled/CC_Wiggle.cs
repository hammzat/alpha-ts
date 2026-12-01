using UnityEngine;

[AddComponentMenu("Colorful/Wiggle")]
[ExecuteInEditMode]
public class CC_Wiggle : CC_Base
{
	public float timer;

	public float speed = 1f;

	public float scale = 12f;

	public bool autoTimer = true;

	protected virtual void Update()
	{
		if (autoTimer)
		{
			timer += speed * Time.deltaTime;
		}
	}

	protected virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		base.material.SetFloat(_E914._E000(18003), timer);
		base.material.SetFloat(_E914._E000(16501), scale);
		Graphics.Blit(source, destination, base.material);
	}
}
