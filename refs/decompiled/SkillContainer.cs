using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class SkillContainer<TSkillView> : UIElement where TSkillView : UIElement
{
	[CompilerGenerated]
	private sealed class _E806
	{
		internal DropDownBox _E000;

		internal _E833<_E527, TSkillView> _E001;

		internal DropDownBox _E002;

		internal SkillContainer<TSkillView> _E003;

		private static Func<_E527, int> m__E004;

		private static Func<_E527, DateTime> m__E005;

		private static Func<_E527, bool> _E006;

		internal void _E000(bool _E000)
		{
			switch (this._E000.CurrentIndex)
			{
			case 0:
				this._E001._E004(this._E003.SkillManager.Skills);
				break;
			case 1:
				this._E001._E003((_E527 obj) => obj.Level);
				break;
			case 2:
				this._E001._E003((_E527 obj) => obj.LastCall);
				break;
			}
		}

		internal void _E001(bool _E000)
		{
			if (this._E002.CurrentIndex == 0)
			{
				this._E001._E005((_E527 obj) => true);
			}
			else
			{
				this._E001._E005((_E527 obj) => obj.Class == (ESkillClass)(this._E002.CurrentIndex - 1));
			}
		}

		private static int _E002(_E527 _E000)
		{
			return _E000.Level;
		}

		private static DateTime _E003(_E527 _E000)
		{
			return _E000.LastCall;
		}

		private static bool _E004(_E527 _E000)
		{
			return true;
		}

		internal bool _E005(_E527 _E000)
		{
			return _E000.Class == (ESkillClass)(this._E002.CurrentIndex - 1);
		}
	}

	[SerializeField]
	private Transform _skillsContainer;

	[SerializeField]
	private TSkillView _skillViewTemplate;

	protected _E51A SkillManager;

	protected void Show(_E51A skillManager, DropDownBox sortMethod, DropDownBox filterMethod, Action<_E527, TSkillView> showAction)
	{
		_E000();
		SkillManager = skillManager;
		_E833<_E527, TSkillView> obj = UI._E006(skillManager.Skills, _skillViewTemplate, _skillsContainer, showAction);
		UI._E003(sortMethod.OnValueChanged, delegate
		{
			switch (sortMethod.CurrentIndex)
			{
			case 0:
				obj._E004(SkillManager.Skills);
				break;
			case 1:
				obj._E003((_E527 obj2) => obj2.Level);
				break;
			case 2:
				obj._E003((_E527 obj2) => obj2.LastCall);
				break;
			}
		});
		UI._E003(filterMethod.OnValueChanged, delegate
		{
			if (filterMethod.CurrentIndex == 0)
			{
				obj._E005((_E527 obj2) => true);
			}
			else
			{
				obj._E005((_E527 obj2) => obj2.Class == (ESkillClass)(filterMethod.CurrentIndex - 1));
			}
		});
	}
}
