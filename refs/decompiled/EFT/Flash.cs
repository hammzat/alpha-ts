namespace EFT;

public sealed class Flash : EffectWithoutSerialization
{
	public Flash(_E45F _E000, EBodyPart _E001, float? _E002)
		: base(_E000, _E001, _E002)
	{
	}

	public override void _E1D6(float _E000)
	{
		float? effectTime = base.EffectTime;
		if (effectTime.HasValue && effectTime.Value >= 0f)
		{
			float? effectTime2 = base.EffectTime;
			base.EffectTime = ((!effectTime2.HasValue) ? ((float?)null) : new float?(effectTime2.Value - _E000));
		}
		else
		{
			base.EffectTime = null;
			base._E000._E1CC<Flash>(EBodyPart.Head);
		}
	}

	public override void _E1D8(float _E000)
	{
		base._E000._E1CD(this);
	}
}
