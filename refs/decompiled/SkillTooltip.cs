using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class SkillTooltip : Tooltip
{
	[CompilerGenerated]
	private sealed class _E80A
	{
		internal _E527 _E000;

		internal _E833<_E51A._E51E, BuffPanel> _E001;

		internal SkillTooltip _E002;

		private static Action<BuffPanel> m__E003;

		internal void _E000(_E51A._E51E _E000, BuffPanel _E001)
		{
			_E001._E000(this._E000, _E000);
		}

		internal void _E001(Action _E000)
		{
			((_E529)this._E000)._E000 += _E000;
		}

		internal void _E002(Action _E000)
		{
			((_E529)this._E000)._E000 -= _E000;
		}

		internal void _E003()
		{
			bool isEliteLevel = this._E000.IsEliteLevel;
			this._E002._levelPanel._E000(this._E000);
			this._E002._initialProgressFill.sprite = ((!isEliteLevel) ? this._E002._normalFillSprite : this._E002._eliteFillSprite);
			this._E002._initialProgressFill.fillAmount = ((!isEliteLevel) ? this._E000.LevelProgress : 1f);
			this._E002._level.text = ((!isEliteLevel) ? (_E914._E000(89521) + this._E000.Level) : _E914._E000(87924));
			this._E002._progress.text = ((!isEliteLevel) ? string.Format(_E914._E000(89583), (int)(this._E000.LevelProgress * (float)this._E000.LevelExp), this._E000.LevelExp) : _E914._E000(87725));
			this._E001._E001(delegate(BuffPanel _E000)
			{
				_E000._E001();
				_E000._E000();
			});
		}

		private static void _E004(BuffPanel _E000)
		{
			_E000._E001();
			_E000._E000();
		}
	}

	[SerializeField]
	private SkillClassIcon _classIcon;

	[SerializeField]
	private Text _name;

	[SerializeField]
	private SkillLevelPanel _levelPanel;

	[SerializeField]
	private Text _description;

	[SerializeField]
	private Image _initialProgressFill;

	[SerializeField]
	private Text _level;

	[SerializeField]
	private Text _progress;

	[SerializeField]
	private Transform _buffContainer;

	[SerializeField]
	private BuffPanel _buffPanelTemplate;

	[SerializeField]
	private Sprite _normalFillSprite;

	[SerializeField]
	private Sprite _eliteFillSprite;

	public void _E000(_E527 _E000, Vector2 _E001)
	{
		Show(_E001, 0f);
		_name.text = _E000.Id.ToString()._E000();
		_description.text = string.Concat(_E000.Id, _E914._E000(87688))._E000();
		_classIcon._E000(_E000.Class);
		_E833<_E51A._E51E, BuffPanel> obj = UI._E006(_E000.Buffs, _buffPanelTemplate, _buffContainer, delegate(_E51A._E51E obj2, BuffPanel buffPanel)
		{
			buffPanel._E000(_E000, obj2);
		});
		UI._E005(delegate(Action value)
		{
			((_E529)_E000)._E000 += value;
		}, delegate(Action value)
		{
			((_E529)_E000)._E000 -= value;
		}, delegate
		{
			bool isEliteLevel = _E000.IsEliteLevel;
			_levelPanel._E000(_E000);
			_initialProgressFill.sprite = ((!isEliteLevel) ? _normalFillSprite : _eliteFillSprite);
			_initialProgressFill.fillAmount = ((!isEliteLevel) ? _E000.LevelProgress : 1f);
			_level.text = ((!isEliteLevel) ? (_E914._E000(89521) + _E000.Level) : _E914._E000(87924));
			_progress.text = ((!isEliteLevel) ? string.Format(_E914._E000(89583), (int)(_E000.LevelProgress * (float)_E000.LevelExp), _E000.LevelExp) : _E914._E000(87725));
			obj._E001(delegate(BuffPanel buffPanel)
			{
				buffPanel._E001();
				buffPanel._E000();
			});
		});
	}
}
