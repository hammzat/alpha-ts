using UnityEngine;

public class LoggingSettings : ScriptableObject
{
	private static LoggingSettings _E000;

	public bool AILogging;

	public static LoggingSettings Instance => _E000 ?? (_E000 = Resources.Load<LoggingSettings>(_E914._E000(51368)));
}
