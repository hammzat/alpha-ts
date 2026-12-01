using System;
using System.Linq;
using System.Runtime.CompilerServices;
using NLog;
using NLog.Config;
using NLog.Targets;

namespace EFT;

[Serializable]
public class LoggingRuleConfig
{
	public string LogPattern;

	public LoggingLevelConfig[] LoggingLevelConfigs;

	public string Targets;

	public bool IsFinal;

	public LoggingRuleConfig(LoggingRule _E000)
	{
		LogPattern = _E000.LoggerNamePattern;
		LoggingLevelConfigs = new LoggingLevelConfig[LogLevel.AllLoggingLevels.Count()];
		int num = 0;
		foreach (LogLevel allLoggingLevel in LogLevel.AllLoggingLevels)
		{
			LoggingLevelConfigs[num++] = new LoggingLevelConfig
			{
				Name = allLoggingLevel.Name,
				IsEnabled = _E000.IsLoggingEnabledForLevel(allLoggingLevel)
			};
		}
		Targets = _E000.Targets.Select((Target target) => target.Name).ToArray()._E001(_E914._E000(26671));
		IsFinal = _E000.Final;
	}

	public void _E000(LoggingRule _E000)
	{
		LoggingLevelConfig[] loggingLevelConfigs = LoggingLevelConfigs;
		foreach (LoggingLevelConfig loggingLevelConfig in loggingLevelConfigs)
		{
			if (loggingLevelConfig.IsEnabled)
			{
				_E000.EnableLoggingForLevel(LogLevel.FromString(loggingLevelConfig.Name));
			}
			else
			{
				_E000.DisableLoggingForLevel(LogLevel.FromString(loggingLevelConfig.Name));
			}
		}
	}

	[CompilerGenerated]
	private static string _E001(Target _E000)
	{
		return _E000.Name;
	}
}
