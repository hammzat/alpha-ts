using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.UGUI;
using UnityEngine;
using UnityEngine.Networking;

namespace EFT;

internal sealed class NetworkGame : AbstractGame, _E21A, _E6F2
{
	[CompilerGenerated]
	private sealed class _E6F7
	{
		internal _E5DC[] _E000;

		internal _E6F3 _E001;

		internal byte _E002;

		internal NetworkGame _E003;

		internal void _E000()
		{
			WeatherController instance = WeatherController.Instance;
			if (instance != null)
			{
				TOD_Sky.Instance.Components.Time.GameDateTime = _E003.m__E011;
				if (instance.Debug.Enabled)
				{
					instance.Debug.Enabled = false;
				}
				_E5DC[] array = this._E000;
				foreach (_E5DC obj in array)
				{
					instance._E005(obj);
				}
			}
			else
			{
				Debug.LogError(_E914._E000(34286));
			}
			_E003.m__E015 = Channel._E000(_E003.gameObject, null, _E001.Connection, _E003, _E003._E00D, _E443._E003, (byte)(_E443._E006 + _E002), 1, _E443._E006, _E443._E007);
			_E003.m__E00A.NetworkClient.RegisterHandler(170, _E003._E00B);
			_E003.m__E00A.NetworkClient.RegisterHandler(171, _E003._E00C);
			ClientScene.RegisterSpawnHandler(World._E000, _E003._E003, _E003._E004);
			ClientScene.RegisterSpawnHandler(Player.NetworkTypeId, _E003._E005, _E003._E008);
			_E003.Status = GameStatus.Runned;
			ClientScene.Ready(_E001.Connection);
			Debug.Log(_E914._E000(41868));
		}
	}

	private string m__E000;

	private _E228 m__E001;

	private MenuUI m__E002;

	private CommonUI m__E003;

	private PreloaderUI m__E004;

	private GameUI m__E005;

	private AudioListener m__E006;

	private Action m__E007;

	private _E8D7<ExitStatus, TimeSpan> m__E008;

	private _E18C._E18D m__E009;

	private _E6F3 m__E00A;

	private _E6A0 m__E00B;

	private NetworkInstanceId m__E00C;

	private bool m__E00D;

	private ClientPlayer m__E00E;

	private GamePlayerOwner m__E00F;

	private readonly Dictionary<uint, NetworkPlayer> m__E010 = new Dictionary<uint, NetworkPlayer>();

	private _E219 m__E011;

	private TimeSpan m__E012;

	private float m__E013;

	private ExitStatus? m__E014;

	private Channel m__E015;

	private _E01F<_E02C>._E020[] m__E016;

	[CompilerGenerated]
	private ulong m__E017;

	[CompilerGenerated]
	private static Action _E018;

	public ulong LocalIndex
	{
		[CompilerGenerated]
		get
		{
			return this.m__E017;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E017 = value;
		}
	}

	void _E6F2._E2A2(_E6F3 _E000, bool _E001, NetworkInstanceId _E002, byte _E003, _E219 _E004, string[] _E005, _E5DC[] _E006)
	{
		Debug.Log(_E914._E000(41694));
		base.Status = GameStatus.Running;
		this.m__E00A = _E000;
		this.m__E00C = _E002;
		this.m__E00D = _E001;
		this.m__E011 = _E004;
		this.m__E016 = _E049<_E024>.Instance._E005(_E005);
		_E027._E006(this.m__E016, delegate
		{
			WeatherController instance = WeatherController.Instance;
			if (instance != null)
			{
				TOD_Sky.Instance.Components.Time.GameDateTime = this.m__E011;
				if (instance.Debug.Enabled)
				{
					instance.Debug.Enabled = false;
				}
				_E5DC[] array = _E006;
				foreach (_E5DC obj in array)
				{
					instance._E005(obj);
				}
			}
			else
			{
				Debug.LogError(_E914._E000(34286));
			}
			this.m__E015 = Channel._E000(base.gameObject, null, _E000.Connection, this, _E00D, _E443._E003, (byte)(_E443._E006 + _E003), 1, _E443._E006, _E443._E007);
			this.m__E00A.NetworkClient.RegisterHandler(170, _E00B);
			this.m__E00A.NetworkClient.RegisterHandler(171, _E00C);
			ClientScene.RegisterSpawnHandler(World._E000, this._E003, this._E004);
			ClientScene.RegisterSpawnHandler(Player.NetworkTypeId, this._E005, _E008);
			base.Status = GameStatus.Runned;
			ClientScene.Ready(_E000.Connection);
			Debug.Log(_E914._E000(41868));
		});
	}

