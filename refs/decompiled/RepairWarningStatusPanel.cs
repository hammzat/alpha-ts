using System;
using System.Collections.Generic;
using EFT.UGUI;
using UnityEngine;

public class RepairWarningStatusPanel : UIElement
{
	[SerializeField]
	private RepairWarningStatus _errorPanelTemplate;

	[SerializeField]
	private RepairWarningStatus _warningPanelTemplate;

	[SerializeField]
	private RectTransform _warningsPlaceholder;

	[SerializeField]
	private ConditionCharacteristicsSlider _characteristicsSlider;

	[SerializeField]
	private UIButtonSpawner _repairButton;

	[SerializeField]
	private CanvasGroup _repairerParametersPanel;

	private new readonly Dictionary<ERepairStatusWarning, RepairWarningStatus> m__E000 = new Dictionary<ERepairStatusWarning, RepairWarningStatus>();

	public RepairWarningStatus _maximumDurabilityWarning;

	private new RepairWarningStatus _E000
	{
		get
		{
			if (_maximumDurabilityWarning == null)
			{
				_maximumDurabilityWarning = UnityEngine.Object.Instantiate(_warningPanelTemplate);
				_maximumDurabilityWarning.transform.SetParent(_warningsPlaceholder, worldPositionStays: false);
			}
			return _maximumDurabilityWarning;
		}
	}

	public void _E000(float _E000, float _E001)
	{
		if (_E001 > 0f)
		{
			this._E000._E000(string.Format(_E914._E000(46402)._E000(), Math.Round(_characteristicsSlider.MaxDurabilityChangePrediction, 1), _E001));
		}
		else
		{
			this._E000.Close();
		}
	}

	public void _E001(ERepairStatusWarning _E000, bool _E001)
	{
		if (this.m__E000.ContainsKey(_E000) && !_E001)
		{
			this.m__E000[_E000].Close();
			this.m__E000.Remove(_E000);
		}
		else if (!this.m__E000.ContainsKey(_E000) && _E001)
		{
			RepairWarningStatus repairWarningStatus = UnityEngine.Object.Instantiate(_errorPanelTemplate);
			repairWarningStatus.transform.SetParent(_warningsPlaceholder, worldPositionStays: false);
			repairWarningStatus._E000(_E000.ToString()._E000());
			this.m__E000.Add(_E000, repairWarningStatus);
		}
		_characteristicsSlider._E004(this.m__E000.ContainsKey(ERepairStatusWarning.BrokenItem));
		_characteristicsSlider._E005(this.m__E000.ContainsKey(ERepairStatusWarning.BrokenItem));
		_repairButton.SpawnedObject.interactable = !this.m__E000.ContainsKey(ERepairStatusWarning.ExceptionItem) && !this.m__E000.ContainsKey(ERepairStatusWarning.NotEnoughMoney);
		_E002(!this.m__E000.ContainsKey(ERepairStatusWarning.ExceptionItem));
	}

	private void _E002(bool _E000)
	{
		_repairerParametersPanel.interactable = _E000;
		_repairerParametersPanel.alpha = ((!_E000) ? 0.3f : 1f);
	}
}
