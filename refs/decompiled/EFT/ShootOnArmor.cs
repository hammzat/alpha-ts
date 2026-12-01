using System.Runtime.CompilerServices;

namespace EFT;

public sealed class ShootOnArmor : EffectWithoutSerialization
{
	public ShootOnArmor(_E45F _E000, EBodyPart _E001, float? _E002)
		: base(_E000, _E001, _E002)
	{
		this._E000();
	}

	private new void _E000()
	{
		base._E000._E1CA(EBodyPart.Head, (EBodyPart _E000) => new Pain(base._E000 as _E45F, _E000, 0f, null));
	}

	public override void _E1D6(float _E000)
	{
		float? effectTime = base.EffectTime;
		base.EffectTime = ((!effectTime.HasValue) ? ((float?)null) : new float?(effectTime.Value - _E000));
		float? effectTime2 = base.EffectTime;
		if (effectTime2.HasValue && effectTime2.Value <= 0f)
		{
			base._E000._E1CC<ShootOnArmor>(EBodyPart.Stomach);
		}
	}

	public override void _E1D9()
	{
		base._E000._E1CC<Pain>(EBodyPart.Head);
		base._E000._E1CC<_E45F.Contusion>(EBodyPart.Stomach);
	}

	public override void _E1D8(float _E000)
	{
		base._E000._E1CD(this);
	}

	[CompilerGenerated]
	private Pain _E001(EBodyPart _E000)
	{
		return new Pain(base._E000 as _E45F, _E000, 0f, null);
	}
}
