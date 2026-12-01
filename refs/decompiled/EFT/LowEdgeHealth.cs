using UnityEngine;

namespace EFT;

public sealed class LowEdgeHealth : EffectWithoutSerialization
{
	private new readonly float _E000;

	public _E45F PlayerHealth => base._E000 as _E45F;

	public LowEdgeHealth(_E45F _E000, EBodyPart _E001)
		: base(_E000, _E001, null)
	{
		this._E000 = Time.time + ((_E476)this)._E000.LowEdgeHealth.EffectDecreaseTime;
		base.CurrentAmount = 0f;
	}

	public override void _E1D6(float _E000)
	{
		if (CurrentAmount < 1f)
		{
			float num = _E000 / ((_E476)this)._E000.LowEdgeHealth.EffectIncreaseTime;
			base.CurrentAmount = CurrentAmount + num;
		}
	}

	public override bool _E1D7()
	{
		if (PlayerHealth.BodyPartsHealth._E000().CurrentValue < ((_E476)this)._E000.LowEdgeHealth.StartCommonHealth)
		{
			return false;
		}
		return true;
	}

	public override void _E1D8(float _E000)
	{
		if (Time.time >= this._E000)
		{
			base.CurrentAmount = CurrentAmount - _E000 / ((_E476)this)._E000.LowEdgeHealth.EffectDecreaseTime;
			return;
		}
		base.EffectTime = 0f;
		PlayerHealth._E1CD(this);
	}
}
