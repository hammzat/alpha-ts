using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class BotZone : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _E0E0
	{
		internal Vector3 _E000;

		internal Door _E000(Door _E000, Door _E001)
		{
			if ((_E000.transform.position - this._E000).magnitude > (_E001.transform.position - this._E000).magnitude)
			{
				return _E001;
			}
			return _E000;
		}
	}

	public const float MIN_BORN_CHECK_TIME = 2f;

	public const float MAX_BORN_CHECK_TIME = 60f;

	public int PoolSize = 10;

	public int Id;

	public bool ShowRaycastPoint;

	public bool ShowWallRay;

	public bool DoDownToEarthPoints;

	public bool DrawLinks;

	public CustomNavigationPoint[] Groups;

	public Transform[] PatrolPoints;

	public NavMeshLink[] Links;

	public List<PlayerSpawnPoint> BornPositions;

	private float m__E000 = 60f;

	private Stack<CustomNavigationPoint[]> m__E001 = new Stack<CustomNavigationPoint[]>();

	private Door[] m__E002;

	[CompilerGenerated]
	private Bounds m__E003;

	[CompilerGenerated]
	private static Func<PlayerSpawnPoint, float> m__E004;

	public Bounds Bounds
	{
		[CompilerGenerated]
		get
		{
			return this.m__E003;
		}
		[CompilerGenerated]
		set
		{
			this.m__E003 = value;
		}
	}

	public void Start()
	{
		CustomNavigationPoint[] groups = Groups;
		foreach (CustomNavigationPoint customNavigationPoint in groups)
		{
			CoverPoint[] covPoints = customNavigationPoint.CovPoints;
			foreach (CoverPoint coverPoint in covPoints)
			{
				coverPoint.Parent = customNavigationPoint;
			}
			CoverPoint[] sidePoints = customNavigationPoint.SidePoints;
			foreach (CoverPoint coverPoint2 in sidePoints)
			{
				coverPoint2.Parent = customNavigationPoint;
			}
		}
		this.m__E002 = UnityEngine.Object.FindObjectsOfType<Door>();
		Links = UnityEngine.Object.FindObjectsOfType<NavMeshLink>();
		if (Links == null)
		{
			return;
		}
		NavMeshLink[] links = Links;
		foreach (NavMeshLink navMeshLink in links)
		{
			Vector3 position = navMeshLink.transform.position;
			Door door = this.m__E002.Aggregate((Door _E000, Door _E001) => ((_E000.transform.position - position).magnitude > (_E001.transform.position - position).magnitude) ? _E001 : _E000);
			if ((navMeshLink.transform.position - door.transform.position).magnitude > 1f)
			{
				_E1E1._E000(_E914._E000(25682), door);
			}
			navMeshLink.Door = door;
		}
		if (BornPositions.Count > 0)
		{
			this.m__E000 = Mathf.Clamp(BornPositions.Sum((PlayerSpawnPoint _E000) => _E000.DelayToCanSpawnSec) / (float)BornPositions.Count, 2f, 60f);
		}
		StartCoroutine(_E003());
	}

	public bool _E000()
	{
		return BornPositions.Count > 0 && Groups.Length > 0 && PatrolPoints.Length > 0;
	}

	public float _E001()
	{
		return this.m__E000;
	}

	public CustomNavigationPoint[] _E002()
	{
		return (this.m__E001.Count <= 0) ? _E004() : this.m__E001.Pop();
	}

	private IEnumerator _E003()
	{
		CustomNavigationPoint[] array = new CustomNavigationPoint[Groups.Length];
		int num = array.Length;
		int num2 = 0;
		for (int i = 0; i < num; i++)
		{
			array[i] = new CustomNavigationPoint(Groups[i]);
			if (i % 40 == 0)
			{
				yield return null;
			}
			if (i == num - 1)
			{
				this.m__E001.Push(array);
				int num3;
				num2 = (num3 = num2 + 1);
				if (num3 > PoolSize)
				{
					break;
				}
				array = new CustomNavigationPoint[Groups.Length];
				i = -1;
			}
		}
	}

	private CustomNavigationPoint[] _E004()
	{
		CustomNavigationPoint[] array = new CustomNavigationPoint[Groups.Length];
		int num = array.Length;
		for (int i = 0; i < num; i++)
		{
			array[i] = new CustomNavigationPoint(Groups[i]);
		}
		return array;
	}

	public List<PlayerSpawnPoint> _E005(_E207 _E000, int _E001)
	{
		List<PlayerSpawnPoint> list = new List<PlayerSpawnPoint>();
		DateTime now = DateTime.Now;
		foreach (PlayerSpawnPoint item in BornPositions._E007())
		{
			bool flag = false;
			if (_E000.AllPlayers != null)
			{
				foreach (Player allPlayer in _E000.AllPlayers)
				{
					if (!item._E000(now, allPlayer.Position))
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				list.Add(item);
				item._E001(now);
				if (list.Count >= _E001)
				{
					break;
				}
			}
		}
		return list;
	}

	[CompilerGenerated]
	private static float _E006(PlayerSpawnPoint _E000)
	{
		return _E000.DelayToCanSpawnSec;
	}
}
