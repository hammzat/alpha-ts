using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/TestureMask")]
public class TestureMask : MonoBehaviour
{
	public Shader Shader;

	public Color Color;

	public Texture Mask;

	public bool Stretch;

	public float Size = 1f;

	private Material m__E000;

	private void OnValidate()
	{
		Material material = _E000();
		material.SetColor(_E914._E000(18332), Color);
		material.SetTexture(_E914._E000(90684), Mask);
		material.SetFloat(_E914._E000(91666), 1f / Size);
		if (Stretch)
		{
			material.EnableKeyword(_E914._E000(97044));
		}
		else
		{
			material.DisableKeyword(_E914._E000(97044));
		}
	}

	private Material _E000()
	{
		if (this.m__E000 != null)
		{
			return this.m__E000;
		}
		this.m__E000 = new Material(Shader);
		this.m__E000.SetColor(_E914._E000(18332), Color);
		this.m__E000.SetTexture(_E914._E000(90684), Mask);
		this.m__E000.SetFloat(_E914._E000(91666), 1f / Size);
		return this.m__E000;
	}

	private void OnRenderImage(RenderTexture source, RenderTexture destanation)
	{
		Graphics.Blit(source, destanation, _E000());
	}
}
