using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/Dithering")]
public class Dithering : MonoBehaviour
{
	public Texture DitTex;

	public Shader shader;

	private Material m__E000;

	private Material _E000
	{
		get
		{
			if (this.m__E000 == null)
			{
				this.m__E000 = new Material(shader);
				this.m__E000.hideFlags = HideFlags.HideAndDontSave;
			}
			return this.m__E000;
		}
	}

	private void Start()
	{
		if (!SystemInfo.supportsImageEffects)
		{
			base.enabled = false;
		}
		else if (shader == null)
		{
			Debug.Log(_E914._E000(93727));
			base.enabled = false;
		}
		else if (!shader.isSupported)
		{
			base.enabled = false;
		}
	}

	protected void OnDisable()
	{
		if ((bool)this.m__E000)
		{
			Object.DestroyImmediate(this.m__E000);
		}
	}

	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		Material material = _E000;
		material.SetTexture(_E914._E000(24571), DitTex);
		Graphics.Blit(source, destination, material);
	}
}
