using UnityEngine;

public class BotAimingSettings : ScriptableObject
{
	private static BotAimingSettings _E000;

	public AnimationCurve HandOscillationCurve;

	public AnimationCurve VisionSettings;

	public static BotAimingSettings Instance => _E000 ?? (_E000 = Resources.Load<BotAimingSettings>(_E914._E000(25810)));
}
