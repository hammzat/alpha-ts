using System.Collections.Generic;
using System.Linq;

namespace EFT;

public sealed class Pain : EffectWithoutSerialization
{
	private new readonly List<float> m__E000 = new List<float>();

	private _E486 _E001;

	private float _E002;

	private float _E003;

	public _E45F PlayerHealth => base._E000 as _E45F;

	public override string IconId => _E914._E000(50131);

	public Pain(_E45F _E000, EBodyPart _E001, float _E002, float? _E003)
		: base(_E000, _E001, _E003)
	{
		this._E002 = _E002;
	}

	private new void _E000()
	{
		_E001 = ((_E476)this)._E000.Pain;
	}

	public override void _E1DE(float _E000)
	{
		base.CurrentAmount = CurrentAmount + _E000;
	}

	public override void _E1D6(float _E000)
	{
		if (_E002 >= 0f)
		{
			_E002 -= _E000;
			if (_E002 < 0f)
			{
				this._E000();
			}
		}
		else if (base.EffectTime.HasValue)
		{
			float? effectTime = base.EffectTime;
			base.EffectTime = ((!effectTime.HasValue) ? ((float?)null) : new float?(effectTime.Value - _E000));
			float? effectTime2 = base.EffectTime;
			if (effectTime2.HasValue && effectTime2.Value <= 0f)
			{
				PlayerHealth._E1CC(this);
			}
		}
	}

	public override bool _E1D7()
	{
		foreach (List<_E476> value in PlayerHealth._E1D2().Values)
		{
			foreach (_E476 item in value)
			{
				if (item is BreakPart { PainTime: >0f } breakPart)
				{
					this.m__E000.Add(breakPart.PainTime);
				}
			}
		}
		if (this.m__E000.Count > 0)
		{
			base.EffectTime = this.m__E000.Max();
			this.m__E000.Clear();
			return false;
		}
		return !PlayerHealth._E1CE<ShootOnArmor>(EBodyPart.Stomach) && !PlayerHealth._E1CE<_E45F.Dehydration>(EBodyPart.Stomach);
	}

	public override void _E1D8(float _E000)
	{
		if (_E003 > 0f)
		{
			_E003 -= _E000;
			base.CurrentAmount = CurrentAmount - _E000 / _E001.EffectDecreaseTime;
		}
		else
		{
			base.EffectTime = 0f;
			PlayerHealth._E1CD(this);
		}
	}
}
