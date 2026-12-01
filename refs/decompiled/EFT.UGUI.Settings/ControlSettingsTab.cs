using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Assets.Scripts.UGUI.Utilities;
using UnityEngine;

namespace EFT.UGUI.Settings;

public class ControlSettingsTab : UIElement
{
	[CompilerGenerated]
	private sealed class _E7F5
	{
		internal int _E000;

		internal ControlSettingsTab _E001;

		internal void _E000(float _E000)
		{
			_E001.m__E002.Shared.ControlQualitiesUpdateActions[this._E000](_E000);
		}
	}

	[SerializeField]
	private GameObject _headerTemplate;

	[SerializeField]
	private CommandKeyPair _commandKeyPairTemplate;

	[SerializeField]
	private CommandAxisPair _commandAxisPairTemplate;

	[SerializeField]
	private RectTransform _commandsContainer;

	[SerializeField]
	private FloatSlider _mouseSensitivity;

	[SerializeField]
	private FloatSlider _mouseSensitivityAiming;

	[SerializeField]
	private UpdatableToggle _invertedXAxis;

	[SerializeField]
	private UpdatableToggle _invertedYAxis;

	[SerializeField]
	private UpdatableToggle _holdToWalk;

	[SerializeField]
	private UpdatableToggle _holdToSprint;

	[SerializeField]
	private UpdatableToggle _holdToLean;

	[SerializeField]
	private UpdatableToggle _holdToAim;

	[SerializeField]
	private UpdatableToggle _holdToCrouch;

	private new readonly List<GameObject> m__E000 = new List<GameObject>();

	private new List<_E827> m__E001;

	private GameSettings m__E002;

	internal bool _E003;

	public void _E000(GameSettings _E000)
	{
		this.m__E002 = _E000;
		this._E003 = true;
		_mouseSensitivity._E001(0.1f, 5f);
		_mouseSensitivityAiming._E001(0.1f, 5f);
		if (this.m__E000 != null && this.m__E000.Count > 0)
		{
			foreach (GameObject item in this.m__E000)
			{
				UnityEngine.Object.Destroy(item);
			}
			this.m__E000.Clear();
		}
		List<GameSettings.AxisGroup> axisBindings = this.m__E002.Shared.axisBindings;
		foreach (GameSettings.AxisGroup item2 in axisBindings)
		{
			_E001(item2, _E001: true);
			_E001(item2, _E001: false);
		}
		List<GameSettings.KeyGroup> keyBindings = this.m__E002.Shared.keyBindings;
		foreach (GameSettings.KeyGroup item3 in keyBindings)
		{
			CommandKeyPair commandKeyPair = UnityEngine.Object.Instantiate(_commandKeyPairTemplate);
			commandKeyPair.name = item3.keyName.ToString();
			commandKeyPair.transform.SetParent(_commandsContainer, worldPositionStays: false);
			commandKeyPair.gameObject.SetActive(value: true);
			commandKeyPair._E001(item3);
			commandKeyPair._E001 = (Action)Delegate.Combine(commandKeyPair._E001, (Action)delegate
			{
				this._E003 = false;
			});
			commandKeyPair._E002 = (Action)Delegate.Combine(commandKeyPair._E002, (Action)delegate
			{
				this._E003 = true;
			});
			this.m__E000.Add(commandKeyPair.gameObject);
		}
		if (this.m__E001 == null)
		{
			this.m__E001 = new List<_E827> { _invertedXAxis, _invertedYAxis, _holdToWalk, _holdToSprint, _holdToLean, _holdToAim, _holdToCrouch, _mouseSensitivity, _mouseSensitivityAiming };
		}
		for (int num = 0; num < this.m__E001.Count; num++)
		{
			int index = num;
			this.m__E001[num]._E2D2(delegate(float obj)
			{
				this.m__E002.Shared.ControlQualitiesUpdateActions[index](obj);
			});
		}
		_E002();
	}

	private void _E001(GameSettings.AxisGroup _E000, bool _E001)
	{
		CommandAxisPair commandAxisPair = UnityEngine.Object.Instantiate(_commandAxisPairTemplate);
		commandAxisPair.name = _E000.axisName.ToString();
		commandAxisPair.transform.SetParent(_commandsContainer, worldPositionStays: false);
		commandAxisPair.gameObject.SetActive(value: true);
		commandAxisPair._E001(_E000, _E001);
		commandAxisPair._E002 = (Action)Delegate.Combine(commandAxisPair._E002, (Action)delegate
		{
			this._E003 = false;
		});
		commandAxisPair._E003 = (Action)Delegate.Combine(commandAxisPair._E003, (Action)delegate
		{
			this._E003 = true;
		});
		this.m__E000.Add(commandAxisPair.gameObject);
	}

	private void _E002()
	{
		if (this.m__E001 != null && this.m__E001.Count > 0 && this.m__E001.Count == this.m__E002.Shared.ControlQualitiesUpdateActions.Count)
		{
			for (int i = 0; i < this.m__E001.Count; i++)
			{
				this.m__E001[i]._E2D1(this.m__E002.Shared._E00A(i));
			}
		}
	}

	public override void Close()
	{
		if (this.m__E000 == null || this.m__E000.Count <= 0)
		{
			return;
		}
		foreach (GameObject item in this.m__E000)
		{
			UnityEngine.Object.Destroy(item);
		}
	}

	[CompilerGenerated]
	private void _E003()
	{
		this._E003 = false;
	}

	[CompilerGenerated]
	private void _E004()
	{
		this._E003 = true;
	}

	[CompilerGenerated]
	private void _E005()
	{
		this._E003 = false;
	}

	[CompilerGenerated]
	private void _E006()
	{
		this._E003 = true;
	}
}
