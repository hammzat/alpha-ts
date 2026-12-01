using System;

namespace UnityTest;

[Serializable]
public abstract class ComparerBaseGeneric<T> : ComparerBaseGeneric<T, T>
{
}
[Serializable]
public abstract class ComparerBaseGeneric<T1, T2> : ComparerBase
{
	public T2 constantValueGeneric = default(T2);

	public override object ConstValue
	{
		get
		{
			return constantValueGeneric;
		}
		set
		{
			constantValueGeneric = (T2)value;
		}
	}

	protected override bool UseCache => true;

	public override object _E228()
	{
		return default(T2);
	}

	private static bool _E000(Type _E000)
	{
		return _E000.IsValueType;
	}

	protected override bool Compare(object a, object b)
	{
		Type typeFromHandle = typeof(T2);
		if (b == null && _E000(typeFromHandle))
		{
			throw new ArgumentException(_E914._E000(59076));
		}
		return Compare((T1)a, (T2)b);
	}

	protected abstract bool Compare(T1 a, T2 b);

	public override Type[] _E220()
	{
		return new Type[1] { typeof(T1) };
	}

	public override Type[] _E227()
	{
		return new Type[1] { typeof(T2) };
	}
}
