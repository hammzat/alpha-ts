using System;
using System.Runtime.CompilerServices;

namespace EFT;

public class Standing
{
	public class _E511
	{
		public int min_level;

		public int min_sales_sum;

		public float standing;
	}

	private int _level;

	public int sales_sum;

	private float _standing;

	public _E511 next_level;

	private Action<float, float> OnStandingChanged;

	private Action<int, int> OnLoyaltyChanged;

	public int level
	{
		get
		{
			return _level;
		}
		set
		{
			if (_level != value)
			{
				int arg = value - _level;
				_level = value;
				if (OnLoyaltyChanged != null)
				{
					OnLoyaltyChanged(_level, arg);
				}
			}
		}
	}

	public float standing
	{
		get
		{
			return _standing;
		}
		set
		{
			if (_standing != value)
			{
				float arg = value - _standing;
				_standing = value;
				if (OnStandingChanged != null)
				{
					OnStandingChanged(_standing, arg);
				}
			}
		}
	}

	public event Action<float, float> _E000
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			OnStandingChanged = (Action<float, float>)Delegate.Combine(OnStandingChanged, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			OnStandingChanged = (Action<float, float>)Delegate.Remove(OnStandingChanged, value);
		}
	}

	public event Action<int, int> _E001
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			OnLoyaltyChanged = (Action<int, int>)Delegate.Combine(OnLoyaltyChanged, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			OnLoyaltyChanged = (Action<int, int>)Delegate.Remove(OnLoyaltyChanged, value);
		}
	}

	public void Update(Standing data)
	{
		level = data.level;
		sales_sum = data.sales_sum;
		standing = data.standing;
		next_level = data.next_level;
	}
}
