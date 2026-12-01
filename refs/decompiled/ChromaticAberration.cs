using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/ChromaticAberration")]
public class ChromaticAberration : MonoBehaviour
{
	public float Shift = 0.01f;

	public int Aniso = 3;

	public bool Simple;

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
		material.SetVector(_E914._E000(93905), new Vector4(1f - Shift, 1f + Shift, 1f - Shift * 0.5f, 1f + Shift * 0.5f));
		source.anisoLevel = Aniso;
		source.filterMode = FilterMode.Bilinear;
		Graphics.Blit(source, destination, material, (!Simple) ? 1 : 0);
	}
}
