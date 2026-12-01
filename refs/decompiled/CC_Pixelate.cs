using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("Colorful/Pixelate")]
public class CC_Pixelate : CC_Base
{
	[Range(1f, 1024f)]
	public float scale = 80f;

	public bool automaticRatio;

	public float ratio = 1f;

	public int mode;

	protected Camera m_Camera;

	protected override void Start()
	{
		base.Start();
		m_Camera = GetComponent<Camera>();
	}

	protected virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		switch (mode)
		{
		case 0:
			base.material.SetFloat(_E914._E000(16501), scale);
			break;
		default:
			base.material.SetFloat(_E914._E000(16501), (float)m_Camera.pixelWidth / scale);
			break;
		}
		base.material.SetFloat(_E914._E000(16583), (!automaticRatio) ? ratio : ((float)m_Camera.pixelWidth / (float)m_Camera.pixelHeight));
		Graphics.Blit(source, destination, base.material);
	}
}