	void _E6F2._E29F()
	{
		Debug.Log(_E914._E000(41677) + Status);
		base.Status = GameStatus.Stopping;
		if (this.m__E015 != null)
		{
			this.m__E015._E002 = true;
		}
		if (this.m__E016 != null)
		{
			_E01E._E000(this.m__E016);
		}
		this.m__E016 = null;
		if (this.m__E00A != null)
		{
			this.m__E00A = null;
			if (this.m__E014.HasValue)
			{
				StartCoroutine(_E001(this.m__E014.Value));
			}
			else
			{
				_E002(_E914._E000(41643));
			}
			return;
		}
		base.Status = GameStatus.Stopped;
		if (this.m__E008 != null)
		{
			ExitStatus exitStatus = ((!this.m__E014.HasValue) ? ExitStatus.Left : this.m__E014.Value);
			this.m__E008(new Result<ExitStatus, TimeSpan>(exitStatus, this.m__E012));
			this.m__E008 = null;
		}
	}

	void _E6F2._E2A3()
	{
		Debug.Log(_E914._E000(41622));
		if (this.m__E00A.ObserveOnly || this.m__E00E != null)
		{
			StartCoroutine(_E00E());
		}
		else
		{
			this.m__E00A._E2AB();
		}
	}

	void _E6F2._E2A4(ushort _E000, ushort _E001, int _E002)
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds(_E002);
		this.m__E002.MatchmakerTimeHasCome._E002(_E914._E000(41605)._E000());
	}

	void _E6F2._E2A5(int _E000)
	{
		base.Status = GameStatus.Starting;
		this.m__E002.MatchmakerTimeHasCome.Close();
		this.m__E002.MatchmakerFinalCountdown._E000(this.m__E000, DateTime.Now.AddSeconds(_E000));
	}

	void _E6F2._E2A6(int _E000)
	{
		base.Status = GameStatus.Started;
		this.m__E005.TimerPanel._E000(DateTime.Now.AddSeconds(_E000));
		if (this.m__E007 != null)
		{
			this.m__E007();
			this.m__E007 = null;
		}
		_E00F();
	}

	void _E6F2._E2A8()
	{
		PlayerCameraController._E000(this.m__E00E);
		this.m__E005.BattleUiPanelDeath.Close();
		_E00F();
	}

	void _E6F2._E2A7(NetworkInstanceId _E000)
	{
		this.m__E00C = _E000;
	}

	void _E6F2._E2A9()
	{
		Debug.Log(_E914._E000(41849));
		base.Status = GameStatus.Stopping;
		this.m__E013 = Time.time;
	}

	void _E6F2._E2AA(ExitStatus _E000, TimeSpan _E001)
	{
		Debug.Log(_E914._E000(41815) + _E000);
		base.Status = GameStatus.Stopped;
		this.m__E014 = _E000;
		this.m__E012 = _E001;
		if (this.m__E00F != null && this.m__E00E.HealthController.IsAlive)
		{
			this.m__E00F._E212();
		}
		this.m__E00E.TranslateNetCommands = false;
		this.m__E00A.Connection.Disconnect();
		if (_E000 == ExitStatus.Killed)
		{
			this.m__E005.BattleUiPanelDeath._E000(this.m__E000, _E000, _E001);
		}
		else if (this.m__E008 != null)
		{
			this.m__E008(new Result<ExitStatus, TimeSpan>(_E000, this.m__E012));
			this.m__E008 = null;
		}
	}

	internal static NetworkGame _E000(_E6A0 _E000, _E228 _E001, MenuUI _E002, CommonUI _E003, PreloaderUI _E004, GameUI _E005, AudioListener _E006, _E18C._E18D _E007, Action _E008, _E8D7<ExitStatus, TimeSpan> _E009)
	{
		GameObject gameObject = new GameObject();
		NetworkGame networkGame = gameObject.AddComponent<NetworkGame>();
		networkGame.m__E000 = _E000.Session.Profile.Info.Nickname;
		networkGame.m__E001 = _E001;
		networkGame.m__E002 = _E002;
		networkGame.m__E003 = _E003;
		networkGame.m__E004 = _E004;
		networkGame.m__E005 = _E005;
		networkGame.m__E006 = _E006;
		networkGame.m__E007 = _E008;
		networkGame.m__E008 = _E009;
		networkGame.m__E009 = _E007;
		networkGame.m__E00B = _E000;
		return networkGame;
	}

	private IEnumerator _E001(ExitStatus _E000)
	{
		while (Time.time - this.m__E013 < 5f)
		{
			yield return null;
		}
		base.Status = GameStatus.Stopped;
		if (this.m__E008 != null)
		{
			this.m__E008(new Result<ExitStatus, TimeSpan>(_E000, this.m__E012));
			this.m__E008 = null;
		}
	}

	private void _E002(string _E000)
	{
		if (this.m__E00E != null)
		{
			this.m__E00E.TranslateNetCommands = false;
		}
		if (this.m__E00F != null)
		{
			this.m__E00F._E212();
		}
		Debug.LogError(_E914._E000(41786) + _E000);
		base.Status = GameStatus.Stopped;
		if (this.m__E008 != null)
		{
			this.m__E008(new Result<ExitStatus, TimeSpan>
			{
				Error = _E000
			});
			this.m__E008 = null;
		}
	}

	private void FixedUpdate()
	{
		if (this.m__E015 != null)
		{
			this.m__E015._E005();
		}
		LocalIndex += 1;
	}

	private GameObject _E003(Vector3 _E000, NetworkHash128 _E001)
	{
		World world = World._E000();
		world._E002 += _E012;
		world._E003 += _E013;
		return world.gameObject;
	}

	private void _E004(GameObject _E000)
	{
		World world = World._E001;
		world._E002 -= _E012;
		world._E003 -= _E013;
		World._E001();
	}

	private GameObject _E005(Vector3 _E000, NetworkHash128 _E001)
	{
		return (!this.m__E00C._E004()) ? _E007(_E000) : _E006(_E000);
	}

	private GameObject _E006(Vector3 _E000)
	{
		Debug.Log(_E914._E000(41723));
		this.m__E00C = NetworkInstanceId.Invalid;
		NetworkInstanceId networkInstanceId = _E575._E005();
		this.m__E00E = ClientPlayer._E002(_E000, this, delegate(ref ArraySegment<byte> reference, PacketPriority _E001)
		{
			this.m__E015._E002(0, ref reference, _E001);
		});
		this.m__E010.Add(networkInstanceId.Value, this.m__E00E);
		if (Status == GameStatus.Runned)
		{
			if (this.m__E00A.HasAuthority)
			{
				StartCoroutine(_E00E());
			}
		}
		else if (Status == GameStatus.Started)
		{
			this.m__E00A._E2AE();
		}
		return this.m__E00E.gameObject;
	}

	private GameObject _E007(Vector3 _E000)
	{
		Debug.Log(_E914._E000(41705));
		NetworkInstanceId networkInstanceId = _E575._E005();
		ObservedPlayer observedPlayer = ObservedPlayer._E00C(_E000, this);
		this.m__E010.Add(networkInstanceId.Value, observedPlayer);
		return observedPlayer.gameObject;
	}

	private void _E008(GameObject _E000)
	{
		if (object.ReferenceEquals(this.m__E00E.gameObject, _E000))
		{
			_E009(_E000);
		}
		else
		{
			_E00A(_E000);
		}
	}

	private void _E009(GameObject _E000)
	{
		NetworkInstanceId netId = _E000.GetComponent<NetworkIdentity>().netId;
		this.m__E010.Remove(netId.Value);
		UnityEngine.Object.DestroyImmediate(_E000);
	}

	private void _E00A(GameObject _E000)
	{
		NetworkInstanceId netId = _E000.GetComponent<NetworkIdentity>().netId;
		this.m__E010.Remove(netId.Value);
		UnityEngine.Object.DestroyImmediate(_E000);
	}

	private void _E00B(NetworkMessage _E000)
	{
		this.m__E015._E003((byte)_E000.channelId, _E000.reader);
	}

	private void _E00C(NetworkMessage _E000)
	{
		this.m__E015._E004(_E000.reader);
	}

	private bool _E00D(_E1DE _E000, ulong _E001)
	{
		byte b = _E000._E095();
		switch (b)
		{
		case 151:
		{
			uint num = _E000._E099();
			if (this.m__E010.TryGetValue(num, out var value))
			{
				value._E1E5(_E000, _E001);
				return true;
			}
			Debug.LogError(_E914._E000(44449) + num);
			break;
		}
		case 155:
		{
			World world = World._E001;
			if ((bool)world)
			{
				world._E00C(_E000, _E001);
			}
			break;
		}
		default:
			Debug.LogError(_E914._E000(44431) + b);
			break;
		}
		return false;
	}

	private IEnumerator _E00E()
	{
		Debug.Log(_E914._E000(41774));
		yield return new WaitForFixedUpdate();
		if (this.m__E00E != null)
		{
			this.m__E006.enabled = false;
			PlayerCameraController._E000(this.m__E00E);
		}
		this.m__E00A._E2AC();
	}

	private void _E00F()
	{
		if (this.m__E00E.HealthController.IsAlive)
		{
			this.m__E00F = GamePlayerOwner._E000(this.m__E00E, this.m__E001, this.m__E003, this.m__E004, this.m__E005);
			this.m__E00F._E000 += _E010;
			this.m__E003.MenuScreen.OwnerOnLeaveGameEvent = _E010;
			this.m__E00E.HealthController._E019 += delegate
			{
				this.m__E00E.TranslateNetCommands = false;
				this.m__E00F._E212();
				this.m__E00F._E000 -= _E010;
				if (this.m__E00D)
				{
					StartCoroutine(_E011());
				}
			};
			this.m__E00E.TranslateNetCommands = true;
			this.m__E00F._E211();
		}
		else if (this.m__E00D)
		{
			StartCoroutine(_E011());
		}
	}

	private void _E010()
	{
		MonoBehaviourSingleton<CommonUI>.Instance.MenuScreen.Close();
		Action action = ReconnectionScreen._E000(this.m__E00B.Session.Profile, delegate
		{
			MonoBehaviourSingleton<CommonUI>.Instance.MenuScreen._E2B7();
		}, null, delegate
		{
			this.m__E00A._E0B7();
		}, this.m__E009, MatchMakerSideSelectionScreen.ESideType.Pmc);
		action();
	}

	private IEnumerator _E011()
	{
		Debug.Log(_E914._E000(41729));
		this.m__E00A._E2AD();
		this.m__E005.BattleUiPanelDeath._E000(this.m__E000, ExitStatus.Killed, TimeSpan.Zero);
		yield return new WaitForSeconds(2f);
		this.m__E00E.PointOfView = EPointOfView.ThirdPerson;
		float seconds = 0.1f;
		while (this.m__E00C == NetworkInstanceId.Invalid && Status == GameStatus.Started)
		{
			yield return new WaitForSeconds(seconds);
			seconds = 0f;
		}
		Debug.Log(_E914._E000(41960));
		if (Status == GameStatus.Started)
		{
			Debug.Log(_E914._E000(41907));
			if (this.m__E00F != null)
			{
				UnityEngine.Object.DestroyImmediate(this.m__E00F);
				this.m__E00F = null;
			}
			this.m__E00E = null;
			this.m__E00A._E2AB();
		}
		Debug.Log(_E914._E000(41899));
	}

	private void _E012(string _E000, float _E001)
	{
		Debug.Log(_E914._E000(44112) + _E000 + _E914._E000(4014) + _E001);
		if (this.m__E00E != null && this.m__E00E.ProfileId == _E000)
		{
			this.m__E005.BattleUiPanelExitTrigger._E000(_E001);
		}
	}

	private void _E013(string _E000)
	{
		Debug.Log(_E914._E000(44109) + _E000);
		if (this.m__E00E != null && this.m__E00E.ProfileId == _E000)
		{
			this.m__E005.BattleUiPanelExitTrigger.Close();
		}
	}

	[CompilerGenerated]
	private void _E014(ref ArraySegment<byte> _E000, PacketPriority _E001)
	{
		this.m__E015._E002(0, ref _E000, _E001);
	}

	[CompilerGenerated]
	private void _E015(_E494 _E000)
	{
		this.m__E00E.TranslateNetCommands = false;
		this.m__E00F._E212();
		this.m__E00F._E000 -= _E010;
		if (this.m__E00D)
		{
			StartCoroutine(_E011());
		}
	}

	[CompilerGenerated]
	private static void _E016()
	{
		MonoBehaviourSingleton<CommonUI>.Instance.MenuScreen._E2B7();
	}

	[CompilerGenerated]
	private void _E017()
	{
		this.m__E00A._E0B7();
	}
}
