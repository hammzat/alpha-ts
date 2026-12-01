using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.UGUI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EFT;

public sealed class SinglePlayerApplication : ClientApplication, _E1F1, _E207, EndByExitTrigerScenario._E216
{
	public enum EProfileSource
	{
		Backend,
		LocalFiles
	}

	[CompilerGenerated]
	private sealed class _E64A : IEnumerator, IDisposable, IEnumerator<object>
	{
		internal bool _E000;

		internal string _E001;

		internal _E172<_E19A> _E002;

		internal _E628 _E003;

		internal string _E004;

		internal _E63A _E005;

		internal float _E006;

		internal float _E007;

		internal float _E008;

		internal float _E009;

		internal int _E00A;

		internal object _E00B;

		internal SinglePlayerApplication _E00C;

		private static Action _E00D;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return _E00B;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _E00B;
			}
		}

		public bool MoveNext()
		{
			uint num = (uint)_E00A;
			_E00A = -1;
			switch (num)
			{
			case 0u:
				this._E000 = false;
				this._E001 = Resources.Load<TextAsset>(_E914._E000(34249)).text;
				if (_E049<_E136>.Instantiated)
				{
					_E049<_E136>._E001(_E049<_E136>.Instance);
				}
				this._E002 = this._E001._E001<_E172<_E19A>>();
				_E049<_E136>._E000(this._E002.data.config);
				_E12C._E000(this._E002.data.time);
				_E00C.GameDateTime = new _E219(DateTime.Now.ToUniversalTime(), DateTime.Now.ToUniversalTime(), 1f);
				_E00C._backEnd._E25A(_E914._E000(35796), _E914._E000(35806), _E000);
				goto case 1u;
			case 1u:
				if (!this._E000)
				{
					_E00B = null;
					_E00A = 1;
				}
				else
				{
					this._E003 = _E628._E000(_E00C._backEnd.Session);
					_E00B = this._E003;
					_E00A = 2;
				}
				break;
			case 2u:
				if (this._E003.Failed)
				{
					UnityEngine.Debug.LogError(_E914._E000(34912));
				}
				_E049<_E25D>._E000(this._E003.Result);
				UnityEngine.Debug.Log(_E914._E000(34229) + Application.dataPath);
				_E004 = ((_E00C.ProfileSource != EProfileSource.LocalFiles) ? new _E5C2()._E000(_E914._E000(34209), new _E8F7<string>(_E00C.Nickname)._E000()) : Resources.Load<TextAsset>(_E914._E000(4703)).text);
				UnityEngine.Debug.Log(_E004);
				_E00C.m__E003 = _E004._E001<_E172<Profile>>().data;
				_E005 = _E63A._E000(_E00C._backEnd, _E00C.m__E003, _E914._E000(39527), MonoBehaviourSingleton<EnvironmentUI>.Instance, MonoBehaviourSingleton<CommonUI>.Instance, null);
				_E005._E004 += _E001;
				_E005._E005 += _E002;
				_E006 = Time.realtimeSinceStartup;
				UnityEngine.Debug.Log(_E914._E000(39531) + _E006);
				_E00B = _E049<_E024>.Instance._E007(_E00C.m__E003);
				_E00A = 3;
				break;
			case 3u:
				_E007 = Time.realtimeSinceStartup - _E006;
				UnityEngine.Debug.LogFormat(_E914._E000(39501), Time.realtimeSinceStartup, _E007);
				UnityEngine.Debug.Log(_E914._E000(39448));
				_E00B = _E00C._E001();
				_E00A = 4;
				break;
			case 4u:
				UnityEngine.Debug.Log(_E914._E000(39424));
				_E008 = Time.realtimeSinceStartup;
				UnityEngine.Debug.Log(_E914._E000(39674) + _E008);
				_E00B = _E049<GameWorld>.Instance._E05E(_E4E1.Default);
				_E00A = 5;
				break;
			case 5u:
				_E009 = Time.realtimeSinceStartup - _E008;
				UnityEngine.Debug.LogFormat(_E914._E000(39627), Time.realtimeSinceStartup, _E009);
				_E00C._E005();
				_E00A = -1;
				goto default;
			default:
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public void Dispose()
		{
			_E00A = -1;
		}

		[DebuggerHidden]
		public void Reset()
		{
			throw new NotSupportedException();
		}

		internal void _E000(Result<_E6A1, _E6B4, double> _E000)
		{
			if (_E000.Failed)
			{
				UnityEngine.Debug.LogError(_E914._E000(39581));
				return;
			}
			_E794._E001._E000 = _E00C._locale;
			_E622._E001(_E000.Value0, _E003);
		}

		private static void _E001()
		{
			UnityEngine.Debug.Log(_E914._E000(39560));
		}

		internal void _E002()
		{
			UnityEngine.Debug.LogError(_E914._E000(32838) + _E005.Error);
		}

		internal void _E003()
		{
			this._E000 = true;
		}
	}

	public EProfileSource ProfileSource = EProfileSource.LocalFiles;

	public string Nickname = _E914._E000(34158);

	public bool OnlyBots;

	public bool WithBotsWaives = true;

	[SerializeField]
	private UnityEngine.Object _sceneObject;

	public ScenesPreset Preset;

	[HideInInspector]
	[SerializeField]
	private string _sceneName;

	[SerializeField]
	private ELocale _locale;

	private new int m__E000;

	private GamePlayerOwner m__E001;

	private Player m__E002;

	private Profile m__E003;

	private readonly List<BotOwner> m__E004 = new List<BotOwner>();

	private AudioListener m__E005;

	private _E1F4 m__E006;

	private int m__E007;

	private readonly string[] m__E008 = new string[2]
	{
		_E914._E000(34138),
		_E914._E000(34138)
	};

	[CompilerGenerated]
	private GameStatus m__E009;

	[CompilerGenerated]
	private int m__E00A;

	[CompilerGenerated]
	private float m__E00B;

	[CompilerGenerated]
	private float m__E00C;

	[CompilerGenerated]
	private _E219 m__E00D;

	[CompilerGenerated]
	private static Func<CharacterController, _E4EB> m__E00E;

	[CompilerGenerated]
	private static Func<CharacterController, _E4EB> m__E00F;

	[CompilerGenerated]
	private static Func<BotOwner, _E44B> _E010;

	public GameStatus Status
	{
		[CompilerGenerated]
		get
		{
			return this.m__E009;
		}
		[CompilerGenerated]
		protected set
		{
			this.m__E009 = value;
		}
	}

	public int SessionTime
	{
		[CompilerGenerated]
		get
		{
			return this.m__E00A;
		}
		[CompilerGenerated]
		protected set
		{
			this.m__E00A = value;
		}
	}

	public float StartTime
	{
		[CompilerGenerated]
		get
		{
			return this.m__E00B;
		}
		[CompilerGenerated]
		protected set
		{
			this.m__E00B = value;
		}
	}

	public float EndTime
	{
		[CompilerGenerated]
		get
		{
			return this.m__E00C;
		}
		[CompilerGenerated]
		protected set
		{
			this.m__E00C = value;
		}
	}

	public float PastTime
	{
		get
		{
			if (StartTime > 0f)
			{
				return (!(EndTime > 0f)) ? (Time.time - StartTime) : EndTime;
			}
			return 0f;
		}
	}

	public _E219 GameDateTime
	{
		[CompilerGenerated]
		get
		{
			return this.m__E00D;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E00D = value;
		}
	}

	public List<Player> AllPlayers
	{
		get
		{
			if (this.m__E002 != null && this.m__E002.GetPlayer != null)
			{
				List<Player> list = new List<Player>();
				list.Add(this.m__E002.GetPlayer);
				return list;
			}
			return new List<Player>();
		}
	}

	public _E1F4 BotsController => this.m__E006;

	public void _E0B7(string _E000, ExitStatus _E001)
	{
		UnityEngine.Debug.LogError(_E914._E000(34118));
	}

	protected override IEnumerator Start()
	{
		yield return base.Start();
		_E5B4._E000();
		_E619 obj = _E619._E000(this, _E001: false);
		yield return obj;
		if (obj.Failed)
		{
			UnityEngine.Debug.LogError(_E914._E000(35742));
		}
		UiPools uiPools = base.gameObject.AddComponent<UiPools>();
		yield return uiPools._E000();
		this.m__E005 = base.gameObject.AddComponent<AudioListener>();
		Result<_E16C, InputTree> result = obj.Result;
		Init(backEnd: _E694._E001(AsyncWorker, null, _E914._E000(7298)), assetsManager: result.Value0, inputTree: result.Value1);
		_E049<_E758>._E000(new _E758());
		GameObject gameObject = new GameObject(typeof(_E141).Name);
		gameObject.transform.SetParent(base.transform);
		LocalGameWorld localGameWorld = gameObject.AddComponent<LocalGameWorld>();
		_E049<GameWorld>._E000(localGameWorld);
		_E049<_E141>._E000(localGameWorld);
		StartCoroutine(_E000());
	}

	private new IEnumerator _E000()
	{
		_E16D obj = _E14A.Manager._E009(_E645.PreloaderUIScene, LoadSceneMode.Additive);
		yield return obj;
		if (obj.Succeed)
		{
			obj = _E14A.Manager._E009(_E645.CommonUIScene, LoadSceneMode.Additive);
			yield return obj;
			if (obj.Succeed)
			{
				obj = _E14A.Manager._E009(_E645.GameUIScene, LoadSceneMode.Additive);
				yield return obj;
				if (obj.Succeed)
				{
					obj = _E14A.Manager._E009(_E645.EnvironmentUIScene, LoadSceneMode.Additive);
					yield return obj;
					if (obj.Succeed)
					{
						MonoBehaviourSingleton<EnvironmentUI>.Instance.gameObject.SetActive(value: false);
						StartCoroutine(_E002());
						yield break;
					}
				}
			}
		}
		_E006();
	}

	private IEnumerator _E001()
	{
		if (!string.IsNullOrEmpty(_sceneName))
		{
			yield return _E14A.Manager._E00A(_sceneName, LoadSceneMode.Additive);
		}
		else if (Preset != null)
		{
			UnityEngine.Debug.Log(_E914._E000(34073));
			_E55A obj = _E14A.Manager._E008(Preset, _E002: false, _E003: false, _E004: true);
			while (!obj.Completed)
			{
				yield return null;
			}
			UnityEngine.Debug.Log(_E914._E000(34289) + obj.Succeed);
		}
		WeatherController instance = WeatherController.Instance;
		if (instance != null)
		{
			TOD_Sky.Instance.Cycle.DateTime = DateTime.UtcNow;
			TOD_Sky.Instance.Components.Time.DayLengthInMinutes = 1440f;
		}
		else
		{
			UnityEngine.Debug.LogWarning(_E914._E000(34286));
		}
	}

	private IEnumerator _E002()
	{
		bool flag = false;
		string text = Resources.Load<TextAsset>(_E914._E000(34249)).text;
		if (_E049<_E136>.Instantiated)
		{
			_E049<_E136>._E001(_E049<_E136>.Instance);
		}
		_E172<_E19A> obj = text._E001<_E172<_E19A>>();
		_E049<_E136>._E000(obj.data.config);
		_E12C._E000(obj.data.time);
		GameDateTime = new _E219(DateTime.Now.ToUniversalTime(), DateTime.Now.ToUniversalTime(), 1f);
		_backEnd._E25A(_E914._E000(35796), _E914._E000(35806), ((_E64A)(object)this)._E000);
		while (!flag)
		{
			yield return null;
		}
		_E628 obj2 = _E628._E000(_backEnd.Session);
		yield return obj2;
		if (obj2.Failed)
		{
			UnityEngine.Debug.LogError(_E914._E000(34912));
		}
		_E049<_E25D>._E000(obj2.Result);
		UnityEngine.Debug.Log(_E914._E000(34229) + Application.dataPath);
		string text2 = ((ProfileSource != EProfileSource.LocalFiles) ? new _E5C2()._E000(_E914._E000(34209), new _E8F7<string>(Nickname)._E000()) : Resources.Load<TextAsset>(_E914._E000(4703)).text);
		UnityEngine.Debug.Log(text2);
		this.m__E003 = text2._E001<_E172<Profile>>().data;
		_E63A obj3 = _E63A._E000(_backEnd, this.m__E003, _E914._E000(39527), MonoBehaviourSingleton<EnvironmentUI>.Instance, MonoBehaviourSingleton<CommonUI>.Instance, null);
		obj3._E004 += _E64A._E001;
		obj3._E005 += ((_E64A)(object)this)._E002;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		UnityEngine.Debug.Log(_E914._E000(39531) + realtimeSinceStartup);
		yield return _E049<_E024>.Instance._E007(this.m__E003);
		float num = Time.realtimeSinceStartup - realtimeSinceStartup;
		UnityEngine.Debug.LogFormat(_E914._E000(39501), Time.realtimeSinceStartup, num);
		UnityEngine.Debug.Log(_E914._E000(39448));
		yield return _E001();
		UnityEngine.Debug.Log(_E914._E000(39424));
		float realtimeSinceStartup2 = Time.realtimeSinceStartup;
		UnityEngine.Debug.Log(_E914._E000(39674) + realtimeSinceStartup2);
		yield return _E049<GameWorld>.Instance._E05E(_E4E1.Default);
		float num2 = Time.realtimeSinceStartup - realtimeSinceStartup2;
		UnityEngine.Debug.LogFormat(_E914._E000(39627), Time.realtimeSinceStartup, num2);
		_E005();
	}

	private void _E003()
	{
		EndByExitTrigerScenario._E000(this);
		BotZone[] array = UnityEngine.Object.FindObjectsOfType<BotZone>();
		this.m__E006 = new _E1F4(BotsWaveSpawnScenario._E000(base.gameObject), _E001: true);
		if (!_E049<_E209>.Instantiated)
		{
			_E209 obj = new _E209();
			_E049<_E209>._E000(obj);
		}
		if (WithBotsWaives)
		{
			if (!OnlyBots)
			{
				_E18C._E18D._E193 obj2 = new _E18C._E18D._E193();
				obj2.BotSide = EPlayerSide.Savage;
				obj2.slots_max = 1;
				obj2.slots_min = 1;
				obj2.time_max = 1;
				obj2.time_min = 1;
				_E18C._E18D._E193 obj3 = obj2;
				obj2 = new _E18C._E18D._E193();
				obj2.BotSide = EPlayerSide.Savage;
				obj2.slots_max = 0;
				obj2.slots_min = 0;
				obj2.time_max = 2;
				obj2.time_min = 2;
				_E18C._E18D._E193 obj4 = obj2;
				StartCoroutine(this.m__E006._E000(new _E18C._E18D._E193[2] { obj3, obj4 }, this, new _E1F6(_E004, this), array));
			}
			else
			{
				_E18C._E18D._E193 obj2 = new _E18C._E18D._E193();
				obj2.BotSide = EPlayerSide.Usec;
				obj2.slots_max = 2;
				obj2.slots_min = 2;
				obj2.time_max = 33;
				obj2.time_min = 32;
				obj2.SpawnPoints = _E914._E000(34121);
				_E18C._E18D._E193 obj5 = obj2;
				obj2 = new _E18C._E18D._E193();
				obj2.BotSide = EPlayerSide.Savage;
				obj2.slots_max = 3;
				obj2.slots_min = 3;
				obj2.time_max = 43;
				obj2.time_min = 33;
				obj2.SpawnPoints = _E914._E000(34101);
				_E18C._E18D._E193 obj6 = obj2;
				StartCoroutine(this.m__E006._E000(new _E18C._E18D._E193[2] { obj5, obj6 }, this, new _E1F6(_E004, this), array));
			}
		}
		else
		{
			StartCoroutine(this.m__E006._E000(new _E18C._E18D._E193[0], this, new _E1F6(_E004, this), array));
		}
	}

	private Player _E004(Profile _E000)
	{
		int num = _E0B6();
		return Player._E060(num, Vector3.zero, Quaternion.identity, _E914._E000(3604), string.Empty, EPointOfView.ThirdPerson, _E000, (CharacterController characterController) => new _E44A(characterController), _E008: true);
	}

	private void _E005()
	{
		_E003();
		_E20D obj = _E20D._E001();
		int num = _E0B6();
		if (!OnlyBots)
		{
			obj._E004(EPlayerSide.Usec, null, out var vector, out var quaternion);
			_E007(num, vector, quaternion);
		}
		else
		{
			GameObject gameObject = _E14A.Manager._E000<GameObject>(_E914._E000(2721));
			gameObject.tag = _E914._E000(34087);
			gameObject.name = _E914._E000(34092);
			Camera component = gameObject.GetComponent<Camera>();
			gameObject.GetComponent<AudioListener>().enabled = false;
			_E6C3._E005(component);
		}
		StartCoroutine(_E008());
	}

	private void _E006()
	{
		UnityEngine.Debug.LogError(_E914._E000(32922));
	}

	private void _E007(int _E000, Vector3 _E001, Quaternion _E002)
	{
		this.m__E005.enabled = false;
		this.m__E002 = Player._E060(_E000, _E001, _E002, _E914._E000(3604), string.Empty, EPointOfView.FirstPerson, this.m__E003, (CharacterController characterController) => new _E4EA(characterController), _E008: false);
		PlayerCameraController._E000(this.m__E002);
		this.m__E001 = GamePlayerOwner._E000(this.m__E002, _inputTree, MonoBehaviourSingleton<CommonUI>.Instance, MonoBehaviourSingleton<PreloaderUI>.Instance, MonoBehaviourSingleton<GameUI>.Instance);
		this.m__E001._E211();
		_E44B[] array = ((IEnumerable<BotOwner>)this.m__E004).Select((Func<BotOwner, _E44B>)((BotOwner result) => result)).Concat(new Player[1] { this.m__E002 }).ToArray();
		foreach (BotOwner item in this.m__E004)
		{
			item._E004(array);
		}
	}

	private IEnumerator _E008()
	{
		yield break;
	}

	public void _E009(string _E000, float _E001)
	{
	}

	public void _E00A(string _E000)
	{
	}

	public void _E00B(float _E000)
	{
	}

	public void _E00C(string _E000, ExitStatus _E001, float _E002 = 0f)
	{
		this.m__E006._E001();
	}

	public int _E0B6()
	{
		this.m__E000++;
		return this.m__E000;
	}

	[CompilerGenerated]
	private static _E4EB _E00D(CharacterController _E000)
	{
		return new _E44A(_E000);
	}

	[CompilerGenerated]
	private static _E4EB _E00E(CharacterController _E000)
	{
		return new _E4EA(_E000);
	}

	[CompilerGenerated]
	private static _E44B _E00F(BotOwner _E000)
	{
		return _E000;
	}
}
