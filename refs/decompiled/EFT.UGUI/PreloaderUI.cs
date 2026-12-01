using System;
using System.Collections;
using System.IO;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI;

public sealed class PreloaderUI : MonoBehaviourSingleton<PreloaderUI>
{
	[CompilerGenerated]
	private sealed class _E7E8
	{
		internal float _E000;

		internal PreloaderUI _E001;

		internal void _E000()
		{
			this._E001.StartCoroutine(this._E001._E007(0f, this._E000, delegate
			{
				this._E001._overlapBlackImage.gameObject.SetActive(value: false);
			}));
		}

		internal void _E001()
		{
			this._E001._overlapBlackImage.gameObject.SetActive(value: false);
		}
	}

	private const string m__E000 = ".png";

	public ConsoleScreen Console;

	public ErrorScreen ErrorUIScreen;

	public NotifierView NotifierView;

	public AlphaClientWatermark AlphaClientWatermark;

	public LocalizedText _alphaVersionLabel;

	[SerializeField]
	private Image _overlapBlackImage;

	private string m__E001;

	private Coroutine m__E002;

	public override void Awake()
	{
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		if (ErrorUIScreen != null)
		{
			ErrorUIScreen._E001();
		}
		Console._E000();
		_alphaVersionLabel._E001(_E1C1.Current.Major);
		base.Awake();
	}

	public void _E000(float _E000, float _E001, Action _E002)
	{
		_overlapBlackImage.gameObject.SetActive(value: true);
		if (this.m__E002 != null)
		{
			StopCoroutine(this.m__E002);
			this.m__E002 = null;
		}
		this.m__E002 = StartCoroutine(_E007(_E000, _E001, _E002));
	}

	public void _E001(float _E000, float _E001)
	{
		StartCoroutine(_E008(_E000, delegate
		{
			StartCoroutine(_E007(0f, _E001, delegate
			{
				_overlapBlackImage.gameObject.SetActive(value: false);
			}));
		}));
	}

	private void _E002(Profile _E000)
	{
		AlphaClientWatermark._E000();
		AlphaClientWatermark._E000(_E000);
	}

	public void _E003()
	{
		if (AlphaClientWatermark.isActiveAndEnabled)
		{
			AlphaClientWatermark._E001();
			((UIElement)AlphaClientWatermark)._E001();
		}
	}

	private void OnGUI()
	{
		if (Application.isPlaying && Event.current.type == EventType.KeyUp && (Event.current.keyCode == KeyCode.SysReq || Event.current.keyCode == KeyCode.F13))
		{
			Camera main = Camera.main;
			string text = _E572.SaveFolderPath + _E914._E000(85393);
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			this.m__E001 = text + DateTime.Now.ToString(_E914._E000(85404)) + ((!(main != null)) ? string.Empty : (_E914._E000(45369) + string.Concat(main.gameObject.transform.position, _E914._E000(45369), main.gameObject.transform.localRotation).Replace(_E914._E000(22355), string.Empty).Replace(_E914._E000(7275), string.Empty))) + _E914._E000(39761);
			Debug.Log(_E914._E000(82546) + this.m__E001);
			string filename = _E009(0);
			Application.CaptureScreenshot(filename);
			_E006(text);
		}
	}

	public void _E004(Profile _E000, bool _E001)
	{
		if (_E001)
		{
			_E003();
		}
		else
		{
			_E002(_E000);
		}
	}

	private void OnApplicationFocus(bool hasFocus)
	{
		if (GameSettings.Instance != null && hasFocus)
		{
			Cursor.lockState = (GameSettings.Instance.Local.IsFullscreen ? CursorLockMode.Confined : CursorLockMode.None);
		}
	}

	public static void _E005(string _E000)
	{
		if (MonoBehaviourSingleton<PreloaderUI>.Instantiated && _E049<_E6D2>.Instantiated)
		{
			_E049<_E6D2>.Instance._E004(new _E6D1
			{
				Text = _E000
			});
		}
	}

	public static void _E006(string _E000)
	{
		if (_E049<_E6D2>.Instantiated)
		{
			_E049<_E6D2>.Instance._E004(new _E6D0
			{
				Text = _E000
			});
		}
	}

	private IEnumerator _E007(float _E000, float _E001, Action _E002 = null)
	{
		float num = ((!(_E000 >= 1f)) ? 1f : 0f);
		while ((!(_E001 > 0f)) ? (_overlapBlackImage.color.a - _E000 > 0.05f) : (_overlapBlackImage.color.a - _E000 < 0.05f))
		{
			num += Time.deltaTime * _E001;
			_overlapBlackImage.color = new Color(0f, 0f, 0f, num);
			yield return null;
		}
		_overlapBlackImage.color = new Color(0f, 0f, 0f, _E000);
		_E002?.Invoke();
	}

	public static IEnumerator _E008(float _E000, Action _E001)
	{
		yield return new WaitForSeconds(_E000);
		_E001();
	}

	private string _E009(int _E000)
	{
		string text = string.Format(this.m__E001, _E914._E000(7270) + _E000++ + _E914._E000(7275)) + _E914._E000(47354);
		return (!File.Exists(text)) ? text : _E009(_E000);
	}
}
