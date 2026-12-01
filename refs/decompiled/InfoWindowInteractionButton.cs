using System;
using System.Runtime.CompilerServices;
using Assets.Scripts.UGUI.Tabs;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.UI;

public class InfoWindowInteractionButton : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _E7A5
	{
		internal Action _E000;

		internal void _E000()
		{
			if (this._E000 != null)
			{
				this._E000();
			}
		}
	}

	[SerializeField]
	private Text _label;

	[SerializeField]
	private Image _image;

	[SerializeField]
	private Button Button;

	[SerializeField]
	private HoverTooltipArea _hoverTooltipArea;

	public EItemInfoButton InfoInteraction;

	public void _E000(EItemInfoButton _E000, RectTransform _E001, bool _E002 = true)
	{
		InfoInteraction = _E000;
		if (_E002)
		{
			if (_label != null)
			{
				_label.text = InfoInteraction.ToString()._E000().ToUpper();
			}
			Sprite sprite = _E7AD._E013(_E000);
			if (sprite != null)
			{
				_image.sprite = sprite;
				_image.SetNativeSize();
			}
			base.transform.SetParent(_E001, worldPositionStays: false);
		}
		if (_E000 != EItemInfoButton.Modding)
		{
			_hoverTooltipArea._E000((_E000 != EItemInfoButton.FindAmmo && _E000 != EItemInfoButton.Repair) ? string.Empty : _E914._E000(46960));
		}
		_E005();
		_E004(_E000: false);
	}

	public void _E001(Action _E000)
	{
		Button.onClick.AddListener(delegate
		{
			if (_E000 != null)
			{
				_E000();
			}
		});
	}

	public void _E002(string _E000)
	{
		_label.text = _E000;
	}

	public void _E003(bool _E000)
	{
		Button.interactable = _E000;
		_hoverTooltipArea._E001(_E000);
	}

	public void _E004(bool _E000)
	{
		Button.gameObject.SetActive(_E000);
	}

	public void _E005()
	{
		Button.onClick.RemoveAllListeners();
	}
}
