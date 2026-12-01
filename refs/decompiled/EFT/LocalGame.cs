using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.UGUI;
using UnityEngine;

namespace EFT;

internal sealed class LocalGame : AbstractGame, _E1F1, _E207, EndByExitTrigerScenario._E216, EndByExitTrigerScenario._E217, EndByTimerScenario._E218
{
	[CompilerGenerated]
	private sealed class _E6E7 : IEnumerator, IDisposable, IEnumerator<object>
	{
		internal _E18C._E18D _E000;

		internal IEnumerable<string> _E001;

		internal _E8D5 _E002;

		internal int _E003;

		internal object _E004;

		internal _E18C._E18D _E005;

		internal _E8D5 _E006;

		internal LocalGame _E007;

		private static Func<_E17E, string> _E008;

		private static Func<string, bool> _E009;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return _E004;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _E004;
			}
		}

		public bool MoveNext()
		{
			uint num = (uint)_E003;
			_E003 = -1;
			switch (num)
			{
			case 0u:
				this._E001 = this._E000.Loot.Select(_E000).Where(_E001);
				_E007.m__E00E = _E049<_E024>.Instance._E005(this._E001);
				_E004 = _E027._E008(_E007.m__E00E);
				_E003 = 1;
				return true;
			case 1u:
				_E049<GameWorld>.Instance._E00A(this._E000.Loot);
				_E002();
				_E003 = -1;
				break;
			}
			return false;
		}

		[DebuggerHidden]
		public void Dispose()
		{
			_E003 = -1;
		}

		[DebuggerHidden]
		public void Reset()
		{
			throw new NotSupportedException();
		}

		private static string _E000(_E17E _E000)
		{
			return _E000.Item.Prefab.path;
		}

		private static bool _E001(string _E000)
		{
			return !string.IsNullOrEmpty(_E000);
		}
	}

	[CompilerGenerated]
	private sealed class _E6E8
	{
		internal _E228 _E000;

		internal CommonUI _E001;

		internal PreloaderUI _E002;

		internal GameUI _E003;

		internal GamePlayerOwner _E000(Player _E000)
		{
			return GamePlayerOwner._E000(_E000, this._E000, _E001, _E002, _E003);
		}
	}

	[CompilerGenerated]
	private sealed class _E6E9
	{
		internal _E18C._E18D._E193[] _E000;

		internal _E8D5 _E001;

		internal LocalGame _E002;

		private static Func<CharacterController, _E4EB> _E003;

		internal Player _E000()
		{
			this._E002.m__E004._E004(this._E002.m__E009.Info.Side, null, out var vector, out var quaternion);
			return Player._E060(++this._E002.m__E00C, vector, quaternion, _E914._E000(3604), string.Empty, EPointOfView.FirstPerson, this._E002.m__E009, (CharacterController _E000) => new _E4EA(_E000), _E008: false, _E009: true);
		}

		internal void _E001(string _E000)
		{
			if (string.IsNullOrEmpty(_E000))
			{
				this._E002.m__E001.MatchmakerTimeHasCome.Close();
				this._E002.m__E001.MatchmakerFinalCountdown._E000(this._E002.m__E009.Info.Nickname, DateTime.Now.AddSeconds(3.0));
				this._E002.StartCoroutine(this._E002._E004(3f, this._E000, this._E001));
			}
			else
			{
				UnityEngine.Debug.LogError(_E000);
			}
		}

		private static _E4EB _E002(CharacterController _E000)
		{
			return new _E4EA(_E000);
		}
	}

	[CompilerGenerated]
	private sealed class _E6EA
	{
		internal Action<_E494> _E000;

		internal LocalGame _E001;

		internal void _E000(_E494 _E000)
		{
			_E001.m__E008._E212();
			_E001.m__E008.Player.HealthController._E019 -= this._E000;
			_E001._E008();
		}
	}

	[CompilerGenerated]
	private sealed class _E6EB
	{
		internal ExitStatus _E000;

		internal LocalGame _E001;

		internal void _E000()
		{
			float num = Mathf.Min(_E001.SessionTime, _E001.PastTime);
			_E001.m__E008.Player._E070(this._E000, num, _E001.SessionTime, _E001.m__E00B.Id);
			_E01E._E000(_E001.m__E00E);
			_E001.m__E00E = null;
			_E001.m__E003(new Result<ExitStatus, TimeSpan>(this._E000, DateTime.Now - _E001._E00F));
		}
	}

	private _E219 m__E000;

	private MenuUI m__E001;

	private GameUI m__E002;

	private _E8D7<ExitStatus, TimeSpan> m__E003;

	private _E20D m__E004;

	private EndByExitTrigerScenario m__E005;

	public _E1F4 _botsController;

	private Func<Player> m__E006;

	private Func<Player, GamePlayerOwner> m__E007;

	private GamePlayerOwner m__E008;

	private Profile m__E009;

	private string m__E00A;

	private _E18C._E18D m__E00B;

	private int m__E00C;

	private bool m__E00D = true;

	private _E01F<_E02C>._E020[] m__E00E;

	private DateTime _E00F;

	[CompilerGenerated]
	private static Action _E010;

	[CompilerGenerated]
	private static Func<CharacterController, _E4EB> _E011;

	public _E1F4 BotsController => _botsController;

	public List<Player> AllPlayers
	{
		get
		{
			if (this.m__E008 != null && this.m__E008.Player != null)
			{
				List<Player> list = new List<Player>();
				list.Add(this.m__E008.Player);
				return list;
			}
			return new List<Player>();
		}
	}

	public _E219 GameDateTime => this.m__E000;

	void EndByTimerScenario._E218._E0B7()
	{
		UnityEngine.Debug.Log(_E914._E000(44156));
		_E00B(this.m__E009.Id, ExitStatus.Survived);
	}

	void EndByExitTrigerScenario._E217._E068(string _E000, float _E001)
	{
		UnityEngine.Debug.Log(_E914._E000(44112) + _E000 + _E914._E000(4014) + _E001);
		if (_E000 == this.m__E009.Id)
		{
			this.m__E002.BattleUiPanelExitTrigger._E000(_E001);
		}
	}

	void EndByExitTrigerScenario._E217._E069(string _E000)
	{
		UnityEngine.Debug.Log(_E914._E000(44109) + _E000);
		if (_E000 == this.m__E009.Id)
		{
			this.m__E002.BattleUiPanelExitTrigger.Close();
		}
	}

	void EndByExitTrigerScenario._E216._E0B7(string _E000, ExitStatus _E001)
	{
		_E00B(_E000, _E001);
	}

	internal static LocalGame _E000(_E228 _E000, Profile _E001, _E219 _E002, int _E003, int _E004, bool _E005, MenuUI _E006, CommonUI _E007, PreloaderUI _E008, GameUI _E009, _E18C._E18D _E00A, bool _E00B, _E8D7<ExitStatus, TimeSpan> _E00C)
	{
		_E5B4._E000();
		GameObject gameObject = new GameObject();
		LocalGame localGame = gameObject.AddComponent<LocalGame>();
		localGame.m__E001 = _E006;
		localGame.m__E002 = _E009;
		localGame.m__E003 = _E00C;
		localGame.m__E009 = _E001;
		localGame.m__E00A = _E001.Info.Nickname;
		localGame.m__E00B = _E00A;
		localGame._botsController = new _E1F4(BotsWaveSpawnScenario._E000(localGame.gameObject), _E005);
		if (!_E049<_E209>.Instantiated)
		{
			_E209 obj = new _E209();
			_E049<_E209>._E000(obj);
		}
		localGame.m__E005 = EndByExitTrigerScenario._E000(localGame);
		localGame.m__E000 = _E002;
		localGame._E001(_E00B);
		localGame.m__E007 = (Player player) => GamePlayerOwner._E000(player, _E000, _E007, _E008, _E009);
		_E007.MenuScreen.OwnerOnLeaveGameEvent = localGame._E003;
		return localGame;
	}

	private void _E001(bool _E000)
	{
		if (WeatherController.Instance == null)
		{
			UnityEngine.Debug.LogError(_E914._E000(44069));
			return;
		}
		_E5DC[] array = _E5DE._E001(_E000 ? EWeatherRandomnesType.Random : EWeatherRandomnesType.Precreated);
		System.Random random = new System.Random();
		DateTime dateTime = ((!_E000) ? new DateTime(2016, 4, 30, 7, 20, 0) : new DateTime(2016, 4, 30, random.Next(1, 24), random.Next(1, 59), 0));
		WeatherController.Instance._E000(array, dateTime);
		TOD_Sky.Instance.Components.Time.GameDateTime = this.m__E000;
	}

	internal void _E002(int _E000, bool _E001, EPlayerSide _E002, _E18C._E18D._E193[] _E003, _E8D5 _E004)
	{
		base.SessionTime = _E000;
		base.Status = GameStatus.Running;
		GameSettings.Instance._E000(_E000: false);
		UnityEngine.Random.seed = (int)DateTime.Now.Ticks;
		_E18C._E18D obj = Resources.Load<TextAsset>(this.m__E00B.Id + UnityEngine.Random.Range(1, 6)).text._E001<_E18C._E18D>();
		this.m__E004 = _E20D._E000(obj.SpawnAreas);
		this.m__E006 = delegate
		{
			this.m__E004._E004(this.m__E009.Info.Side, null, out var vector, out var quaternion);
			return Player._E060(++this.m__E00C, vector, quaternion, _E914._E000(3604), string.Empty, EPointOfView.FirstPerson, this.m__E009, (CharacterController characterController) => new _E4EA(characterController), _E008: false, _E009: true);
		};
		this.m__E008 = this.m__E007(this.m__E006());
		PlayerCameraController._E000(this.m__E008.Player);
		StartCoroutine(_E00A(obj, delegate(string text)
		{
			if (string.IsNullOrEmpty(text))
			{
				this.m__E001.MatchmakerTimeHasCome.Close();
				this.m__E001.MatchmakerFinalCountdown._E000(this.m__E009.Info.Nickname, DateTime.Now.AddSeconds(3.0));
				StartCoroutine(this._E004(3f, _E003, _E004));
			}
			else
			{
				UnityEngine.Debug.LogError(text);
			}
		}));
		_E00F = DateTime.Now;
	}

	private void _E003()
	{
		MonoBehaviourSingleton<CommonUI>.Instance.MenuScreen.Close();
		Action action = ReconnectionScreen._E000(this.m__E009, delegate
		{
			MonoBehaviourSingleton<CommonUI>.Instance.MenuScreen._E2B7();
		}, null, delegate
		{
			this.m__E003(new Result<ExitStatus, TimeSpan>(ExitStatus.Left, DateTime.Now - _E00F));
		}, this.m__E00B, MatchMakerSideSelectionScreen.ESideType.Pmc);
		action();
	}

	private IEnumerator _E004(float _E000, _E18C._E18D._E193[] _E001, _E8D5 _E002)
	{
		yield return _botsController._E000(_E001, this, new _E1F6(_E005, this), UnityEngine.Object.FindObjectsOfType<BotZone>());
		yield return new WaitForSeconds(_E000);
		_E006();
		_E002();
	}

	private Player _E005(Profile _E000)
	{
		int num = _E0B6();
		return Player._E060(num, Vector3.zero, Quaternion.identity, _E914._E000(3604), string.Empty, EPointOfView.ThirdPerson, _E000, (CharacterController characterController) => new _E44A(characterController), _E008: true);
	}

	private void _E006()
	{
		base.StartTime = Time.time;
		_E007();
		this.m__E002.TimerPanel._E000(DateTime.Now.AddSeconds(21600.0));
		this.m__E005._E001(this);
		base.Status = GameStatus.Started;
	}

	private void _E007()
	{
		Action<_E494> value = null;
		value = delegate
		{
			this.m__E008._E212();
			this.m__E008.Player.HealthController._E019 -= value;
			_E008();
		};
		this.m__E008.Player.HealthController._E019 += value;
		this.m__E008._E211();
	}

	private void _E008()
	{
		this.m__E002.BattleUiPanelDeath._E000(this.m__E00A, ExitStatus.Killed, DateTime.Now - _E00F);
		_E00B(this.m__E009.Id, ExitStatus.Killed, 5f);
	}

	private IEnumerator _E009()
	{
		yield return new WaitForSeconds(1f);
		Player player = this.m__E006();
		PlayerCameraController._E000(player);
		this.m__E008 = this.m__E007(player);
		_E007();
	}

	private IEnumerator _E00A(_E18C._E18D _E000, _E8D5 _E001)
	{
		this.m__E00E = _E027._E005(((IEnumerable<_E17E>)_E000.Loot).Select((Func<_E17E, string>)(object)_E6E7._E000).Where((Func<string, bool>)(object)_E6E7._E001), _E049<_E024>.Instance, (Func<string, bool>)null);
		yield return _E027._E008(this.m__E00E);
		_E049<GameWorld>.Instance._E00A(_E000.Loot);
		_E001();
	}

	private void _E00B(string _E000, ExitStatus _E001, float _E002 = 0f)
	{
		if (!(_E000 != this.m__E009.Id) && Status != GameStatus.Stopped && Status != GameStatus.Stopping)
		{
			base.Status = GameStatus.Stopped;
			_botsController._E001();
			StaticManager.Instance._E001(_E002, delegate
			{
				float num = Mathf.Min(SessionTime, PastTime);
				this.m__E008.Player._E070(_E001, num, SessionTime, this.m__E00B.Id);
				_E01E._E000(this.m__E00E);
				this.m__E00E = null;
				this.m__E003(new Result<ExitStatus, TimeSpan>(_E001, DateTime.Now - _E00F));
			});
		}
	}

	public int _E0B6()
	{
		this.m__E00C++;
		return this.m__E00C;
	}

	[CompilerGenerated]
	private static void _E00C()
	{
		MonoBehaviourSingleton<CommonUI>.Instance.MenuScreen._E2B7();
	}

	[CompilerGenerated]
	private void _E00D()
	{
		this.m__E003(new Result<ExitStatus, TimeSpan>(ExitStatus.Left, DateTime.Now - _E00F));
	}

	[CompilerGenerated]
	private static _E4EB _E00E(CharacterController _E000)
	{
		return new _E44A(_E000);
	}
}
