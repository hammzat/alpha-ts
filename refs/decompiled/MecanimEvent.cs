using System;

[Serializable]
public class MecanimEvent
{
	public string functionName;

	public float normalizedTime;

	public MecanimEventParamTypes paramType;

	public int intParam;

	public float floatParam;

	public string stringParam;

	public bool boolParam;

	public EventCondition condition;

	public bool critical;

	public bool isEnable = true;

	private EventContext context;

	public static EventContext Context { get; protected set; }

	public object parameter => paramType switch
	{
		MecanimEventParamTypes.Int32 => intParam, 
		MecanimEventParamTypes.Float => floatParam, 
		MecanimEventParamTypes.String => stringParam, 
		MecanimEventParamTypes.Boolean => boolParam, 
		_ => null, 
	};

	public MecanimEvent()
	{
		condition = new EventCondition();
	}

	public MecanimEvent(MecanimEvent _E000)
	{
		normalizedTime = _E000.normalizedTime;
		functionName = _E000.functionName;
		paramType = _E000.paramType;
		switch (paramType)
		{
		case MecanimEventParamTypes.Int32:
			intParam = _E000.intParam;
			break;
		case MecanimEventParamTypes.Float:
			floatParam = _E000.floatParam;
			break;
		case MecanimEventParamTypes.String:
			stringParam = _E000.stringParam;
			break;
		case MecanimEventParamTypes.Boolean:
			boolParam = _E000.boolParam;
			break;
		}
		condition = new EventCondition(_E000.condition.conditions);
		critical = _E000.critical;
		isEnable = _E000.isEnable;
	}

	public void _E000(EventContext _E000)
	{
		context = _E000;
		context.current = this;
	}

	public static void _E001(MecanimEvent _E000)
	{
		Context = _E000.context;
	}
}
