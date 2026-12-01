using System;
using System.Runtime.Serialization;

[Serializable]
public class BitMask : ICloneable, ISerializable
{
	private int m__E000;

	public int State
	{
		get
		{
			return this.m__E000;
		}
		set
		{
			if (value >= 0)
			{
				this.m__E000 = value;
			}
		}
	}

	public BitMask(int _E000)
	{
		State = _E000;
	}

	public BitMask()
	{
		State = 0;
	}

	public BitMask(SerializationInfo _E000, StreamingContext _E001)
	{
		State = (int)_E000.GetValue(_E914._E000(92759), typeof(int));
	}

	public void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		info.AddValue(_E914._E000(92759), State);
	}

	public void _E000()
	{
		State = 0;
	}

	public void _E001(int _E000)
	{
		State = _E000;
	}

	public void _E002(int _E000)
	{
		State |= _E000;
	}

	public void _E003(int _E000)
	{
		State &= ~_E000;
	}

	public bool _E004(int _E000)
	{
		return (State & _E000) != 0;
	}

	public object Clone()
	{
		return new BitMask(State);
	}

	public static void _E005(ref int _E000, int _E001)
	{
		_E000 |= _E001;
	}

	public static void _E006(ref int _E000, int _E001)
	{
		_E000 &= ~_E001;
	}

	public static bool _E007(ref int _E000, int _E001)
	{
		return (_E000 & _E001) != 0;
	}

	public override bool Equals(object obj)
	{
		BitMask bitMask = obj as BitMask;
		return bitMask != null && bitMask.State.Equals(this.m__E000);
	}

	protected bool Equals(BitMask other)
	{
		return this.m__E000 == other.m__E000;
	}

	public override int GetHashCode()
	{
		return this.m__E000.GetHashCode();
	}

	public static bool operator ==(BitMask o1, BitMask o2)
	{
		return o1.State == o2.State;
	}

	public static bool operator !=(BitMask o1, BitMask o2)
	{
		return o1.State != o2.State;
	}

	public static implicit operator BitMask(int i)
	{
		return new BitMask(i);
	}

	public static implicit operator int(BitMask mask)
	{
		return mask.State;
	}
}
