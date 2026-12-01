using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class RaidPlayerContextMenuButton : MonoBehaviour
{
	[SerializeField]
	private Button _button;

	[SerializeField]
	private Text _text;

	[SerializeField]
	private Image _icon;

	[SerializeField]
	private CanvasGroup _canvasGroup;

	private Action m__E000;

	private void Awake()
	{
		_button.onClick.AddListener(delegate
		{
			this.m__E000();
		});
	}

	public void _E000(string _E000, Sprite _E001, Action _E002)
	{
		_icon.gameObject.SetActive(_E001 != null);
		if (_E001 != null)
		{
			_icon.sprite = _E001;
			_icon.SetNativeSize();
		}
		_text.text = _E000._E000().ToUpper();
		this.m__E000 = _E002;
	}

	public void _E001(bool _E000)
	{
		_canvasGroup.alpha = ((!_E000) ? 0.3f : 1f);
		_canvasGroup.interactable = _E000;
		_canvasGroup.blocksRaycasts = _E000;
	}

	[CompilerGenerated]
	private void _E002()
	{
		this.m__E000();
	}
}
