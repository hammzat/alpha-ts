using UnityEngine;

public class AIDebugSettings : ScriptableObject
{
	private static AIDebugSettings _E000;

	public bool CoverPointDrawEnable;

	public Texture2D CoverPointIcon;

	public Texture2D BearingPointIcon;

	public Texture2D SelectedBearingPointIcon;

	public static AIDebugSettings Instance => _E000 ?? (_E000 = Resources.Load<AIDebugSettings>(_E914._E000(26464)));
}
