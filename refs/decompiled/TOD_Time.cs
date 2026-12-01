using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class TOD_Time : MonoBehaviour
{
	public _E219 GameDateTime;

	[_E017(1f)]
	[Tooltip("Length of one day in minutes.")]
	public float DayLengthInMinutes = 30f;

	[Tooltip("Set the date to the current device date on start.")]
	public bool UseDeviceDate;

	[Tooltip("Set the time to the current device time on start.")]
	public bool UseDeviceTime;

	[Tooltip("Apply the time curve when progressing time.")]
	public bool UseTimeCurve;

	[Tooltip("Time progression curve.")]
	public AnimationCurve TimeCurve = AnimationCurve.Linear(0f, 0f, 24f, 24f);

	private TOD_Sky m__E000;

	private AnimationCurve m__E001;

	private AnimationCurve m__E002;

	private Action m__E003;

	private Action m__E004;

	private Action m__E005;

	private Action _E006;

	private Action _E007;

	public event Action _E000
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			this.m__E003 = (Action)Delegate.Combine(this.m__E003, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			this.m__E003 = (Action)Delegate.Remove(this.m__E003, value);
		}
	}

	public event Action _E001
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			this.m__E004 = (Action)Delegate.Combine(this.m__E004, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			this.m__E004 = (Action)Delegate.Remove(this.m__E004, value);
		}
	}

	public event Action _E002
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			this.m__E005 = (Action)Delegate.Combine(this.m__E005, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			this.m__E005 = (Action)Delegate.Remove(this.m__E005, value);
		}
	}

	public event Action _E003
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			_E006 = (Action)Delegate.Combine(_E006, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			_E006 = (Action)Delegate.Remove(_E006, value);
		}
	}

	public event Action _E004
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			_E007 = (Action)Delegate.Combine(_E007, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			_E007 = (Action)Delegate.Remove(_E007, value);
		}
	}

	public void _E000()
	{
		TimeCurve.preWrapMode = WrapMode.Once;
		TimeCurve.postWrapMode = WrapMode.Once;
		_E005(TimeCurve, out this.m__E001, out this.m__E002);
		this.m__E001.preWrapMode = WrapMode.Loop;
		this.m__E001.postWrapMode = WrapMode.Loop;
		this.m__E002.preWrapMode = WrapMode.Loop;
		this.m__E002.postWrapMode = WrapMode.Loop;
	}

	public float _E001(float _E000)
	{
		float num = this.m__E002.Evaluate(this.m__E000.Cycle.Hour) + _E000;
		_E000 = this.m__E001.Evaluate(num) - this.m__E000.Cycle.Hour;
		if (num >= 24f)
		{
			_E000 += (float)((int)num / 24 * 24);
		}
		else if (num < 0f)
		{
			_E000 += (float)(((int)num / 24 - 1) * 24);
		}
		return _E000;
	}

	public void _E002(float _E000, bool _E001 = true)
	{
		if (GameDateTime == null && UseTimeCurve && _E001)
		{
			_E000 = this._E001(_E000);
		}
		DateTime dateTime = this.m__E000.Cycle.DateTime;
		DateTime dateTime2 = ((GameDateTime == null) ? dateTime.AddHours(_E000) : GameDateTime._E001());
		if (dateTime2.Year > dateTime.Year)
		{
			if (_E007 != null)
			{
				_E007();
			}
			if (_E006 != null)
			{
				_E006();
			}
			if (this.m__E005 != null)
			{
				this.m__E005();
			}
			if (this.m__E004 != null)
			{
				this.m__E004();
			}
			if (this.m__E003 != null)
			{
				this.m__E003();
			}
		}
		else if (dateTime2.Month > dateTime.Month)
		{
			if (_E006 != null)
			{
				_E006();
			}
			if (this.m__E005 != null)
			{
				this.m__E005();
			}
			if (this.m__E004 != null)
			{
				this.m__E004();
			}
			if (this.m__E003 != null)
			{
				this.m__E003();
			}
		}
		else if (dateTime2.Day > dateTime.Day)
		{
			if (this.m__E005 != null)
			{
				this.m__E005();
			}
			if (this.m__E004 != null)
			{
				this.m__E004();
			}
			if (this.m__E003 != null)
			{
				this.m__E003();
			}
		}
		else if (dateTime2.Hour > dateTime.Hour)
		{
			if (this.m__E004 != null)
			{
				this.m__E004();
			}
			if (this.m__E003 != null)
			{
				this.m__E003();
			}
		}
		else if (dateTime2.Minute > dateTime.Minute && this.m__E003 != null)
		{
			this.m__E003();
		}
		this.m__E000.Cycle.DateTime = dateTime2;
	}

	public void _E003(float _E000, bool _E001 = true)
	{
		_E002(_E000 / 3600f);
	}

	private void _E004(Keyframe[] _E000)
	{
		for (int i = 0; i < _E000.Length; i++)
		{
			Keyframe keyframe = _E000[i];
			if (i > 0)
			{
				Keyframe keyframe2 = _E000[i - 1];
				keyframe.inTangent = (keyframe.value - keyframe2.value) / (keyframe.time - keyframe2.time);
			}
			if (i < _E000.Length - 1)
			{
				Keyframe keyframe3 = _E000[i + 1];
				keyframe.outTangent = (keyframe3.value - keyframe.value) / (keyframe3.time - keyframe.time);
			}
			_E000[i] = keyframe;
		}
	}

	private void _E005(AnimationCurve _E000, out AnimationCurve _E001, out AnimationCurve _E002)
	{
		Keyframe[] array = new Keyframe[25];
		Keyframe[] array2 = new Keyframe[25];
		float num = -0.01f;
		for (int i = 0; i < 25; i++)
		{
			num = Mathf.Max(num + 0.01f, _E000.Evaluate(i));
			ref Keyframe reference = ref array[i];
			reference = new Keyframe(i, num);
			ref Keyframe reference2 = ref array2[i];
			reference2 = new Keyframe(num, i);
		}
		_E004(array);
		_E004(array2);
		_E001 = new AnimationCurve(array);
		_E002 = new AnimationCurve(array2);
	}

	protected void Awake()
	{
		this.m__E000 = GetComponent<TOD_Sky>();
		if (UseDeviceDate)
		{
			this.m__E000.Cycle.Year = DateTime.Now.Year;
			this.m__E000.Cycle.Month = DateTime.Now.Month;
			this.m__E000.Cycle.Day = DateTime.Now.Day;
		}
		if (UseDeviceTime)
		{
			this.m__E000.Cycle.Hour = (float)DateTime.Now.TimeOfDay.TotalHours;
		}
		_E000();
	}

	protected void FixedUpdate()
	{
		float num = 1440f / DayLengthInMinutes;
		_E003(Time.deltaTime * num);
	}
}
