using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Assets.Scripts.UGUI.Utilities;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UGUI.Settings;

public class GameSettingsTab : UIElement
{
	[CompilerGenerated]
	private sealed class _E7F6
	{
		internal int _E000;

		internal GameSettingsTab _E001;

		internal void _E000(float _E000)
		{
			_E001.m__E001.Shared.GameQualitiesUpdateActions[this._E000]((int)_E000);
		}
	}

	private new const float m__E000 = 0.2f;

	[SerializeField]
	private DropDownBox _interfaceLanguage;

	[SerializeField]
	private UpdatableToggle _subtitles;

	[SerializeField]
	private UpdatableToggle _tutorialHints;

	[SerializeField]
	private UpdatableToggle _alwaysShowInterfaceElements;

	[SerializeField]
	private UpdatableToggle _dontAllowToAddMe;

	[SerializeField]
	private SelectSlider _aimingDeadzone;

	[SerializeField]
	private SelectSlider _fov;

	[SerializeField]
	private SelectSlider _headbobbing;

	[SerializeField]
	private UpdatableToggle _blood;

	[SerializeField]
	private UpdatableToggle _badLanguage;

	[SerializeField]
	private UIButtonSpawner _editInterfaceLayout;

	[SerializeField]
	private List<LocalizedText> _settingsTextList;

	[SerializeField]
	private Text _nicknameHeaderLabel;

	[SerializeField]
	private InputField _nicknameInput;

	[SerializeField]
	private LocalizedText _usedSymbolsCount;

	[SerializeField]
	private Color _outOfRangeColor;

	[SerializeField]
	private Color _defaultColor;

	private new GameSettings m__E001;

	private List<_E827> m__E002;

	private _E6A1 m__E003;

	[CompilerGenerated]
	private static UnityAction m__E004;

	private void Awake()
	{
		_E794 obj = _E794._E001;
		obj._E000 = (Action)Delegate.Combine(obj._E000, (Action)delegate
		{
			foreach (LocalizedText settingsText in _settingsTextList)
			{
				settingsText._E000();
			}
		});
		_editInterfaceLayout.SpawnedObject.onClick.AddListener(delegate
		{
			Debug.Log(_E914._E000(83206));
		});
		_nicknameInput.onValueChanged.AddListener(delegate(string _E000)
		{
			_nicknameHeaderLabel.text = string.Empty;
			Regex regex = new Regex(_E914._E000(83107));
			if (!regex.IsMatch(_E000) && _E000.Length > 0)
			{
				_nicknameInput.text = _E000.Remove(_E000.Length - 1);
				_nicknameHeaderLabel.text = _E914._E000(83090)._E000();
				StartCoroutine(_nicknameInput.textComponent._E002(0.2f, _defaultColor, _outOfRangeColor));
				StartCoroutine(_nicknameInput.textComponent._E002(0.2f, _outOfRangeColor, _defaultColor));
			}
			if (_nicknameInput.text.Length < 3)
			{
				_nicknameHeaderLabel.text = _E914._E000(83080)._E000();
			}
			if (_E000.Length >= _nicknameInput.characterLimit)
			{
				StartCoroutine(_usedSymbolsCount._E002(0.2f, _defaultColor, _outOfRangeColor));
				StartCoroutine(_usedSymbolsCount._E002(0.2f, _outOfRangeColor, _defaultColor));
			}
			_usedSymbolsCount._E001(_E914._E000(83148) + _nicknameInput.text.Length + _E914._E000(833) + _nicknameInput.characterLimit + _E914._E000(45905));
		});
	}

