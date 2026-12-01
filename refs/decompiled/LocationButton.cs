using System;
using System.Runtime.CompilerServices;
using EFT.UGUI;
using UnityEngine;
using UnityEngine.UI;

public class LocationButton : UIElement
{
	[SerializeField]
	private GameObject _infoPanel;

	[SerializeField]
	private Text _infoText;

	[SerializeField]
	private RectTransform _secretBorder;

	[SerializeField]
	private GameObject _lockedIcon;

	[SerializeField]
	private GameObject _overloadedIcon;

	[SerializeField]
	private GameObject _availableIcon;

	[SerializeField]
	private GameObject _newIcon;

	[SerializeField]
	private UISpawnableToggle _spawnableToggle;

	private new Action m__E000;

	private void Awake()
	{
		_spawnableToggle.Toggle.onValueChanged.AddListener(delegate(bool _E000)
		{
			if (_E000)
			{
				this.m__E000();
			}
		});
	}

	public void _E000(_E18C._E18D _E000, float _E001, bool _E002, int _E003, bool _E004, bool _E005, Action _E006)
	{
		base._E000();
		this.m__E000 = _E006;
		_spawnableToggle.Toggle.isOn = _E002;
		_spawnableToggle._E000 = _E002;
		_spawnableToggle._E000(_E000._Id + _E914._E000(1105), 25, _E002: true, null, null);
		bool flag = _E000.Locked || _E003 < _E000.RequiredPlayerLevel;
		_lockedIcon.SetActive(flag);
		_overloadedIcon.SetActive(_E004);
		_newIcon.SetActive(_E005);
		_availableIcon.SetActive(!flag && !_E004 && !_E005);
		_secretBorder.gameObject.SetActive(_E000.IsSecret);
		_infoPanel.SetActive(flag || _E004);
		if (flag)
		{
			_infoText.text = _E914._E000(84365)._E000().ToUpper();
		}
		else if (_E004)
		{
			_infoText.text = _E914._E000(85606)._E000().ToUpper();
		}
		((RectTransform)base.transform).anchoredPosition = new Vector2(_E000.IconX, _E000.IconY) * _E001;
	}

	[CompilerGenerated]
	private void _E001(bool _E000)
	{
		if (_E000)
		{
			this.m__E000();
		}
	}
}
