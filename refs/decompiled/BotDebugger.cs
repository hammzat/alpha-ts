using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

public class BotDebugger : MonoBehaviour
{
	public class _E0D0
	{
		public bool IsAlive;

		public int MaxBulletCount;

		public int BulletCount;

		public bool DamageHaved;

		public int DetectedEnemyCount;

		public bool EnemySeen;

		public int VisibleEnemiesParts;

		public int CanShotedEnemiesParts;

		public bool HasPath;

		public bool Pause;

		public string CurrentAction;

		public Queue<string> NodeTiked = new Queue<string>();

		public List<Corner> CurrentCustomPath;

		public _E0DC._E0DD CurrentNavmeshPath;
	}

	public bool BotVisibility;

	private List<BotOwner> m__E000 = new List<BotOwner>(10);

	private bool m__E001;

	private BotOwner m__E002;

	private static Camera m__E003;

	private static BotDebugger m__E004;

	private int _E005;

	[CompilerGenerated]
	private static Func<BotOwner, string> _E006;

	public static BotDebugger Instance
	{
		get
		{
			if (BotDebugger.m__E004 != null)
			{
				return BotDebugger.m__E004;
			}
			BotDebugger.m__E004 = new GameObject(_E914._E000(26448)).AddComponent<BotDebugger>();
			return BotDebugger.m__E004;
		}
	}

	protected BotDebugger()
	{
	}

	public void _E000(BotOwner _E000)
	{
		this.m__E000.Add(_E000);
	}

	public void _E001(bool _E000)
	{
		this.m__E001 = _E000;
	}

	private void OnGUI()
	{
		if (this.m__E001)
		{
			_E002();
		}
		else
		{
			if (!BotDebugger.m__E004.BotVisibility)
			{
				return;
			}
			foreach (BotOwner item in this.m__E000)
			{
				Vector3 vector = BotDebugger.m__E003.WorldToScreenPoint(item.Transform.position);
				if (!(vector.z < 0f))
				{
					GUI.Label(new Rect(vector.x, (float)BotDebugger.m__E003.pixelHeight - vector.y, 700f, 200f), (item.transform.position - BotDebugger.m__E003.transform.position).magnitude.ToString(_E914._E000(26719)) + _E914._E000(24357) + item.name);
				}
			}
		}
	}

	private void Update()
	{
		if (BotDebugger.m__E003 == null)
		{
			BotDebugger.m__E003 = Camera.main;
		}
	}

	private void _E002()
	{
		if (this.m__E000.Count != 0)
		{
			string[] texts = this.m__E000.Select((BotOwner _E000) => _E000.name).ToArray();
			_E005 = GUILayout.SelectionGrid(_E005, texts, 1, GUILayout.ExpandWidth(expand: true));
			this.m__E002 = this.m__E000[_E005];
			_E0D0 botDebugState = this.m__E002.BotDebugState;
			GUILayout.Label(_E914._E000(26435) + botDebugState.IsAlive);
			if (botDebugState.IsAlive)
			{
				GUILayout.Space(10f);
				GUILayout.Label(_E914._E000(26441) + botDebugState.BulletCount);
				GUILayout.Space(10f);
				GUILayout.Label(_E914._E000(26420) + botDebugState.MaxBulletCount);
				GUILayout.Space(10f);
				GUILayout.Label(_E914._E000(26404) + botDebugState.DetectedEnemyCount);
				GUILayout.Space(10f);
				GUILayout.Label(_E914._E000(26392) + botDebugState.DamageHaved);
				GUILayout.Space(10f);
				GUILayout.Label(_E914._E000(26379) + botDebugState.VisibleEnemiesParts);
				GUILayout.Space(10f);
				GUILayout.Label(_E914._E000(26620) + botDebugState.CanShotedEnemiesParts);
				GUILayout.Space(10f);
				GUILayout.Label(_E914._E000(26586) + botDebugState.HasPath);
				GUILayout.Space(10f);
				GUILayout.Label(_E914._E000(26560) + botDebugState.Pause);
				GUILayout.Space(10f);
				GUILayout.Label(_E914._E000(26572) + botDebugState.CurrentAction);
			}
		}
	}

	private void _E003(Vector3[] _E000)
	{
	}

	[CompilerGenerated]
	private static string _E004(BotOwner _E000)
	{
		return _E000.name;
	}
}
