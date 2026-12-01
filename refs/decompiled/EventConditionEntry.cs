using System;
using UnityEngine;

[Serializable]
public class EventConditionEntry
{
	private delegate bool _E437(Animator _E000);

	public string conditionParam;

	public EventConditionParamTypes conditionParamType;

	public EventConditionModes conditionMode;

	public float floatValue;

	public int intValue;

	public bool boolValue;

	private int _cachedHash;

	private _E437 _conditionDelegate;

	public bool _E000(Animator _E000)
	{
		if (_conditionDelegate == null)
		{
			_cachedHash = Animator.StringToHash(conditionParam);
			_E001();
		}
		return _conditionDelegate(_E000);
	}

	private void _E001()
	{
		switch (conditionParamType)
		{
		case EventConditionParamTypes.Int:
			switch (conditionMode)
			{
			case EventConditionModes.Equal:
				_conditionDelegate = _E00A;
				break;
			case EventConditionModes.NotEqual:
				_conditionDelegate = _E009;
				break;
			case EventConditionModes.GreaterThan:
				_conditionDelegate = _E008;
				break;
			case EventConditionModes.LessThan:
				_conditionDelegate = _E007;
				break;
			case EventConditionModes.GreaterEqualThan:
				_conditionDelegate = _E006;
				break;
			case EventConditionModes.LessEqualThan:
				_conditionDelegate = _E005;
				break;
			}
			break;
		case EventConditionParamTypes.Float:
			switch (conditionMode)
			{
			case EventConditionModes.GreaterThan:
				_conditionDelegate = _E004;
				break;
			case EventConditionModes.LessThan:
				_conditionDelegate = _E003;
				break;
			}
			break;
		case EventConditionParamTypes.Boolean:
			_conditionDelegate = _E002;
			break;
		}
	}

	private bool _E002(Animator _E000)
	{
		bool flag = _E000.GetBool(_cachedHash);
		return flag == boolValue;
	}

	private bool _E003(Animator _E000)
	{
		float num = _E000.GetFloat(_cachedHash);
		return num < floatValue;
	}

	private bool _E004(Animator _E000)
	{
		float num = _E000.GetFloat(_cachedHash);
		return num > floatValue;
	}

	private bool _E005(Animator _E000)
	{
		int integer = _E000.GetInteger(_cachedHash);
		return integer <= intValue;
	}

	private bool _E006(Animator _E000)
	{
		int integer = _E000.GetInteger(_cachedHash);
		return integer >= intValue;
	}

	private bool _E007(Animator _E000)
	{
		int integer = _E000.GetInteger(_cachedHash);
		return integer < intValue;
	}

	private bool _E008(Animator _E000)
	{
		int integer = _E000.GetInteger(_cachedHash);
		return integer > intValue;
	}

	private bool _E009(Animator _E000)
	{
		int integer = _E000.GetInteger(_cachedHash);
		return integer != intValue;
	}

	private bool _E00A(Animator _E000)
	{
		int integer = _E000.GetInteger(_cachedHash);
		return integer == intValue;
	}
}
