using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

public class PathFinderManager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _E10F
	{
		internal Dictionary<string, CustomNavigationPoint> _E000;

		internal CustomNavigationPoint _E001;

		internal CustomNavigationPoint _E002;

		internal Action<CustomPath> _E003;

		internal BotOwner _E004;

		internal Vector3[] _E005;

		internal float _E006;

		internal void _E000()
		{
			_E005(this._E000, _E001, _E002, _E003, _E004, _E005, _E006);
		}
	}

	[CompilerGenerated]
	private sealed class _E110
	{
		internal PathFinder _E000;

		internal void _E000(_E111 _E000)
		{
			_E001(_E000);
			PathFinderManager.m__E002.Remove(_E000);
			_E000.Calculating = false;
			this._E000.Busy = false;
		}
	}

	private const int m__E000 = 2;

	private static readonly List<_E111> m__E001;

	private static readonly List<_E111> m__E002;

	private static List<PathFinder> m__E003;

	[CompilerGenerated]
	private static Func<PathFinder, bool> m__E004;

	private PathFinderManager()
	{
	}

	static PathFinderManager()
	{
		PathFinderManager.m__E001 = new List<_E111>(10);
		PathFinderManager.m__E002 = new List<_E111>(10);
	}

	public static void _E000()
	{
		new GameObject(_E914._E000(31252)).AddComponent<PathFinderManager>();
		PathFinderManager.m__E003 = new List<PathFinder>(2);
		for (int i = 0; i < 2; i++)
		{
			GameObject gameObject = new GameObject();
			PathFinder item = gameObject.AddComponent<PathFinder>();
			PathFinderManager.m__E003.Add(item);
		}
		for (int j = 0; j < 10; j++)
		{
			_E001(new _E111());
		}
	}

	private static void _E001(_E111 _E000)
	{
		_E000.Owner = null;
		PathFinderManager.m__E001.Add(_E000);
	}

	public static void _E002(BotOwner _E000)
	{
		for (int i = 0; i < PathFinderManager.m__E002.Count; i++)
		{
			_E111 obj = PathFinderManager.m__E002[i];
			if (!(obj.Owner != _E000))
			{
				if (obj.Calculating)
				{
					obj.Break = true;
					continue;
				}
				_E001(obj);
				PathFinderManager.m__E002.Remove(obj);
				i--;
			}
		}
	}

	public static void _E003(Dictionary<string, CustomNavigationPoint> _E000, CustomNavigationPoint _E001, CustomNavigationPoint _E002, Action<CustomPath> _E003, BotOwner _E004, Vector3[] _E005 = null, float _E006 = 1.2f)
	{
		if (!PathFinderManager._E004(_E000, _E001, _E002))
		{
			_E003(new CustomPath
			{
				Status = EPathStatus.Invalid
			});
		}
		else
		{
			PathFinderManager._E006(_E004, delegate
			{
				PathFinderManager._E005(_E000, _E001, _E002, _E003, _E004, _E005, _E006);
			});
		}
	}

	private static bool _E004(Dictionary<string, CustomNavigationPoint> _E000, CustomNavigationPoint _E001, CustomNavigationPoint _E002)
	{
		if (_E000 == null)
		{
			_E1E1._E000(_E914._E000(31240));
			return false;
		}
		if (_E001 == null)
		{
			_E1E1._E000(_E914._E000(31485));
			return false;
		}
		if (_E002 == null)
		{
			_E1E1._E000(_E914._E000(31443));
			return false;
		}
		return true;
	}

	private static void _E005(Dictionary<string, CustomNavigationPoint> _E000, CustomNavigationPoint _E001, CustomNavigationPoint _E002, Action<CustomPath> _E003, BotOwner _E004, Vector3[] _E005 = null, float _E006 = 1.2f)
	{
		if (PathFinderManager.m__E001.Count > 0)
		{
			_E111 obj = PathFinderManager.m__E001[0];
			PathFinderManager.m__E001.RemoveAt(0);
			obj.ZoneGroupsDict = _E000;
			obj.InitGroup = _E001;
			obj.DestGroup = _E002;
			obj.EnemiesPositions = _E005;
			obj.Callback = _E003;
			obj.Step = _E006;
			obj.Owner = _E004;
			obj.Break = false;
			obj.Calculating = false;
			PathFinderManager.m__E002.Add(obj);
		}
		else
		{
			PathFinderManager.m__E002.Add(new _E111
			{
				ZoneGroupsDict = _E000,
				InitGroup = _E001,
				DestGroup = _E002,
				EnemiesPositions = _E005,
				Callback = _E003,
				Step = _E006,
				Owner = _E004
			});
		}
	}

	private static void _E006(BotOwner _E000, Action _E001)
	{
		for (int i = 0; i < PathFinderManager.m__E002.Count; i++)
		{
			_E111 obj = PathFinderManager.m__E002[i];
			if (!(obj.Owner != _E000))
			{
				if (obj.Calculating)
				{
					obj.Break = true;
					continue;
				}
				PathFinderManager._E001(obj);
				PathFinderManager.m__E002.Remove(obj);
				i--;
			}
		}
		_E001();
	}

	private void Update()
	{
		for (int i = 0; i < PathFinderManager.m__E002.Count; i++)
		{
			_E111 obj = PathFinderManager.m__E002[i];
			if (!obj.Calculating)
			{
				_E007(obj);
			}
		}
	}

	private static void _E007(_E111 _E000)
	{
		PathFinder pathFinder = PathFinderManager.m__E003.FirstOrDefault((PathFinder pathFinder2) => !pathFinder2.Busy);
		if (!(pathFinder == null))
		{
			pathFinder.Busy = true;
			_E000.Calculating = true;
			pathFinder._E000(_E000, delegate(_E111 obj)
			{
				_E001(obj);
				PathFinderManager.m__E002.Remove(obj);
				obj.Calculating = false;
				pathFinder.Busy = false;
			});
		}
	}

	[CompilerGenerated]
	private static bool _E008(PathFinder _E000)
	{
		return !_E000.Busy;
	}
}
