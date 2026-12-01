using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

public class TestPathFinder : MonoBehaviour
{
	public GameObject Player;

	public GameObject DestinationGO;

	public GameObject[] Enemy;

	public BotZone BotZone;

	public int MaxDepth;

	public float ToEnemyDistPenalty;

	public float VisiblePenaltyPerRaycast;

	[Range(0.3f, 4f)]
	public float RaycastStep;

	public bool ShowPath;

	public LayerMask Mask;

	public float RequestFrequency;

	private CustomNavigationPoint[] m__E000;

	private Dictionary<string, CustomNavigationPoint> m__E001 = new Dictionary<string, CustomNavigationPoint>();

	private Dictionary<string, CustomNavigationPoint> m__E002 = new Dictionary<string, CustomNavigationPoint>();

	private CustomNavigationPoint m__E003;

	private CustomNavigationPoint _E004;

	private CustomNavigationPoint _E005;

	private Vector3[] _E006 = new Vector3[3]
	{
		Vector3.zero,
		Vector3.up,
		Vector3.down
	};

	private int _E007;

	private readonly CustomPath _E008 = new CustomPath();

	private BotOwner[] _E009;

	[CompilerGenerated]
	private CustomPath _E00A;

	[CompilerGenerated]
	private static Func<CustomNavigationPoint, string> _E00B;

	[CompilerGenerated]
	private static Action<CustomPath> _E00C;

	public CustomPath Path
	{
		[CompilerGenerated]
		get
		{
			return _E00A;
		}
		[CompilerGenerated]
		private set
		{
			_E00A = value;
		}
	}

	public void Start()
	{
		UnityEngine.Random.seed = DateTime.Now.Second;
		InvokeRepeating(_E914._E000(31399), RequestFrequency * UnityEngine.Random.Range(3f, 10f), RequestFrequency * UnityEngine.Random.Range(3f, 10f));
		_E009 = new BotOwner[10];
		for (int i = 0; i < _E009.Length; i++)
		{
			GameObject gameObject = new GameObject(_E914._E000(31402) + i);
			BotOwner botOwner = gameObject.AddComponent<BotOwner>();
			_E009[i] = botOwner;
		}
	}

	public void _E000()
	{
		if (!(BotZone == null) && Enemy != null && !(DestinationGO == null))
		{
			this.m__E000 = BotZone.Groups;
			this.m__E001.Clear();
			this.m__E002.Clear();
			_E008.Corners.Clear();
			this.m__E003 = (_E004 = _E001(Player));
			this.m__E002.Add(_E004.Id, _E004);
			_E005 = _E001(DestinationGO);
			_E006 = new Vector3[1] { Enemy.First().transform.position };
			_E007++;
			PathFinderManager._E003(this.m__E000.ToDictionary((CustomNavigationPoint _E000) => _E000.Id), this.m__E003, _E005, delegate
			{
			}, _E009[_E007 % _E009.Length], _E006);
		}
	}

	private CustomNavigationPoint _E001(GameObject _E000)
	{
		float num = 1000f;
		CustomNavigationPoint result = this.m__E000[0];
		CustomNavigationPoint[] array = this.m__E000;
		foreach (CustomNavigationPoint customNavigationPoint in array)
		{
			float magnitude = (customNavigationPoint.Position - _E000.transform.position).magnitude;
			if (magnitude < num)
			{
				num = magnitude;
				result = customNavigationPoint;
			}
		}
		return result;
	}

	[CompilerGenerated]
	private static string _E002(CustomNavigationPoint _E000)
	{
		return _E000.Id;
	}

	[CompilerGenerated]
	private static void _E003(CustomPath _E000)
	{
	}
}
