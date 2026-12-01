using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UGUI.DragAndDrop;

public class ContextMenuButton : MonoBehaviour, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
{
	[SerializeField]
	private Button _button;

	[SerializeField]
	private Text _text;

	[SerializeField]
	private Image _icon;

	[SerializeField]
	private CanvasGroup _canvasGroup;

	[SerializeField]
	private Image _backgroundImage;

	[SerializeField]
	private Color _defaultBackgroundColor;

	[SerializeField]
	private Color _selectedBackgroundColor;

	private Action m__E000;

	private void Awake()
	{
		_button.onClick.AddListener(delegate
		{
			this.m__E000();
		});
	}

	public void _E000(string _E000, Sprite _E001, Action _E002, bool _E003 = true)
	{
		_text.text = ((!_E003) ? _E000._E000() : _E000._E000().ToUpper());
		this.m__E000 = _E002;
		if (!(_icon == null))
		{
			_icon.gameObject.SetActive(_E001 != null);
			if (_E001 != null)
			{
				_icon.sprite = _E001;
				_icon.SetNativeSize();
			}
		}
	}

	public void _E001(bool _E000)
	{
		_canvasGroup.alpha = ((!_E000) ? 0.3f : 1f);
		_canvasGroup.interactable = _E000;
		_canvasGroup.blocksRaycasts = _E000;
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		_backgroundImage.color = _selectedBackgroundColor;
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		_backgroundImage.color = _defaultBackgroundColor;
	}

	[CompilerGenerated]
	private void _E002()
	{
		this.m__E000();
	}
}
