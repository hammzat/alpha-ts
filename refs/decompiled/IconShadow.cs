using UnityEngine;

[RequireComponent(typeof(Camera))]
public class IconShadow : MonoBehaviour
{
	[SerializeField]
	private Color _shadowColor = Color.black;

	[SerializeField]
	private Vector2 _shadowOffset = new Vector2(-5f, 5f);

	private Material m__E000;

	private Material m__E001;

	private Vector4 _E002;

	private Camera _E003;

	private Material _E000
	{
		get
		{
			if (this.m__E000 != null)
			{
				return this.m__E000;
			}
			Shader shader = Shader.Find(_E914._E000(35625));
			if (shader == null || !shader.isSupported)
			{
				base.enabled = false;
			}
			this.m__E000 = new Material(shader);
			if (this.m__E000 == null)
			{
				base.enabled = false;
			}
			this.m__E000.SetVector(_E914._E000(35611), _E002);
			this.m__E000.SetVector(_E914._E000(35590), new Vector4(_shadowOffset.x, _shadowOffset.y));
			this.m__E000.SetVector(_E914._E000(18332), _shadowColor);
			return this.m__E000;
		}
	}

	private Material _E001
	{
		get
		{
			if (this.m__E001 != null)
			{
				return this.m__E001;
			}
			Shader shader = Shader.Find(_E914._E000(35824));
			if (shader == null || !shader.isSupported)
			{
				base.enabled = false;
			}
			this.m__E001 = new Material(shader);
			if (this.m__E001 == null)
			{
				base.enabled = false;
			}
			return this.m__E001;
		}
	}

	public void _E000(int _E000, int _E001)
	{
		_E002 = new Vector4(_E000, _E001);
	}

	private void OnRenderImage(RenderTexture source, RenderTexture dest)
	{
		if (_E003 == null)
		{
			_E003 = GetComponent<Camera>();
		}
		RenderTexture temporary = RenderTexture.GetTemporary(_E003.targetTexture.width, _E003.targetTexture.height);
		RenderTexture temporary2 = RenderTexture.GetTemporary(_E003.targetTexture.width / 4, _E003.targetTexture.height / 4);
		Graphics.Blit(source, temporary, this._E000);
		for (int i = 0; i < 8; i++)
		{
			Graphics.Blit(temporary, temporary2);
			Graphics.Blit(temporary2, temporary);
		}
		_E001.SetTexture(_E914._E000(35814), temporary);
		Graphics.Blit(source, dest, _E001);
		RenderTexture.ReleaseTemporary(temporary);
		RenderTexture.ReleaseTemporary(temporary2);
	}
}
