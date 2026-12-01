using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT;

[Serializable]
public class Profile
{
	public class _E513
	{
		public string Nickname;

		public EPlayerSide Side;

		public int RegistrationDate;

		private int m__E000;

		private Action<int, int> m__E001;

		private Action<int, int> _E002;

		public int Experience
		{
			get
			{
				return this.m__E000;
			}
			set
			{
				if (this.m__E000 != value)
				{
					int num = this.m__E000;
					int level = Level;
					this.m__E000 = value;
					int level2 = Level;
					if (this.m__E001 != null)
					{
						this.m__E001(this.m__E000, this.m__E000 - num);
					}
					if (level != level2 && _E002 != null)
					{
						_E002(level2, level2 - level);
					}
				}
			}
		}

		public int Level
		{
			get
			{
				return _E000(Experience);
			}
			set
			{
			}
		}

		public event Action<int, int> _E000
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.m__E001 = (Action<int, int>)Delegate.Combine(this.m__E001, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.m__E001 = (Action<int, int>)Delegate.Remove(this.m__E001, value);
			}
		}

		public event Action<int, int> _E001
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				_E002 = (Action<int, int>)Delegate.Combine(_E002, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				_E002 = (Action<int, int>)Delegate.Remove(_E002, value);
			}
		}

		public static int _E000(int _E000)
		{
			List<_E136._E137._E13B._E13C> table = _E049<_E136>.Instance.experience.levels.table;
			int num = 0;
			for (int i = 0; i < table.Count; i++)
			{
				num += table[i].value;
				if (_E000 < num)
				{
					return i;
				}
			}
			return table.Count;
		}

		public static int _E001(int _E000)
		{
			List<_E136._E137._E13B._E13C> table = _E049<_E136>.Instance.experience.levels.table;
			int num = 0;
			for (int i = 0; i < table.Count; i++)
			{
				num += table[i].value;
				if (i == _E000 - 1)
				{
					break;
				}
			}
			return num;
		}
	}

	public class _E514
	{
		public class _E515
		{
			public string Caption;

			public object Value;

			public StatType Type;
		}

		public enum SurvivorClass
		{
			Unknown,
			Neutralizer,
			Marauder,
			Paramedic,
			Survivor
		}

		public enum StatType
		{
			Date,
			DateTime,
			Experience,
			Litres,
			Number,
			BodyPart,
			Health,
			SurvivorClass
		}

		public _E535 SessionCounters = new _E535();

		public _E535 OverallCounters = new _E535();

		public float SessionExperienceMult;

		public int TotalSessionExperience;

		public int LastSessionDate;
	}

	[CompilerGenerated]
	private sealed class _E516
	{
		internal KeyValuePair<string, Standing> _E000;

		internal Profile _E001;

		internal void _E000(float _E000, float _E001)
		{
			if (this._E001.OnTraderStandingChanged != null)
			{
				this._E001.OnTraderStandingChanged(this._E000.Key, _E000, _E001);
			}
		}

		internal void _E001(int _E000, int _E001)
		{
			if (this._E001.OnTraderLoyaltyChanged != null)
			{
				this._E001.OnTraderLoyaltyChanged(this._E000.Key, _E000, _E001);
			}
		}
	}

	[_E065("_id")]
	public string Id = string.Empty;

	[_E065("aid")]
	public string AccountId = string.Empty;

	public int int_id;

	public _E513 Info;

	public _E512 Customization;

	public List<string> Encyclopedia;

	public _E48D Health;

	public _E326 Inventory;

	public _E51A Skills;

	public _E3FF Notes = new _E3FF();

	public _E547 Quests = new _E547();

	public _E542 ConditionCounters = new _E542();

	public Dictionary<string, _E53D> BackendCounters = new Dictionary<string, _E53D>();

	private Dictionary<string, Standing> _traderStandings = new Dictionary<string, Standing>();

	public _E514 Stats = new _E514();

	private Action<string, float, float> OnTraderStandingChanged;

	private Action<string, int, int> OnTraderLoyaltyChanged;

	public Dictionary<string, Standing> TraderStandings
	{
		get
		{
			return _traderStandings;
		}
		set
		{
			_traderStandings = value;
			foreach (KeyValuePair<string, Standing> traderStanding in _traderStandings)
			{
				KeyValuePair<string, Standing> keyValuePair = traderStanding;
				traderStanding.Value._E000 += delegate(float _E000, float _E001)
				{
					if (OnTraderStandingChanged != null)
					{
						OnTraderStandingChanged(keyValuePair.Key, _E000, _E001);
					}
				};
				traderStanding.Value._E001 += delegate(int _E000, int _E001)
				{
					if (OnTraderLoyaltyChanged != null)
					{
						OnTraderLoyaltyChanged(keyValuePair.Key, _E000, _E001);
					}
				};
			}
		}
	}

	public event Action<string, float, float> _E000
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			OnTraderStandingChanged = (Action<string, float, float>)Delegate.Combine(OnTraderStandingChanged, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			OnTraderStandingChanged = (Action<string, float, float>)Delegate.Remove(OnTraderStandingChanged, value);
		}
	}

	public event Action<string, int, int> _E001
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			OnTraderLoyaltyChanged = (Action<string, int, int>)Delegate.Combine(OnTraderLoyaltyChanged, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			OnTraderLoyaltyChanged = (Action<string, int, int>)Delegate.Remove(OnTraderLoyaltyChanged, value);
		}
	}

	public float _E000(string _E000)
	{
		if (TraderStandings.ContainsKey(_E000))
		{
			return TraderStandings[_E000].standing;
		}
		Debug.LogError(_E914._E000(60125) + _E000);
		return -1f;
	}

	public int _E001(string _E000)
	{
		if (TraderStandings.ContainsKey(_E000))
		{
			return TraderStandings[_E000].level;
		}
		Debug.LogError(_E914._E000(60094) + _E000);
		return -1;
	}

	public _E53D _E002(string _E000)
	{
		if (!BackendCounters.ContainsKey(_E000))
		{
			BackendCounters[_E000] = new _E53D();
		}
		return BackendCounters[_E000];
	}

	public _E514.SurvivorClass _E003()
	{
		if (Info.Level >= 20)
		{
			_E514.SurvivorClass result = _E514.SurvivorClass.Unknown;
			long num = 0L;
			long num2 = Stats.OverallCounters._E001(_E534.ExpKill);
			if (num2 > num)
			{
				num = num2;
				result = _E514.SurvivorClass.Neutralizer;
			}
			long num3 = Stats.OverallCounters._E001(_E534.ExpLooting);
			if (num3 > num)
			{
				num = num3;
				result = _E514.SurvivorClass.Marauder;
			}
			long num4 = Stats.OverallCounters._E001(_E534.ExpHeal);
			if (num4 > num)
			{
				num = num4;
				result = _E514.SurvivorClass.Paramedic;
			}
			long num5 = Stats.OverallCounters._E001(_E534.ExpExitStatus);
			if (num5 > num)
			{
				num = num5;
				result = _E514.SurvivorClass.Survivor;
			}
			return result;
		}
		return _E514.SurvivorClass.Unknown;
	}

	public void _E004()
	{
		IEnumerable<_E2D3> enumerable = Inventory._E002().OfType<_E2D3>();
		if (string.IsNullOrEmpty(Id))
		{
			Id = Guid.NewGuid().ToString();
		}
		foreach (_E2D3 item in enumerable)
		{
			item._E002(Id);
		}
	}

	public IEnumerable<string> _E005()
	{
		IEnumerable<ResourceKey> first = Customization.Select((KeyValuePair<EBodyModelPart, ResourceKey> _E000) => _E000.Value);
		IEnumerable<ResourceKey> second = Inventory._E002().SelectMany((Item _E000) => _E000.Template.AllResources);
		return (from _E000 in first.Concat(second)
			select _E000.path).Concat(new string[1] { _E914._E000(2670) });
	}

	[CompilerGenerated]
	private static ResourceKey _E006(KeyValuePair<EBodyModelPart, ResourceKey> _E000)
	{
		return _E000.Value;
	}

	[CompilerGenerated]
	private static IEnumerable<ResourceKey> _E007(Item _E000)
	{
		return _E000.Template.AllResources;
	}

	[CompilerGenerated]
	private static string _E008(ResourceKey _E000)
	{
		return _E000.path;
	}
}
