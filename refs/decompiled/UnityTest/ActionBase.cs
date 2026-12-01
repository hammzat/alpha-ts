using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace UnityTest;

public abstract class ActionBase : ScriptableObject
{
	public GameObject go;

	protected object m_ObjVal;

	private _E57C m_MemberResolver;

	public string thisPropertyPath = string.Empty;

	protected virtual bool UseCache => false;

	public virtual Type[] _E220()
	{
		return null;
	}

	public virtual int _E221()
	{
		return 2;
	}

	public virtual string[] _E222()
	{
		return new string[0];
	}

	public bool _E000()
	{
		if (m_MemberResolver == null)
		{
			m_MemberResolver = new _E57C(go, thisPropertyPath);
		}
		m_ObjVal = m_MemberResolver._E000(UseCache);
		return Compare(m_ObjVal);
	}

	protected abstract bool Compare(object objVal);

	public virtual Type _E223()
	{
		return typeof(object);
	}

	public virtual string _E224()
	{
		string text = string.Empty;
		foreach (FieldInfo item in from _E000 in GetType().GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public)
			where _E000.FieldType.IsSerializable
			select _E000)
		{
			object obj = item.GetValue(this);
			if (obj is double num)
			{
				obj = num.ToString(_E914._E000(58941));
			}
			if (obj is float num2)
			{
				obj = num2.ToString(_E914._E000(58941));
			}
			text = string.Concat(text, obj, _E914._E000(24357));
		}
		return text;
	}

	private IEnumerable<FieldInfo> _E001(Type _E000)
	{
		return _E000.GetFields(BindingFlags.Instance | BindingFlags.Public);
	}

	public ActionBase _E002(GameObject _E000, GameObject _E001)
	{
		ActionBase actionBase = ScriptableObject.CreateInstance(GetType()) as ActionBase;
		IEnumerable<FieldInfo> enumerable = this._E001(GetType());
		foreach (FieldInfo item in enumerable)
		{
			object obj = item.GetValue(this);
			if (obj is GameObject && obj as GameObject == _E000)
			{
				obj = _E001;
			}
			item.SetValue(actionBase, obj);
		}
		return actionBase;
	}

	public virtual void _E225(AssertionComponent _E000)
	{
		Debug.LogException(new _E579(_E000), _E000._E000());
	}

	public virtual string _E226()
	{
		return string.Concat(GetType().Name, _E914._E000(58922), go, _E914._E000(58909), thisPropertyPath, _E914._E000(58882), m_ObjVal);
	}

	[CompilerGenerated]
	private static bool _E003(FieldInfo _E000)
	{
		return _E000.FieldType.IsSerializable;
	}
}
