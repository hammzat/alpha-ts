namespace EFT;

public sealed class RadExposureHealer : EffectWithoutSerialization
{
	private new float _E000;

	public override bool IsStackable => true;

	public RadExposureHealer(_E475 _E000, EBodyPart _E001, float _E002, float? _E003)
		: base(_E000, _E001, _E003)
	{
		this._E000 = _E002;
	}

	public override void _E1D6(float _E000)
	{
		if (this._E000 > 0f)
		{
			this._E000 -= _E000;
			return;
		}
		float? effectTime = base.EffectTime;
		if (effectTime.HasValue && effectTime.Value > 0f)
		{
			float? effectTime2 = base.EffectTime;
			base.EffectTime = ((!effectTime2.HasValue) ? ((float?)null) : new float?(effectTime2.Value - _E000));
		}
		else
		{
			_E1DB();
		}
	}

	public override void _E1DB()
	{
		bool flag = base._E000._E1CC<_E45F.RadExposure>(EBodyPart.Stomach);
		base._E000._E1CC<RadExposureHealer>(EBodyPart.Head);
		base._E000._E1D4(this, flag);
	}

	public override void _E1DA()
	{
		base._E000._E1CC<RadExposureHealer>(EBodyPart.Head);
	}
}
