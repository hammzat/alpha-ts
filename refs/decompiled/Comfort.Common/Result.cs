using System;

namespace Comfort.Common;

[Serializable]
public struct Result<T>
{
	public T Value { get; set; }

	public string Error { get; set; }

	public _E1AA.BackEndErrorCode ErrorCode { get; set; }

	public bool Complete => !object.ReferenceEquals(Value, null) || Error != null;

	public bool Succeed => !object.ReferenceEquals(Value, null) && Error == null;

	public bool Failed => Error != null;

	public Result(T _E000)
	{
		Value = _E000;
	}

	public Result(T _E000, string _E001)
	{
		Value = _E000;
		Error = _E001;
	}

	public Result(T _E000, string _E001, _E1AA.BackEndErrorCode _E002)
	{
		Value = _E000;
		Error = _E001;
		ErrorCode = _E002;
	}

	public static implicit operator Result<T>(T value)
	{
		return new Result<T>(value);
	}
}
[Serializable]
public struct Result<T0, T1>(T0 _E000, T1 _E001)
{
	public T0 Value0 { get; set; } = _E000;

	public T1 Value1 { get; set; } = _E001;

	public string Error { get; set; }

	public _E1AA.BackEndErrorCode ErrorCode { get; set; }

	public bool Complete => !object.ReferenceEquals(Value0, null) || !object.ReferenceEquals(Value1, null) || Error != null;

	public bool Succeed => !object.ReferenceEquals(Value0, null) && !object.ReferenceEquals(Value1, null) && Error == null;

	public bool Failed => Error != null;
}
[Serializable]
public struct Result<T0, T1, T2>(T0 _E000, T1 _E001, T2 _E002)
{
	public T0 Value0 { get; set; } = _E000;

	public T1 Value1 { get; set; } = _E001;

	public T2 Value2 { get; set; } = _E002;

	public string Error { get; set; }

	public bool Complete => !object.ReferenceEquals(Value0, null) || !object.ReferenceEquals(Value1, null) || !object.ReferenceEquals(Value2, null) || Error != null;

	public bool Succeed => !object.ReferenceEquals(Value0, null) && !object.ReferenceEquals(Value1, null) && !object.ReferenceEquals(Value2, null) && Error == null;

	public bool Failed => Error != null;
}
[Serializable]
public struct Result<T0, T1, T2, T3>(T0 _E000, T1 _E001, T2 _E002, T3 _E003)
{
	public T0 Value0 { get; set; } = _E000;

	public T1 Value1 { get; set; } = _E001;

	public T2 Value2 { get; set; } = _E002;

	public T3 Value3 { get; set; } = _E003;

	public string Error { get; set; }

	public bool Complete => !object.ReferenceEquals(Value0, null) || !object.ReferenceEquals(Value1, null) || !object.ReferenceEquals(Value2, null) || !object.ReferenceEquals(Value3, null) || Error != null;

	public bool Succeed => !object.ReferenceEquals(Value0, null) && !object.ReferenceEquals(Value1, null) && !object.ReferenceEquals(Value2, null) && !object.ReferenceEquals(Value3, null) && Error == null;

	public bool Failed => Error != null;
}
[Serializable]
public struct Result<T0, T1, T2, T3, T4>(T0 _E000, T1 _E001, T2 _E002, T3 _E003, T4 _E004)
{
	public T0 Value0 { get; set; } = _E000;

	public T1 Value1 { get; set; } = _E001;

	public T2 Value2 { get; set; } = _E002;

	public T3 Value3 { get; set; } = _E003;

	public T4 Value4 { get; set; } = _E004;

	public string Error { get; set; }

	public bool Complete => !object.ReferenceEquals(Value0, null) || !object.ReferenceEquals(Value1, null) || !object.ReferenceEquals(Value2, null) || !object.ReferenceEquals(Value3, null) || !object.ReferenceEquals(Value4, null) || Error != null;

	public bool Succeed => !object.ReferenceEquals(Value0, null) && !object.ReferenceEquals(Value1, null) && !object.ReferenceEquals(Value2, null) && !object.ReferenceEquals(Value3, null) && !object.ReferenceEquals(Value4, null) && Error == null;

	public bool Failed => Error != null;
}
