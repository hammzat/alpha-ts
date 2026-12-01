using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Assets.Scripts.UGUI.Utilities;
using UnityEngine;

namespace EFT.UGUI.Settings;

public class SoundSettingsTab : UIElement
{
	[CompilerGenerated]
	private sealed class _E7FA
	{
		internal int _E000;

		internal SoundSettingsTab _E001;

		internal void _E000(float _E000)
		{
			_E001.m__E001.Shared.SoundValuesUpdateActions[this._E000]((int)_E000);
		}
	}

	[SerializeField]
	private DropDownBox _characterVoiceLanguage;

	[SerializeField]
	private SelectSlider _overallVolume;

	[SerializeField]
	private SelectSlider _effectsVolume;

	[SerializeField]
	private SelectSlider _interfaceVolume;

	[SerializeField]
	private SelectSlider _musicVolume;

	[SerializeField]
	private SelectSlider _voiceVolume;

	[SerializeField]
	private SelectSlider _microphoneSensitivity;

	[SerializeField]
	private UpdatableToggle _muteOtherPlayers;

	private new List<_E827> m__E000;

	private new GameSettings m__E001;

	private void Awake()
	{
		_muteOtherPlayers.onValueChanged.AddListener(delegate(bool _E000)
		{
			this.m__E001.Shared.MuteOtherPlayers = _E000;
		});
	}

	public void _E000(GameSettings _E000)
	{
		this.m__E001 = _E000;
		_characterVoiceLanguage._E002(new string[2]
		{
			_E914._E000(88790)._E000(),
			_E914._E000(88796)._E000()
		});
		_characterVoiceLanguage._E2D1(0f);
		_overallVolume._E001(this.m__E001.Shared.SoundSettingsNotches);
		_effectsVolume._E001(this.m__E001.Shared.SoundSettingsNotches);
		_interfaceVolume._E001(this.m__E001.Shared.SoundSettingsNotches);
		_musicVolume._E001(this.m__E001.Shared.SoundSettingsNotches);
		_voiceVolume._E001(this.m__E001.Shared.SoundSettingsNotches);
		_microphoneSensitivity._E001(this.m__E001.Shared.SoundSettingsNotches);
		_muteOtherPlayers._E2D1(this.m__E001.Shared.MuteOtherPlayers ? 1 : 0);
		if (this.m__E000 == null)
		{
			this.m__E000 = new List<_E827> { _overallVolume, _effectsVolume, _interfaceVolume, _musicVolume, _voiceVolume, _microphoneSensitivity };
		}
		for (int i = 0; i < this.m__E000.Count; i++)
		{
			int index = i;
			this.m__E000[i]._E2D2(delegate(float num)
			{
				this.m__E001.Shared.SoundValuesUpdateActions[index]((int)num);
			});
		}
		_E001();
	}

	private new void _E001()
	{
		if (this.m__E000 != null && this.m__E000.Count > 0 && this.m__E000.Count == this.m__E001.Shared.SoundValuesUpdateActions.Count)
		{
			for (int i = 0; i < this.m__E000.Count; i++)
			{
				this.m__E000[i]._E2D1(this.m__E001.Shared._E01F(i));
			}
		}
	}

	[CompilerGenerated]
	private void _E002(bool _E000)
	{
		this.m__E001.Shared.MuteOtherPlayers = _E000;
	}
}
