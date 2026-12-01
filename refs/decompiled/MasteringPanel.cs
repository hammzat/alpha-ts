using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class MasteringPanel : UIElement
{
	[CompilerGenerated]
	private sealed class _E7FF
	{
		internal KeyValuePair<string, _E528> _E000;

		internal MasteringPanel _E001;

		internal void _E000(Action _E000)
		{
			((_E529)this._E000.Value)._E000 += _E000;
		}

		internal void _E001(Action _E000)
		{
			((_E529)this._E000.Value)._E000 -= _E000;
		}

		internal void _E002()
		{
			this._E001._level.text = _E914._E000(89521)._E000() + (this._E000.Value.Level + 1);
			this._E001._initialProgressFill.sprite = this._E001._masteringFillSprite;
			this._E001._initialProgressFill.fillAmount = this._E000.Value.LevelProgress;
		}
	}

	[SerializeField]
	private Text _level;

	[SerializeField]
	private Text _name;

	[SerializeField]
	private Text _type;

	[SerializeField]
	private SimpleTooltip _tooltip;

	[SerializeField]
	private Image _initialProgressFill;

	[SerializeField]
	private MasteringIcon _masteringIcon;

	[SerializeField]
	private Sprite _masteringFillSprite;

	public void _E000(_E51A _E000, KeyValuePair<string, _E528> _E001)
	{
		base._E000();
		_name.text = (_E001.Value.TemplateId + _E914._E000(1105))._E000();
		_type.text = MasteringScreen._E002(_E001.Value.TemplateId);
		_masteringIcon._E000(_E000, _E001, null);
		UI._E000(_masteringIcon);
		UI._E005(delegate(Action value)
		{
			((_E529)_E001.Value)._E000 += value;
		}, delegate(Action value)
		{
			((_E529)_E001.Value)._E000 -= value;
		}, delegate
		{
			_level.text = _E914._E000(89521)._E000() + (_E001.Value.Level + 1);
			_initialProgressFill.sprite = _masteringFillSprite;
			_initialProgressFill.fillAmount = _E001.Value.LevelProgress;
		});
	}
}
