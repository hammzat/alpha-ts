using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UGUI;

public class SideSelectionToggle : Toggle
{
	[SerializeField]
	private Animator _lightSwitchAnimator;

	[SerializeField]
	private EPlayerSide _side;

	[SerializeField]
	private Image _sideIcon;

	[SerializeField]
	private UIAnimatedToggleSpawner _sideSelectionToggle;

	private Action<EPlayerSide> m__E000;

	public void _E000(Action<EPlayerSide> _E000)
	{
		this.m__E000 = _E000;
		onValueChanged.RemoveAllListeners();
		onValueChanged.AddListener(_E001);
	}

	private void _E001(bool _E000)
	{
		if (_E000 && this.m__E000 != null)
		{
			this.m__E000(_side);
		}
		_lightSwitchAnimator.SetBool(_side.ToString(), _E000);
		_sideSelectionToggle.SpawnedObject._E000 = _E000;
	}

	public override void OnPointerEnter(PointerEventData eventData)
	{
		base.OnPointerEnter(eventData);
		if (!base.isOn)
		{
			_lightSwitchAnimator.SetBool(_side.ToString(), value: true);
		}
		_sideSelectionToggle.SpawnedObject.OnPointerEnter(eventData);
	}

	public override void OnPointerExit(PointerEventData eventData)
	{
		base.OnPointerExit(eventData);
		if (!base.isOn)
		{
			_lightSwitchAnimator.SetBool(_side.ToString(), value: false);
		}
		_sideSelectionToggle.SpawnedObject.OnPointerExit(eventData);
	}
}
