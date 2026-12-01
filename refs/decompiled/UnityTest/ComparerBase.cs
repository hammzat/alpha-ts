using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace UnityTest;

public abstract class ComparerBase : ActionBase
{
	public enum CompareToType
	{
		CompareToObject,
		CompareToConstantValue,
		CompareToNull
	}

	public CompareToType compareToType;

	public GameObject other;

	protected object m_ObjOtherVal;

	public string otherPropertyPath = string.Empty;

	private new _E57C _E000;

	[CompilerGenerated]
	private object _E001;

	public virtual object ConstValue
	{
		[CompilerGenerated]
		get
		{
			return _E001;
		}
		[CompilerGenerated]
		set
		{
			_E001 = value;
		}
	}

	protected abstract bool Compare(object a, object b);

	protected override bool Compare(object objValue)
	{
		if (compareToType == CompareToType.CompareToConstantValue)
		{
			m_ObjOtherVal = ConstValue;
		}
		else if (compareToType == CompareToType.CompareToNull)
		{
			m_ObjOtherVal = null;
		}
		else if (other == null)
		{
			m_ObjOtherVal = null;
		}
		else
		{
			if (_E000 == null)
			{
				_E000 = new _E57C(other, otherPropertyPath);
			}
			m_ObjOtherVal = _E000._E000(UseCache);
		}
		return Compare(objValue, m_ObjOtherVal);
	}

	public virtual Type[] _E227()
	{
		return null;
	}

	public virtual object _E228()
	{
		throw new NotImplementedException();
	}

	public override string _E226()
	{
		string text = GetType().Name + _E914._E000(59121) + go.name + _E914._E000(59109) + thisPropertyPath + _E914._E000(24357) + compareToType;
		string text2;
		switch (compareToType)
		{
		case CompareToType.CompareToObject:
			text2 = text;
			text = string.Concat(text2, _E914._E000(7270), other, _E914._E000(58909), otherPropertyPath, _E914._E000(59115));
			break;
		case CompareToType.CompareToConstantValue:
			text2 = text;
			text = string.Concat(text2, _E914._E000(24357), ConstValue, _E914._E000(59115));
			break;
		case CompareToType.CompareToNull:
			text += _E914._E000(59115);
			break;
		}
		text2 = text;
		return string.Concat(text2, _E914._E000(59090), m_ObjOtherVal, _E914._E000(59102), m_ObjVal);
	}
}
