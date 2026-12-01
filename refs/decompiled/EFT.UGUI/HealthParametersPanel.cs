using System;
using UnityEngine;

namespace EFT.UGUI;

public class HealthParametersPanel : MonoBehaviour
{
	[SerializeField]
	private BuffableHealthParameterPanel _overallHealth;

	[SerializeField]
	private HealthParameterPanel _temperature;

	[SerializeField]
	private HealthParameterPanel _poisoning;

	[SerializeField]
	private HealthParameterPanel _radiation;

	[SerializeField]
	private HealthParameterPanel _bloodPressure;

	[SerializeField]
	private BuffableHealthParameterPanel _hydration;

	[SerializeField]
	private BuffableHealthParameterPanel _energy;

	[SerializeField]
	private HealthParameterPanel _weight;

	private _E494 m__E000;

	private _E326 m__E001;

	public void _E000(_E494 _E000, _E326 _E001)
	{
		base.gameObject.SetActive(value: true);
		this.m__E000 = _E000;
		this.m__E001 = _E001;
		_E326 obj = this.m__E001;
		obj._E000 = (Action)Delegate.Combine(obj._E000, new Action(_E002));
		_E002();
		this._E001();
	}

	private void _E001()
	{
		_overallHealth._E000(this.m__E000.SummaryHealth, 10f, 0);
		_hydration._E000(this.m__E000.Hydration, 10f, 0);
		_energy._E000(this.m__E000.Energy, 10f, 0);
		_overallHealth._E000(this.m__E000.AddedHealth);
		_hydration._E000(this.m__E000.AddedHydration);
		_energy._E000(this.m__E000.AddedEnergy);
	}

	private void _E002()
	{
		if (_weight != null)
		{
			_weight._E000(new _E49A(this.m__E001.TotalWeight, 55f), 0f, 1);
		}
	}

	private void Update()
	{
		_E001();
	}

	public void _E003()
	{
		_E326 obj = this.m__E001;
		obj._E000 = (Action)Delegate.Remove(obj._E000, new Action(_E002));
		base.gameObject.SetActive(value: false);
	}
}
