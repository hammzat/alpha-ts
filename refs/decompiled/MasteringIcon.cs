using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Assets.Scripts.UGUI.Utilities;
using EFT.UGUI.DragAndDrop;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MasteringIcon : UIElement
{
	[SerializeField]
	private Image _border;

	[SerializeField]
	private Text _progress;

	[SerializeField]
	private GameObject _iconLoader;

	[SerializeField]
	private Image _mainImage;

	[SerializeField]
	private Button _levelUpButton;

	[SerializeField]
	private Image _levelUpImage;

	[SerializeField]
	private Image _levelUpGlow;

	[SerializeField]
	private GameObject _mastering;

	[SerializeField]
	private Text _masteringText;

	private new _E757 m__E000;

	private new Action<bool, PointerEventData> m__E001;

	private void Awake()
	{
		HoverTrigger hoverTrigger = base.gameObject.AddComponent<HoverTrigger>();
		hoverTrigger._E000 += delegate(PointerEventData _E000)
		{
			if (this.m__E001 != null)
			{
				this.m__E001(arg1: true, _E000);
			}
		};
		hoverTrigger._E001 += delegate(PointerEventData _E000)
		{
			_levelUpGlow.gameObject.SetActive(value: false);
			if (this.m__E001 != null)
			{
				this.m__E001(arg1: false, _E000);
			}
		};
	}

	public void _E000(_E51A _E000, KeyValuePair<string, _E528> _E001, Action<bool, PointerEventData> _E002)
	{
		base._E000();
		this.m__E001 = _E002;
		_mastering.gameObject.SetActive(value: true);
		_progress.text = string.Format(_E914._E000(89583), (int)(_E001.Value.LevelProgress * (float)_E001.Value.LevelingTreshold), _E001.Value.LevelingTreshold);
		_masteringText.text = (_E001.Value.Level + 1).ToString();
		this.m__E000 = ItemViewFactory._E003(_E049<_E25D>.Instance._E003(_E001.Key));
		this.m__E000.Changed._E002(this._E001);
		UI._E001(delegate
		{
			this.m__E000.Changed._E003(this._E001);
		});
	}

	private void _E001(bool _E000)
	{
		_iconLoader.SetActive(this.m__E000.Sprite == null);
		_mainImage.gameObject.SetActive(this.m__E000.Sprite != null);
		_mainImage.sprite = this.m__E000.Sprite;
		_mainImage.SetNativeSize();
		_E002();
	}

	private void _E002()
	{
		if (_mainImage.gameObject.activeSelf)
		{
			Vector2 sizeDelta = ((RectTransform)_mainImage.transform).sizeDelta;
			Quaternion quaternion = Quaternion.Euler(0f, 0f, 45f);
			Vector3 vector = quaternion * ((RectTransform)_mainImage.transform).rect.size;
			float val = sizeDelta.x / Mathf.Abs(vector.x);
			float val2 = sizeDelta.y / Mathf.Abs(vector.y);
			Vector3 localScale = Vector3.one * Math.Min(val, val2);
			_mainImage.transform.localRotation = quaternion;
			_mainImage.transform.localScale = localScale;
		}
	}

	[CompilerGenerated]
	private void _E003(PointerEventData _E000)
	{
		if (this.m__E001 != null)
		{
			this.m__E001(arg1: true, _E000);
		}
	}

	[CompilerGenerated]
	private void _E004(PointerEventData _E000)
	{
		_levelUpGlow.gameObject.SetActive(value: false);
		if (this.m__E001 != null)
		{
			this.m__E001(arg1: false, _E000);
		}
	}

	[CompilerGenerated]
	private void _E005()
	{
		this.m__E000.Changed._E003(_E001);
	}
}
