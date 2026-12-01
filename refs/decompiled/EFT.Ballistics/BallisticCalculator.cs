using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.Ballistics;

public class BallisticCalculator : MonoBehaviour
{
	private struct _E1C3(float _E000, _E4DD _E001)
	{
		public readonly float SimulationTime = _E000;

		public readonly _E4DD Shot = _E001;
	}

	private const int m__E000 = 512;

	private int m__E001;

	private BallisticCollider m__E002;

	public List<_E4DD> Shots = new List<_E4DD>(64);

	private readonly Queue<_E1C3> m__E003 = new Queue<_E1C3>();

	private _E8E0 m__E004;

	private Player m__E005;

	private Item m__E006;

	[CompilerGenerated]
	private _E1C7 m__E007;

	[CompilerGenerated]
	private static Predicate<_E4DD> m__E008;

	public _E1C7 Randoms
	{
		[CompilerGenerated]
		get
		{
			return this.m__E007;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E007 = value;
		}
	}

	public BallisticCollider DefaultHitBody
	{
		get
		{
			if (null == this.m__E002)
			{
				GameObject gameObject = _E049<_E024>.Instance._E000<GameObject>(_E914._E000(28848));
				gameObject.transform.position = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
				this.m__E002 = gameObject.GetComponent<BallisticCollider>();
			}
			return this.m__E002;
		}
	}

	public static BallisticCalculator _E000(GameObject _E000, int _E001, _E8E0 _E002, Player _E003, Item _E004)
	{
		BallisticCalculator ballisticCalculator = _E000.AddComponent<BallisticCalculator>();
		ballisticCalculator.Randoms = new _E1C7(512, _E001);
		ballisticCalculator.m__E004 = _E002;
		ballisticCalculator.m__E005 = _E003;
		ballisticCalculator.m__E006 = _E004;
		return ballisticCalculator;
	}

	public _E4DD _E001(_E260 _E000, Vector3 _E001, Vector3 _E002)
	{
		return this._E002(_E000, _E001, _E002, this.m__E001++);
	}

	public _E4DD _E002(_E260 _E000, Vector3 _E001, Vector3 _E002, int _E003)
	{
		_E4DD result = new _E4DD(_E000, 0, UnityEngine.Random.Range(0, 512), _E001, _E002, _E000.InitialSpeed, _E000.Damage, _E000.PenetrationPower, _E000.PenetrationChance, _E000.RicochetChance, _E000.FragmentationChance, _E000.MinFragmentsCount, _E000.MaxFragmentsCount, DefaultHitBody, Randoms, _E000.BallisticCoeficient, this.m__E005, this.m__E006, _E003);
		if (this.m__E005 != null)
		{
			this.m__E005.StatisticsManager._E21E(this.m__E006, _E003);
		}
		return result;
	}

	public _E4DD[] _E003(_E260 _E000, Vector3 _E001, Vector3 _E002)
	{
		int projectileCount = _E000.ProjectileCount;
		int num = this.m__E001++;
		_E4DD[] array = new _E4DD[projectileCount];
		for (int i = 0; i < projectileCount; i++)
		{
			array[i] = this._E002(_E000, _E001, (_E002 + 0.01f * Randoms._E089(UnityEngine.Random.Range(0, 512))).normalized, num);
		}
		return array;
	}

	public void _E004(float _E000)
	{
		_E005(_E000);
	}

	private void _E005(float _E000)
	{
		if (Shots == null || Shots.Count == 0)
		{
			return;
		}
		Shots.RemoveAll((_E4DD obj3) => obj3.IsShotFinished);
		for (int num = 0; num < Shots.Count; num++)
		{
			this.m__E003.Enqueue(new _E1C3(_E000, Shots[num]));
		}
		while (this.m__E003.Count > 0)
		{
			_E1C3 obj = this.m__E003.Dequeue();
			_E4DD shot = obj.Shot;
			float simulationTime = obj.SimulationTime;
			shot._E000(simulationTime);
			if (shot.HasAchievedTarget)
			{
				this.m__E004(shot);
				for (int num2 = 0; num2 < shot.Fragments.Length; num2++)
				{
					_E4DD obj2 = shot.Fragments[num2];
					this.m__E003.Enqueue(new _E1C3(shot.TimeLeftSinceFrameStart, obj2));
				}
			}
			else if (!Shots.Contains(shot))
			{
				Shots.Add(shot);
			}
		}
	}

	public void _E006(_E4DD _E000)
	{
		Shots.Add(_E000);
	}

	public void _E007(_E4DD _E000, float _E001, float _E002)
	{
	}

	[CompilerGenerated]
	private static bool _E008(_E4DD _E000)
	{
		return _E000.IsShotFinished;
	}
}
