using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.UGUI.Utilities;

public class UpdatableToggle : Toggle, _E827
{
	private Action<float> m__E000;

	protected override void Awake()
	{
		base.Awake();
		onValueChanged.AddListener(delegate(bool _E000)
		{
			_E2D1(_E000 ? 1 : 0);
		});
	}

	public void _E2D1(float _E000, bool _E001 = true, float? _E002 = null, float? _E003 = null)
	{
		_E000 = Mathf.Clamp(_E000, 0f, 1f);
		this._E000(_E000 > 0f, _E001);
		if (this.m__E000 != null && _E001)
		{
			this.m__E000(_E000);
		}
	}

	public void _E2D2(Action<float> _E000)
	{
		this.m__E000 = _E000;
	}

	public float _E2D3()
	{
		return base.isOn ? 1 : 0;
	}

	[CompilerGenerated]
	private void _E000(bool _E000)
	{
		_E2D1(_E000 ? 1 : 0);
	}
}
