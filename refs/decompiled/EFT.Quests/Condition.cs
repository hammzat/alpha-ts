using System;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

namespace EFT.Quests;

[_E07A(typeof(_E543))]
public abstract class Condition
{
	public enum CompareMethod
	{
		[_E065(">=")]
		MoreOrEqual,
		[_E065("==")]
		Equal,
		[_E065("!=")]
		NotEqual,
		[_E065(">")]
		More,
		[_E065("<")]
		Less,
		[_E065("<=")]
		LessOrEqual
	}

	private int _identity;

	private Func<Condition, float> _currentValueGetter;

	[_E066]
	public string id { get; private set; }

	[DefaultValue(0)]
	[_E066]
	public float value { get; private set; }

	[DefaultValue(CompareMethod.MoreOrEqual)]
	[_E066]
	public CompareMethod compareMethod { get; private set; }

	[_E066]
	public string description { get; private set; }

	public event Action<Condition> OnDisconnect;

	public virtual bool Test(object testValue)
	{
		float num = (float)Convert.ToDouble(testValue);
		return compareMethod switch
		{
			CompareMethod.Equal => Mathf.Approximately(num, value), 
			CompareMethod.NotEqual => !Mathf.Approximately(num, value), 
			CompareMethod.Less => num < value, 
			CompareMethod.LessOrEqual => num <= value, 
			CompareMethod.More => num > value, 
			CompareMethod.MoreOrEqual => num >= value, 
			_ => false, 
		};
	}

	public void SetCurrentValueGetter(Func<Condition, float> getter)
	{
		_currentValueGetter = getter;
	}

	public float GetCurrentValue()
	{
		return _currentValueGetter(this);
	}

	public void Disconnect()
	{
		_currentValueGetter = null;
		if (OnDisconnect != null)
		{
			OnDisconnect(this);
		}
	}

	public bool Test()
	{
		float currentValue = GetCurrentValue();
		return Test(currentValue);
	}

	public bool HasGetter()
	{
		return _currentValueGetter != null;
	}

	public int GetIdentity()
	{
		if (_identity == 0)
		{
			_identity = CalculateIdentity(IdentityFields().ToArray());
		}
		return _identity;
	}

	protected virtual List<object> IdentityFields()
	{
		List<object> list = new List<object>();
		list.Add(GetType());
		return list;
	}

	public static int CalculateIdentity(object[] fields)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < fields.Length; i++)
		{
			if (fields[i] != null)
			{
				list.Add(fields[i].GetHashCode());
			}
			else
			{
				list.Add(0);
			}
		}
		list.Sort();
		int num = 17;
		for (int j = 0; j < list.Count; j++)
		{
			num = num * 23 + list[j];
		}
		return num;
	}
}