	public void _E000(GameSettings _E000, _E6A1 _E001)
	{
		this.m__E003 = _E001;
		this.m__E001 = _E000;
		_nicknameInput.text = ((this.m__E003.Profile == null) ? _E914._E000(83261) : this.m__E003.Profile.Info.Nickname);
		_usedSymbolsCount._E001(_E914._E000(83148) + _nicknameInput.text.Length + _E914._E000(833) + _nicknameInput.characterLimit + _E914._E000(45905));
		_interfaceLanguage._E002(new string[2]
		{
			_E914._E000(83245),
			_E914._E000(83221)
		});
		_aimingDeadzone._E001(new string[11]
		{
			_E914._E000(26719),
			_E914._E000(60838),
			_E914._E000(60843),
			_E914._E000(60840),
			_E914._E000(60765),
			_E914._E000(60743),
			_E914._E000(60745),
			_E914._E000(60723),
			_E914._E000(60725),
			_E914._E000(60735),
			_E914._E000(60705)
		});
		_fov._E001(this.m__E001.Shared.FieldOfViewNotches);
		_headbobbing._E001(this.m__E001.Shared.HeadbobbingNotches);
		if (this.m__E002 == null)
		{
			this.m__E002 = new List<_E827> { _subtitles, _tutorialHints, _alwaysShowInterfaceElements, _dontAllowToAddMe, _blood, _badLanguage, _interfaceLanguage, _aimingDeadzone, _fov, _headbobbing };
		}
		for (int i = 0; i < this.m__E002.Count; i++)
		{
			int index = i;
			this.m__E002[i]._E2D2(delegate(float num)
			{
				this.m__E001.Shared.GameQualitiesUpdateActions[index]((int)num);
			});
		}
		_E002();
	}

	internal new void _E001()
	{
		if (this.m__E003.Profile == null || !(this.m__E003.Profile.Info.Nickname != _nicknameInput.text))
		{
			return;
		}
		this.m__E003._E25F(this.m__E003.Profile.Id, _nicknameInput.text, delegate(string _E000)
		{
			if (string.IsNullOrEmpty(_E000))
			{
				Debug.Log(_E914._E000(83426) + _nicknameInput.text);
			}
			else
			{
				Debug.LogError(_E914._E000(83413) + _E000);
			}
		});
	}

	private void _E002()
	{
		if (this.m__E002 != null && this.m__E002.Count > 0 && this.m__E002.Count == this.m__E001.Shared.GameQualitiesUpdateActions.Count)
		{
			for (int i = 0; i < this.m__E002.Count; i++)
			{
				this.m__E002[i]._E2D1(this.m__E001.Shared._E016(i));
			}
		}
	}

	[CompilerGenerated]
	private void _E003()
	{
		foreach (LocalizedText settingsText in _settingsTextList)
		{
			settingsText._E000();
		}
	}

	[CompilerGenerated]
	private static void _E004()
	{
		Debug.Log(_E914._E000(83206));
	}

	[CompilerGenerated]
	private void _E005(string _E000)
	{
		_nicknameHeaderLabel.text = string.Empty;
		Regex regex = new Regex(_E914._E000(83107));
		if (!regex.IsMatch(_E000) && _E000.Length > 0)
		{
			_nicknameInput.text = _E000.Remove(_E000.Length - 1);
			_nicknameHeaderLabel.text = _E914._E000(83090)._E000();
			StartCoroutine(_nicknameInput.textComponent._E002(0.2f, _defaultColor, _outOfRangeColor));
			StartCoroutine(_nicknameInput.textComponent._E002(0.2f, _outOfRangeColor, _defaultColor));
		}
		if (_nicknameInput.text.Length < 3)
		{
			_nicknameHeaderLabel.text = _E914._E000(83080)._E000();
		}
		if (_E000.Length >= _nicknameInput.characterLimit)
		{
			StartCoroutine(_usedSymbolsCount._E002(0.2f, _defaultColor, _outOfRangeColor));
			StartCoroutine(_usedSymbolsCount._E002(0.2f, _outOfRangeColor, _defaultColor));
		}
		_usedSymbolsCount._E001(_E914._E000(83148) + _nicknameInput.text.Length + _E914._E000(833) + _nicknameInput.characterLimit + _E914._E000(45905));
	}

	[CompilerGenerated]
	private void _E006(string _E000)
	{
		if (string.IsNullOrEmpty(_E000))
		{
			Debug.Log(_E914._E000(83426) + _nicknameInput.text);
		}
		else
		{
			Debug.LogError(_E914._E000(83413) + _E000);
		}
	}
}
