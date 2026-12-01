namespace EFT;

public sealed class SandingScreen : EffectWithoutSerialization
{
	public SandingScreen(_E45F _E000, EBodyPart _E001, float? _E002)
		: base(_E000, _E001, _E002)
	{
	}

	public override void _E1D6(float _E000)
	{
		float? effectTime = base.EffectTime;
		base.EffectTime = ((!effectTime.HasValue) ? ((float?)null) : new float?(effectTime.Value - _E000));
		float? effectTime2 = base.EffectTime;
		if (effectTime2.HasValue && effectTime2.Value <= 0f)
		{
			base._E000._E1CC<SandingScreen>(EBodyPart.Head);
		}
	}

	public override void _E1D8(float _E000)
	{
		base._E000._E1CD(this);
	}
}
