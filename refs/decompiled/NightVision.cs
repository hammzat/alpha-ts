using System.Runtime.CompilerServices;
using UnityEngine;

[RequireComponent(typeof(Camera))]
[ExecuteInEditMode]
public class NightVision : MonoBehaviour
{
	public class _E875
	{
		public Texture Texture;

		private Rect m__E000;

		public _E875(Texture _E000)
		{
			Texture = _E000;
			this.m__E000 = new Rect(0f, 0f, Screen.width, Screen.height);
		}

		public void _E000()
		{
			GUI.DrawTexture(this.m__E000, Texture);
		}

		public void _E001(float _E000)
		{
			_E002();
			Color color = GUI.color;
			GUI.color = new Color(0f, 0f, 0f, _E000);
			GUI.DrawTexture(this.m__E000, Texture);
			GUI.color = color;
		}

		public void _E002()
		{
			if (this.m__E000.width != (float)Screen.width || this.m__E000.height != (float)Screen.height)
			{
				this.m__E000 = new Rect(0f, 0f, Screen.width, Screen.height);
			}
		}
	}

	public Shader Shader;

	public float Intensity;

	public Texture Noise;

	public Texture Mask;

	public float MaskSize = 1f;

	public float NoiseIntensity;

	public float NoiseScale;

	[ColorUsage(false)]
	public Color Color;

	public MonoBehaviour[] SwitchComponentsOn;

	public MonoBehaviour[] SwitchComponentsOff;

	public AnimationCurve BlackFlashGoingToOn;

	public AnimationCurve BlackFlashGoingToOff;

	public AudioClip SwitchOn;

	public AudioClip SwitchOff;

	private Material m__E000;

	private Material m__E001;

	private int m__E002;

	private int m__E003;

	private _E8AE m__E004;

	private _E875 m__E005;

	public bool _on;

	private void OnEnable()
	{
		this.m__E004 = new _E8AE();
		this.m__E004.SwitchingOn = BlackFlashGoingToOn;
		this.m__E004.SwitchingOff = BlackFlashGoingToOff;
		this.m__E004._E003(_E000(this.m__E004.SwitchingOn), delegate
		{
			_E002(_E000: true);
		}, _E002: true);
		this.m__E004._E003(_E000(this.m__E004.SwitchingOff), delegate
		{
			_E002(_E000: false);
		}, _E002: false);
		this.m__E005 = new _E875(_E8AD._E001(1, 1, Color.black));
		OnValidate();
	}

	private static float _E000(AnimationCurve _E000)
	{
		float result = 0f;
		float num = float.MinValue;
		Keyframe[] keys = _E000.keys;
		for (int i = 0; i < keys.Length; i++)
		{
			Keyframe keyframe = keys[i];
			if (keyframe.value > num)
			{
				result = keyframe.time;
				num = keyframe.value;
			}
		}
		return result;
	}

	private Material _E001()
	{
		if (this.m__E000 != null)
		{
			return this.m__E000;
		}
		return this.m__E000 = new Material(Shader);
	}

	private void _E002(bool _E000)
	{
		_on = _E000;
		MonoBehaviour[] switchComponentsOn = SwitchComponentsOn;
		foreach (MonoBehaviour monoBehaviour in switchComponentsOn)
		{
			monoBehaviour.enabled = _E000;
		}
		MonoBehaviour[] switchComponentsOff = SwitchComponentsOff;
		foreach (MonoBehaviour monoBehaviour2 in switchComponentsOff)
		{
			monoBehaviour2.enabled = !_E000;
		}
	}

	private void OnValidate()
	{
		Material material = _E001();
		material.SetColor(_E914._E000(18332), Color);
		material.SetFloat(_E914._E000(62500), Intensity);
		material.SetTexture(_E914._E000(91689), Noise);
		material.SetFloat(_E914._E000(17367), NoiseIntensity);
		material.SetTexture(_E914._E000(90684), Mask);
		material.SetFloat(_E914._E000(91666), 1f / MaskSize);
		float num = NoiseScale * (float)Screen.height / (float)Noise.height;
		material.SetVector(_E914._E000(91677), new Vector4(num * (float)Screen.width / (float)Screen.height, num, 0f, 0f));
	}

	private void Update()
	{
		this.m__E004._E000(Time.deltaTime);
	}

	public void _E003()
	{
		_E004(!this.m__E004.On);
	}

	private void OnGUI()
	{
		if (this.m__E004.InProcess)
		{
			this.m__E005._E001(this.m__E004.Value * 2f);
		}
	}

	public void _E004(bool _E000)
	{
		if (!this.m__E004.InProcess && this.m__E004._E001(_E000))
		{
			AudioClip audioClip = ((!_E000) ? SwitchOff : SwitchOn);
			_E049<BetterAudio>.Instance._E00B(base.transform.position, audioClip, -1f, BetterAudio.AudioSourceGroupType.Character, 5);
		}
	}

	private void OnRenderImage(RenderTexture source, RenderTexture destanation)
	{
		if (!_on)
		{
			Graphics.Blit(source, destanation);
			return;
		}
		Material material = _E001();
		if (this.m__E002 != Screen.width || this.m__E003 != Screen.height)
		{
			this.m__E002 = Screen.width;
			this.m__E003 = Screen.height;
			float num = NoiseScale * (float)Screen.height / (float)Noise.height;
			material.SetVector(_E914._E000(91677), new Vector4(num * (float)Screen.width / (float)Screen.height, num, 0f, 0f));
		}
		Graphics.Blit(source, destanation, material);
	}

	[CompilerGenerated]
	private void _E005()
	{
		_E002(_E000: true);
	}

	[CompilerGenerated]
	private void _E006()
	{
		_E002(_E000: false);
	}
}
