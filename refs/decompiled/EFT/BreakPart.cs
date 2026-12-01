namespace EFT;

public abstract class BreakPart : EffectWithSerialization
{
	public float PainTime;

	protected bool DebugMode;

	public _E45F PlayerHealth => base._E000 as _E45F;

	public override string IconId => _E914._E000(49944);

	protected BreakPart(_E475 playerHealth, _E48E effectInfo)
		: base(playerHealth, effectInfo)
	{
	}

	protected void AddStatsChanger(_E45E stat, float statFactor, float applyingTime)
	{
		PlayerHealth.Stats._E003(stat, this, statFactor, applyingTime, 1f);
	}

	protected void AddStatsChanger(_E45E stat, float statFactor, float applyingTime, float currentTime)
	{
		PlayerHealth.Stats._E003(stat, this, statFactor, applyingTime, currentTime);
	}
}
