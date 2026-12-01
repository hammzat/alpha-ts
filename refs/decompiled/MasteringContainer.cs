using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class MasteringContainer<TSkillView> : UIElement where TSkillView : UIElement
{
	[CompilerGenerated]
	private sealed class _E7FD
	{
		private sealed class _E7FE
		{
			internal string _E000;

			internal _E7FD _E001;

			internal bool _E000(KeyValuePair<string, _E528> _E000)
			{
				return MasteringContainer<TSkillView>._E000(_E000, _E001._E002, this._E000);
			}
		}

		internal DropDownBox _E000;

		internal _E833<KeyValuePair<string, _E528>, TSkillView> _E001;

		internal DropDownBox _E002;

		internal InputField _E003;

		internal MasteringContainer<TSkillView> _E004;

		private static Func<KeyValuePair<string, _E528>, int> m__E005;

		private static Func<KeyValuePair<string, _E528>, DateTime> m__E006;

		internal void _E000(bool _E000)
		{
			switch (this._E000.CurrentIndex)
			{
			case 0:
				this._E001._E004(this._E004.SkillManager.Mastering);
				break;
			case 1:
				this._E001._E003((KeyValuePair<string, _E528> keyValuePair) => keyValuePair.Value.Level);
				break;
			case 2:
				this._E001._E003((KeyValuePair<string, _E528> keyValuePair) => keyValuePair.Value.LastCall);
				break;
			}
		}

		internal void _E001(bool _E000)
		{
			if (this._E002.CurrentIndex == 0)
			{
				this._E001._E005((KeyValuePair<string, _E528> keyValuePair) => MasteringContainer<TSkillView>._E000(keyValuePair, this._E002, this._E003.text));
			}
			else
			{
				this._E001._E005((KeyValuePair<string, _E528> keyValuePair) => MasteringContainer<TSkillView>._E000(keyValuePair, this._E002, this._E003.text));
			}
		}

		internal void _E002(string _E000)
		{
			this._E001._E005((KeyValuePair<string, _E528> keyValuePair) => MasteringContainer<TSkillView>._E000(keyValuePair, this._E002, _E000));
		}

		private static int _E003(KeyValuePair<string, _E528> _E000)
		{
			return _E000.Value.Level;
		}

		private static DateTime _E004(KeyValuePair<string, _E528> _E000)
		{
			return _E000.Value.LastCall;
		}

		internal bool _E005(KeyValuePair<string, _E528> _E000)
		{
			return MasteringContainer<TSkillView>._E000(_E000, this._E002, this._E003.text);
		}

		internal bool _E006(KeyValuePair<string, _E528> _E000)
		{
			return MasteringContainer<TSkillView>._E000(_E000, this._E002, this._E003.text);
		}
	}

	[SerializeField]
	private Transform _skillsContainer;

	[SerializeField]
	private TSkillView _skillViewTemplate;

	protected _E51A SkillManager;

	private new _E357 m__E000;

	protected void Show(_E51A skillManager, DropDownBox sortMethod, DropDownBox filterMethod, InputField inputField, _E357 inventoryController, Action<KeyValuePair<string, _E528>, TSkillView> showAction)
	{
		_E000();
		this._E000 = inventoryController;
		SkillManager = skillManager;
		_E833<KeyValuePair<string, _E528>, TSkillView> obj = UI._E006(skillManager.Mastering, _skillViewTemplate, _skillsContainer, showAction);
		UI._E003(sortMethod.OnValueChanged, delegate
		{
			switch (sortMethod.CurrentIndex)
			{
			case 0:
				obj._E004(SkillManager.Mastering);
				break;
			case 1:
				obj._E003((KeyValuePair<string, _E528> keyValuePair) => keyValuePair.Value.Level);
				break;
			case 2:
				obj._E003((KeyValuePair<string, _E528> keyValuePair) => keyValuePair.Value.LastCall);
				break;
			}
		});
		UI._E003(filterMethod.OnValueChanged, delegate
		{
			if (filterMethod.CurrentIndex == 0)
			{
				obj._E005((KeyValuePair<string, _E528> keyValuePair) => MasteringContainer<TSkillView>._E000(keyValuePair, filterMethod, inputField.text));
			}
			else
			{
				obj._E005((KeyValuePair<string, _E528> keyValuePair) => MasteringContainer<TSkillView>._E000(keyValuePair, filterMethod, inputField.text));
			}
		});
		inputField.onValueChanged.AddListener(delegate(string _E000)
		{
			obj._E005((KeyValuePair<string, _E528> keyValuePair) => MasteringContainer<TSkillView>._E000(keyValuePair, filterMethod, _E000));
		});
	}

	private static bool _E000(KeyValuePair<string, _E528> _E000, DropDownBox _E001, string _E002)
	{
		return MasteringContainer<TSkillView>._E001(_E000, _E001) && MasteringContainer<TSkillView>._E002(_E000, _E002);
	}

	private static bool _E001(KeyValuePair<string, _E528> _E000, DropDownBox _E001)
	{
		return _E001.CurrentIndex == 0 || MasteringScreen._E002(_E000.Key) == MasteringScreen.GetItemTemplates.ElementAt(_E001.CurrentIndex - 1);
	}

	private static bool _E002(KeyValuePair<string, _E528> _E000, string _E001)
	{
		return (_E000.Value.TemplateId + _E914._E000(1105))._E000().IndexOf(_E001, 0, StringComparison.CurrentCultureIgnoreCase) != -1;
	}
}
