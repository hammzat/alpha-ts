using UnityEngine;

[RequireComponent(typeof(Camera))]
[ExecuteInEditMode]
[AddComponentMenu("Image Effects/TopLight")]
public class TopLight : MonoBehaviour
{
	public Shader TheShader;

	public Color Color;

	private Material m__E000;

	private Color _E001;

	private Material _E000
	{
		get
		{
			if (this.m__E000 == null)
			{
				this.m__E000 = new Material(TheShader);
				this.m__E000.hideFlags = HideFlags.HideAndDontSave;
				this.m__E000.SetColor(_E914._E000(18332), Color);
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
		else if (TheShader == null)
		{
			string text = GetType().Name;
			Debug.Log(text + _E914._E000(90669) + text + _E914._E000(90865));
			base.enabled = false;
		}
		else if (!TheShader.isSupported)
		{
			string text2 = GetType().Name;
			Debug.Log(text2 + _E914._E000(90872) + text2 + _E914._E000(90865));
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

	[ImageEffectOpaque]
	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		Material material = _E000;
		if (_E001 != Color)
		{
			_E001 = Color;
			material.SetColor(_E914._E000(18332), Color);
		}
		source.anisoLevel = 0;
		source.filterMode = FilterMode.Point;
		Graphics.Blit(source, destination, material);
	}
}
