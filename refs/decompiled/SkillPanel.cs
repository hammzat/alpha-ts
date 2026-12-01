using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SkillPanel : UIElement
{
	[CompilerGenerated]
	private sealed class _E808
	{
		internal _E527 _E000;

		internal _E833<_E51A._E51E, BuffIcon> _E001;

		internal SkillPanel _E002;

		private static Action<BuffIcon> m__E003;

		internal void _E000(bool _E000, PointerEventData _E001)
		{
			if (_E000)
			{
				this._E002._tooltip._E000((this._E000.Id.ToString() + _E914._E000(87688))._E000(), _E001.position, 0f);
			}
			else
			{
				this._E002._tooltip.Close();
			}
		}

		internal void _E001(_E51A._E51E _E000, BuffIcon _E001)
		{
			_E001._E002(_E000, this._E000);
		}

		internal void _E002(Action _E000)
		{
			((_E529)this._E000)._E000 += _E000;
		}

		internal void _E003(Action _E000)
		{
			((_E529)this._E000)._E000 -= _E000;
		}

		internal void _E004()
		{
			bool isEliteLevel = this._E000.IsEliteLevel;
			this._E002._level.text = ((!isEliteLevel) ? (_E914._E000(89521)._E000() + this._E000.Level) : _E914._E000(87924)._E000());
			this._E002._initialProgressFill.sprite = ((!isEliteLevel) ? this._E002._normalFillSprite : this._E002._eliteFillSprite);
			this._E002._initialProgressFill.fillAmount = ((!isEliteLevel) ? this._E000.LevelProgress : 1f);
			this._E001._E001(delegate(BuffIcon _E000)
			{
				_E000._E003();
				_E000._E000();
			});
		}

		private static void _E005(BuffIcon _E000)
		{
			_E000._E003();
			_E000._E000();
		}
	}

	[SerializeField]
	private Text _level;

	[SerializeField]
	private Text _name;

	[SerializeField]
	private BuffIcon _buffIconTemplate;

	[SerializeField]
	private Transform _buffsContainer;

	[SerializeField]
	private SimpleTooltip _tooltip;

	[SerializeField]
	private Image _initialProgressFill;

	[SerializeField]
	private SkillIcon _skillIcon;

	[SerializeField]
	private Sprite _normalFillSprite;

	[SerializeField]
	private Sprite _eliteFillSprite;

	[SerializeField]
	private Sprite _masteringFillSprite;

	public void _E000(_E51A _E000, _E527 _E001)
	{
		base._E000();
		_name.text = _E001.Id.ToString()._E000();
		_skillIcon._E002(_E000, _E001, delegate(bool flag, PointerEventData pointerEventData)
		{
			if (flag)
			{
				_tooltip._E000((_E001.Id.ToString() + _E914._E000(87688))._E000(), pointerEventData.position, 0f);
			}
			else
			{
				_tooltip.Close();
			}
		});
		UI._E000(_skillIcon);
		_E833<_E51A._E51E, BuffIcon> obj = UI._E006(_E001.Buffs, _buffIconTemplate, _buffsContainer, delegate(_E51A._E51E obj2, BuffIcon buffIcon)
		{
			buffIcon._E002(obj2, _E001);
		});
		UI._E005(delegate(Action value)
		{
			((_E529)_E001)._E000 += value;
		}, delegate(Action value)
		{
			((_E529)_E001)._E000 -= value;
		}, delegate
		{
			bool isEliteLevel = _E001.IsEliteLevel;
			_level.text = ((!isEliteLevel) ? (_E914._E000(89521)._E000() + _E001.Level) : _E914._E000(87924)._E000());
			_initialProgressFill.sprite = ((!isEliteLevel) ? _normalFillSprite : _eliteFillSprite);
			_initialProgressFill.fillAmount = ((!isEliteLevel) ? _E001.LevelProgress : 1f);
			obj._E001(delegate(BuffIcon buffIcon)
			{
				buffIcon._E003();
				buffIcon._E000();
			});
		});
	}
}
