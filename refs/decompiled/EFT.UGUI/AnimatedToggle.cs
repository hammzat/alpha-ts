using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI;

public class AnimatedToggle : Toggle
{
	[SerializeField]
	private string _onTrigger = _E914._E000(41328);

	[SerializeField]
	private string _offTrigger = _E914._E000(87490);

	public string OnTrigger
	{
		get
		{
			return _onTrigger;
		}
		set
		{
			_onTrigger = value;
		}
	}

	public string OffTrigger
	{
		get
		{
			return _offTrigger;
		}
		set
		{
			_offTrigger = value;
		}
	}

	internal bool _E000
	{
		get
		{
			return base.isOn;
		}
		set
		{
			base.isOn = value;
			if (base.transition == Transition.Animation)
			{
				_E000((!value) ? OffTrigger : OnTrigger);
			}
		}
	}

	protected override void Awake()
	{
		base.Awake();
		onValueChanged.AddListener(delegate(bool _E000)
		{
			this._E000 = _E000;
		});
	}

	private void _E000(string _E000)
	{
		if (!(base.animator == null) && base.animator.enabled && base.animator.isActiveAndEnabled && !(base.animator.runtimeAnimatorController == null) && !string.IsNullOrEmpty(_E000))
		{
			base.animator.ResetTrigger(OnTrigger);
			base.animator.ResetTrigger(OffTrigger);
			base.animator.SetTrigger(_E000);
		}
	}

	protected override void InstantClearState()
	{
		if (base.transition == Transition.Animation)
		{
			_E000(OffTrigger);
		}
		base.InstantClearState();
	}

	[CompilerGenerated]
	private void _E001(bool _E000)
	{
		this._E000 = _E000;
	}
}
