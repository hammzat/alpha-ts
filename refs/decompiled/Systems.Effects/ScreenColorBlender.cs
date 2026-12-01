using UnityEngine;

namespace Systems.Effects;

[RequireComponent(typeof(Camera))]
public class ScreenColorBlender : MonoBehaviour
{
	[SerializeField]
	private Shader _shader;

	[SerializeField]
	private Color _color1;

	[SerializeField]
	private Color _color2;

	[SerializeField]
	private AnimationCurve _curve;

	[Range(0f, 12f)]
	[SerializeField]
	private int _downsamplingValue;

	[SerializeField]
	private bool _useExistingTexture;

	[SerializeField]
	private Texture2D _blendTexture;

	[Range(0f, 1f)]
	[SerializeField]
	private float _blendValue;

	private Material m__E000;

	private Texture _E001;

	private void Start()
	{
		if (!SystemInfo.supportsImageEffects)
		{
			base.enabled = false;
			return;
		}
		if (_shader == null)
		{
			Debug.Log(_E914._E000(92030));
			base.enabled = false;
		}
		else if (!_shader.isSupported)
		{
			base.enabled = false;
		}
		this.m__E000 = new Material(_shader)
		{
			hideFlags = HideFlags.HideAndDontSave
		};
		_E000();
	}

	private void OnDestroy()
	{
		if (this.m__E000 != null)
		{
			Object.DestroyImmediate(this.m__E000);
		}
		if (!_useExistingTexture)
		{
			_blendTexture = null;
		}
	}

	private void OnRenderImage(RenderTexture source, RenderTexture destanation)
	{
		this.m__E000.SetFloat(_E914._E000(91926), Mathf.Clamp01(_blendValue));
		Graphics.Blit(source, destanation, this.m__E000);
	}

	private void _E000()
	{
		if (this.m__E000 == null)
		{
			this.m__E000 = new Material(_shader)
			{
				hideFlags = HideFlags.HideAndDontSave
			};
		}
		if (!_useExistingTexture)
		{
			int num = (int)Mathf.Pow(2f, _downsamplingValue);
			_E001 = _E89F._E003(Screen.width / num, Screen.height / num, _color1, _color2, _curve);
		}
		else
		{
			_E001 = _blendTexture;
		}
		this.m__E000.SetTexture(_E914._E000(91906), _E001);
	}
}
