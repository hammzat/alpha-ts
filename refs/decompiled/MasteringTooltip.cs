using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class MasteringTooltip : Tooltip
{
	[CompilerGenerated]
	private sealed class _E803
	{
		internal KeyValuePair<string, _E528> _E000;

		internal MasteringTooltip _E001;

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
			this._E001._initialProgressFill.fillAmount = this._E000.Value.LevelProgress;
			this._E001._level.text = _E914._E000(89521)._E000() + (this._E000.Value.Level + 1);
			this._E001._progress.text = string.Format(_E914._E000(89583), this._E000.Value.LevelProgress * (float)this._E000.Value.LevelingTreshold, this._E000.Value.LevelingTreshold);
		}
	}

	[SerializeField]
	private Text _name;

	[SerializeField]
	private Text _type;

	[SerializeField]
	private Image _initialProgressFill;

	[SerializeField]
	private Text _level;

	[SerializeField]
	private Text _progress;

	public void _E000(KeyValuePair<string, _E528> _E000, Vector2 _E001)
	{
		Show(_E001, 0f);
		_name.text = (_E000.Value.TemplateId + _E914._E000(1105))._E000();
		_type.text = MasteringScreen._E002(_E000.Value.TemplateId);
		UI._E005(delegate(Action value)
		{
			((_E529)_E000.Value)._E000 += value;
		}, delegate(Action value)
		{
			((_E529)_E000.Value)._E000 -= value;
		}, delegate
		{
			_initialProgressFill.fillAmount = _E000.Value.LevelProgress;
			_level.text = _E914._E000(89521)._E000() + (_E000.Value.Level + 1);
			_progress.text = string.Format(_E914._E000(89583), _E000.Value.LevelProgress * (float)_E000.Value.LevelingTreshold, _E000.Value.LevelingTreshold);
		});
	}
}
