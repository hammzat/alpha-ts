using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT;

public class BotsWaveSpawnScenario : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _E201
	{
		internal Func<_E18C._E18D._E193, int, int> _E000;

		internal _E200 _E000(_E18C._E18D._E193 _E000)
		{
			int num = UnityEngine.Random.Range(_E000.time_min, _E000.time_max + 1);
			int stopTime = this._E000(_E000, num);
			return new _E200
			{
				StartTime = num,
				StopTime = stopTime,
				SpawnAreaName = _E000.SpawnPoints,
				BotsCount = UnityEngine.Random.Range(_E000.slots_min, _E000.slots_max + 1),
				Side = _E000.BotSide,
				BotSettings = new _E0DE()
			};
		}
	}

	[CompilerGenerated]
	private sealed class _E202
	{
		internal _E1FA _E000;

		internal BotsWaveSpawnScenario _E001;
	}

	[CompilerGenerated]
	private sealed class _E203
	{
		internal _E200 _E000;

		internal _E143._E144 _E001;

		internal _E202 _E002;

		internal BotsWaveSpawnScenario _E003;

		internal void _E000()
		{
			_E002._E000._E004(this._E000);
			_E003.m__E001.Remove(_E001);
		}
	}

	private _E200[] m__E000;

	private readonly List<_E143._E144> m__E001 = new List<_E143._E144>();

	[CompilerGenerated]
	private static Func<_E18C._E18D._E193, int, int> m__E002;

	[CompilerGenerated]
	private static Func<_E200, int> m__E003;

	internal static BotsWaveSpawnScenario _E000(GameObject _E000)
	{
		return _E000.gameObject.AddComponent<BotsWaveSpawnScenario>();
	}

	public _E200[] _E001(_E18C._E18D._E193[] _E000)
	{
		this.m__E000 = _E002(_E000, (_E18C._E18D._E193 obj, int _E001) => _E001 + obj.time_max + 1);
		return this.m__E000;
	}

	private _E200[] _E002(_E18C._E18D._E193[] _E000, Func<_E18C._E18D._E193, int, int> _E001)
	{
		if (_E000 != null && _E000.Length > 0)
		{
			return (from obj in _E000.Select(delegate(_E18C._E18D._E193 obj)
				{
					int num = UnityEngine.Random.Range(obj.time_min, obj.time_max + 1);
					int stopTime = _E001(obj, num);
					return new _E200
					{
						StartTime = num,
						StopTime = stopTime,
						SpawnAreaName = obj.SpawnPoints,
						BotsCount = UnityEngine.Random.Range(obj.slots_min, obj.slots_max + 1),
						Side = obj.BotSide,
						BotSettings = new _E0DE()
					};
				})
				orderby obj.StartTime
				select obj).ToArray();
		}
		return new _E200[0];
	}

	public void _E003(_E1FA _E000)
	{
		_E200[] array = this.m__E000;
		foreach (_E200 obj in array)
		{
			_E143._E144 obj2 = StaticManager.Instance.TimerManager._E001(TimeSpan.FromSeconds(obj.StartTime));
			this.m__E001.Add(obj2);
			_E200 obj3 = obj;
			obj2._E000 += delegate
			{
				_E000._E004(obj3);
				this.m__E001.Remove(obj2);
			};
		}
	}

	public void _E004()
	{
		foreach (_E143._E144 item in this.m__E001)
		{
			item._E066();
		}
	}

	[CompilerGenerated]
	private static int _E005(_E18C._E18D._E193 _E000, int _E001)
	{
		return _E001 + _E000.time_max + 1;
	}

	[CompilerGenerated]
	private static int _E006(_E200 _E000)
	{
		return _E000.StartTime;
	}
}
