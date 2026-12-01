using System;

namespace UnityTest;

public abstract class ActionBaseGeneric<T> : ActionBase
{
	protected override bool UseCache => true;

	protected override bool Compare(object objVal)
	{
		return Compare((T)objVal);
	}

	protected abstract bool Compare(T objVal);

	public override Type[] _E220()
	{
		return new Type[1] { typeof(T) };
	}

	public override Type _E223()
	{
		return typeof(T);
	}
}
