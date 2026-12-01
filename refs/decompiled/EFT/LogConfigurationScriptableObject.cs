using System.Collections.Generic;
using NLog.Config;
using UnityEngine;

namespace EFT;

[CreateAssetMenu]
public class LogConfigurationScriptableObject : ScriptableObject
{
	public List<LoggingRuleConfig> RuleConfigs = new List<LoggingRuleConfig>();

	public LoggingConfiguration _E000(LoggingConfiguration _E000)
	{
		for (int i = 0; i < RuleConfigs.Count; i++)
		{
			LoggingRuleConfig loggingRuleConfig = RuleConfigs[i];
			loggingRuleConfig._E000(_E000.LoggingRules[i]);
		}
		return _E000;
	}

	public void Reset(LoggingConfiguration configuration)
	{
		RuleConfigs.Clear();
		foreach (LoggingRule loggingRule in configuration.LoggingRules)
		{
			RuleConfigs.Add(new LoggingRuleConfig(loggingRule));
		}
	}
}
