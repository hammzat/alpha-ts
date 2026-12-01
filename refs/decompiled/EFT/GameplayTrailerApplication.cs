using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.UGUI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EFT;

public sealed class GameplayTrailerApplication : ClientApplication
{
	private interface _E607
	{
		void _E23E(EPointOfView _E000);

		void _E23F();

		void _E240(EPointOfView _E000);
	}

	private class _E608 : _E607
	{
		public Player LocalPlayer;

		public void _E23E(EPointOfView _E000)
		{
			_E240(_E000);
			_E6C3._E005(LocalPlayer.GetComponent<PlayerCameraController>().Camera);
		}

		public void _E23F()
		{
			LocalPlayer.PointOfView = EPointOfView.ThirdPerson;
		}

		public void _E240(EPointOfView _E000)
		{
			LocalPlayer.PointOfView = _E000;
		}
	}

	private class _E609 : _E607
	{
		public ReplayPlayer ReplayPlayer;

		public void _E23E(EPointOfView _E000)
		{
			_E240(_E000);
			_E6C3._E005(ReplayPlayer.GetComponent<PlayerCameraController>().Camera);
		}

		public void _E23F()
		{
			ReplayPlayer.PointOfView = EPointOfView.ThirdPerson;
		}

		public void _E240(EPointOfView _E000)
		{
			ReplayPlayer.PointOfView = _E000;
		}
	}

	[CompilerGenerated]
	private sealed class _E60B : IEnumerator, IDisposable, IEnumerator<object>
	{
		internal int _E000;

		internal object _E001;

		internal GameplayTrailerApplication _E002;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return _E001;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _E001;
			}
		}

		public bool MoveNext()
		{
			uint num = (uint)this._E000;
			this._E000 = -1;
			switch (num)
			{
			case 0u:
				_E002._movieSettingsScreen._E001(_E000);
				goto case 1u;
			case 1u:
				if (_E002.m__E009 == null)
				{
					_E001 = null;
					this._E000 = 1;
					return true;
				}
				_E002.m__E006 = _E002.m__E009.ReplayFiles.Length + ((_E002.m__E009.Recording || _E002.m__E009.Walking) ? 1 : 0);
				_E002._E000();
				_E002.StartCoroutine(_E002._E002());
				this._E000 = -1;
				break;
			}
			return false;
		}

		[DebuggerHidden]
		public void Dispose()
		{
			this._E000 = -1;
		}

		[DebuggerHidden]
		public void Reset()
		{
			throw new NotSupportedException();
		}

		internal void _E000(MovieSettingsScreen._E614 _E000)
		{
			_E002._movieSettingsScreen._E002();
			_E002.m__E009 = _E000;
			if (_E000.Recording)
			{
				UnityEngine.Debug.Log(_E914._E000(33151) + string.Join(_E914._E000(12001), _E000.ReplayFiles));
				UnityEngine.Debug.Log(_E914._E000(33125) + _E000.MainReplay);
				UnityEngine.Debug.Log(_E914._E000(33105) + _E000.ProfileFile);
				UnityEngine.Debug.Log(_E914._E000(33119) + _E000.SpawnPoint);
			}
			else
			{
				UnityEngine.Debug.Log(_E914._E000(33151) + string.Join(_E914._E000(26671), _E000.ReplayFiles));
				UnityEngine.Debug.Log(_E914._E000(33097) + _E000.MainReplay);
			}
		}
	}

	[CompilerGenerated]
	private sealed class _E60E : IEnumerator, IDisposable, IEnumerator<object>
	{
		internal _E628 _E000;

		internal int _E001;

		internal object _E002;

		internal GameplayTrailerApplication _E003;

		private static _E8D8<_E6A1, _E6B4, double> _E004;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return _E002;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _E002;
			}
		}

		public bool MoveNext()
		{
			uint num = (uint)_E001;
			_E001 = -1;
			switch (num)
			{
			case 0u:
				_E003._backEnd._E25A(_E914._E000(35796), _E914._E000(35806), _E000);
				goto case 1u;
			case 1u:
				if (_E003._backEnd.Session == null)
				{
					_E002 = null;
					_E001 = 1;
				}
				else
				{
					this._E000 = _E628._E000(_E003._backEnd.Session);
					_E002 = this._E000;
					_E001 = 2;
				}
				return true;
			case 2u:
				if (this._E000.Failed)
				{
					throw new NotImplementedException();
				}
				_E049<_E25D>._E000(this._E000.Result);
				_E001 = -1;
				break;
			}
			return false;
		}

		[DebuggerHidden]
		public void Dispose()
		{
			_E001 = -1;
		}

		[DebuggerHidden]
		public void Reset()
		{
			throw new NotSupportedException();
		}

		private static void _E000(Result<_E6A1, _E6B4, double> _E000)
		{
			if (_E000.Failed)
			{
				throw new NotImplementedException();
			}
		}
	}

	[CompilerGenerated]
	private sealed class _E60F : IEnumerator, IDisposable, IEnumerator<object>
	{
		internal Profile _E000;

		internal int _E001;

		internal Vector3 _E002;

		internal Quaternion _E003;

		internal StringWriter _E004;

		internal ReplayRecorder _E005;

		internal InputTree _E006;

		internal int _E007;

		internal object _E008;

		internal int _E009;

		internal Vector3 _E00A;

		internal Quaternion _E00B;

		internal GameplayTrailerApplication _E00C;

		private static Func<CharacterController, _E4EB> _E00D;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return _E008;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _E008;
			}
		}

		public bool MoveNext()
		{
			uint num = (uint)_E007;
			_E007 = -1;
			switch (num)
			{
			case 0u:
				this._E000 = File.ReadAllText(_E00C.m__E009.ProfileFile)._E001<_E172<Profile>>().data;
				_E008 = _E049<_E024>.Instance._E007(this._E000);
				_E007 = 1;
				break;
			case 1u:
				_E00C.m__E002 = Player._E060(_E001, _E002, _E003, _E914._E000(3604), string.Empty, _E00C.startPointOfView, this._E000, _E000, _E008: true);
				PlayerCameraController._E000(_E00C.m__E002);
				_E00C.m__E007.Add(_E00C.m__E002);
				_E00C.m__E002.name = Path.GetFileNameWithoutExtension(_E00C.m__E009.MainReplay);
				_E00C.m__E00A = new _E608
				{
					LocalPlayer = _E00C.m__E002
				};
				_E00C.m__E004.Add(_E00C.m__E00A);
				UnityEngine.Debug.Log(_E914._E000(33077));
				_E004 = new StringWriter();
				_E004.WriteLine(Path.GetFileName(_E00C.m__E009.ProfileFile));
				_E004.WriteLine(_E002.x + _E914._E000(24357) + _E002.y + _E914._E000(24357) + _E002.z);
				_E005 = ReplayRecorder._E000(GameSettings.Instance.Shared.keyBindings, GameSettings.Instance.Shared.axisBindings, _E00C.m__E009.MainReplay, _E004);
				_E006 = _E005.gameObject.AddComponent<InputTree>();
				_E00C.m__E001 = GamePlayerOwner._E000(_E00C.m__E002, _E006, MonoBehaviourSingleton<CommonUI>.Instance, MonoBehaviourSingleton<PreloaderUI>.Instance, MonoBehaviourSingleton<GameUI>.Instance);
				_E00C.m__E006--;
				goto case 2u;
			case 2u:
				if (_E00C.m__E006 > 0)
				{
					_E008 = null;
					_E007 = 2;
					break;
				}
				UnityEngine.Object.DestroyImmediate(_E00C._skyboxCamera.gameObject);
				_E00C.m__E001._E211();
				_E007 = -1;
				goto default;
			default:
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public void Dispose()
		{
			_E007 = -1;
		}

		[DebuggerHidden]
		public void Reset()
		{
			throw new NotSupportedException();
		}

		private static _E4EB _E000(CharacterController _E000)
		{
			return new _E4EA(_E000);
		}
	}

	[CompilerGenerated]
	private sealed class _E610 : IEnumerator, IDisposable, IEnumerator<object>
	{
		internal Profile _E000;

		internal int _E001;

		internal Vector3 _E002;

		internal Quaternion _E003;

		internal InputManager _E004;

		internal InputTree _E005;

		internal int _E006;

		internal object _E007;

		internal int _E008;

		internal Vector3 _E009;

		internal Quaternion _E00A;

		internal GameplayTrailerApplication _E00B;

		private static Func<CharacterController, _E4EB> _E00C;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return _E007;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _E007;
			}
		}

		public bool MoveNext()
		{
			uint num = (uint)_E006;
			_E006 = -1;
			switch (num)
			{
			case 0u:
				this._E000 = File.ReadAllText(_E00B.m__E009.ProfileFile)._E001<_E172<Profile>>().data;
				_E007 = _E049<_E024>.Instance._E007(this._E000);
				_E006 = 1;
				break;
			case 1u:
				_E00B.m__E002 = Player._E060(_E001, _E002, _E003, _E914._E000(3604), string.Empty, _E00B.startPointOfView, this._E000, _E000, _E008: false);
				_E00B.m__E007.Add(_E00B.m__E002);
				_E00B.m__E002.name = Path.GetFileNameWithoutExtension(_E00B.m__E009.MainReplay);
				_E00B.m__E00A = new _E608
				{
					LocalPlayer = _E00B.m__E002
				};
				_E00B.m__E004.Add(_E00B.m__E00A);
				UnityEngine.Debug.Log(_E914._E000(33067));
				_E004 = InputManager._E000(GameSettings.Instance.Shared.keyBindings, GameSettings.Instance.Shared.axisBindings);
				_E005 = _E004.gameObject.AddComponent<InputTree>();
				_E00B.m__E001 = GamePlayerOwner._E000(_E00B.m__E002, _E005, MonoBehaviourSingleton<CommonUI>.Instance, MonoBehaviourSingleton<PreloaderUI>.Instance, MonoBehaviourSingleton<GameUI>.Instance);
				_E00B.m__E006--;
				goto case 2u;
			case 2u:
				if (_E00B.m__E006 > 0)
				{
					_E007 = null;
					_E006 = 2;
					break;
				}
				UnityEngine.Object.DestroyImmediate(_E00B._skyboxCamera.gameObject);
				_E00B.m__E001._E211();
				_E006 = -1;
				goto default;
			default:
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public void Dispose()
		{
			_E006 = -1;
		}

		[DebuggerHidden]
		public void Reset()
		{
			throw new NotSupportedException();
		}

		private static _E4EB _E000(CharacterController _E000)
		{
			return new _E4EA(_E000);
		}
	}

	[SerializeField]
	private MovieSettingsScreen _movieSettingsScreen;

	[SerializeField]
	private GameObject _clapper;

	[SerializeField]
	private EPointOfView startPointOfView;

	[SerializeField]
	private Camera _skyboxCamera;

	[SerializeField]
	private GameObject _spawnPointsGameObject;

	[SerializeField]
	private float _keepAliveDelay;

	[SerializeField]
	private bool _showClapper;

	[SerializeField]
	private UnityEngine.Object _sceneObject;

	[HideInInspector]
	[SerializeField]
	private string _sceneName;

	private new int m__E000;

	private GamePlayerOwner m__E001;

	private Player m__E002;

	private readonly List<BotOwner> m__E003 = new List<BotOwner>();

	private readonly List<_E607> m__E004 = new List<_E607>();

	private int m__E005;

	private int m__E006;

	private List<Player> m__E007 = new List<Player>();

	private float m__E008;

	private MovieSettingsScreen._E614 m__E009;

	private _E607 m__E00A;

	private EPointOfView m__E00B;

	private BotZone[] _E00C;

	protected override IEnumerator Start()
	{
		yield return base.Start();
		_E619 obj = _E619._E000(this, _E001: false);
		yield return obj;
		if (obj.Failed)
		{
			throw new NotImplementedException();
		}
		Result<_E16C, InputTree> result = obj.Result;
		Init(backEnd: _E694._E001(AsyncWorker, null, _E914._E000(7298)), assetsManager: result.Value0, inputTree: result.Value1);
		Application.targetFrameRate = 0;
		_E049<_E758>._E000(new _E758());
		StartCoroutine(_E004());
		while (!_E049<_E25D>.Instantiated)
		{
			yield return null;
		}
		StartCoroutine(_E001());
	}

	private new void _E000()
	{
		GameObject gameObject = new GameObject(typeof(_E141).Name);
		gameObject.transform.SetParent(base.transform);
		GameWorld gameWorld = gameObject.AddComponent<GameWorld>();
		_E049<GameWorld>._E000(gameWorld);
		_E049<_E141>._E000(gameWorld);
	}

	private IEnumerator _E001()
	{
		_movieSettingsScreen._E001(((_E60B)(object)this)._E000);
		while (this.m__E009 == null)
		{
			yield return null;
		}
		this.m__E006 = this.m__E009.ReplayFiles.Length + ((this.m__E009.Recording || this.m__E009.Walking) ? 1 : 0);
		_E000();
		StartCoroutine(_E002());
	}

	private IEnumerator _E002()
	{
		_E16D obj = _E14A.Manager._E009(_E645.CommonUIScene, LoadSceneMode.Additive);
		yield return obj;
		if (obj.Succeed)
		{
			obj = _E14A.Manager._E009(_E645.GameUIScene, LoadSceneMode.Additive);
			yield return obj;
			if (obj.Succeed)
			{
				StartCoroutine(_E003());
			}
		}
	}

	private IEnumerator _E003()
	{
		yield return SceneManager.LoadSceneAsync(_sceneName);
		yield return _E049<GameWorld>.Instance._E05E(_E4E1.Default);
		_E005();
		while (this.m__E006 > 0)
		{
			yield return null;
		}
		this.m__E005 = this.m__E004.IndexOf(this.m__E00A);
		this.m__E00A._E23E(this.m__E00B);
		_E00C = UnityEngine.Object.FindObjectsOfType<BotZone>();
	}

	private IEnumerator _E004()
	{
		_backEnd._E25A(_E914._E000(35796), _E914._E000(35806), (_E8D8<_E6A1, _E6B4, double>)(object)_E60E._E000);
		while (_backEnd.Session == null)
		{
			yield return null;
		}
		_E628 obj = _E628._E000(_backEnd.Session);
		yield return obj;
		if (obj.Failed)
		{
			throw new NotImplementedException();
		}
		_E049<_E25D>._E000(obj.Result);
	}

	private void _E005()
	{
		int num = this.m__E000++;
		if (this.m__E009.Recording)
		{
			StartCoroutine(_E007(num, this.m__E009.SpawnPoint, Quaternion.identity));
		}
		else if (this.m__E009.Walking)
		{
			StartCoroutine(_E008(num, this.m__E009.SpawnPoint, Quaternion.identity));
		}
		string[] replayFiles = this.m__E009.ReplayFiles;
		foreach (string text in replayFiles)
		{
			StartCoroutine(_E009(this.m__E000++, Quaternion.identity, text));
		}
	}

	private void _E006()
	{
		UnityEngine.Debug.LogError(_E914._E000(32922));
	}

	private IEnumerator _E007(int _E000, Vector3 _E001, Quaternion _E002)
	{
		Profile data = File.ReadAllText(this.m__E009.ProfileFile)._E001<_E172<Profile>>().data;
		yield return _E049<_E024>.Instance._E007(data);
		this.m__E002 = Player._E060(_E000, _E001, _E002, _E914._E000(3604), string.Empty, startPointOfView, data, (Func<CharacterController, _E4EB>)(object)_E60F._E000, true, false);
		PlayerCameraController._E000(this.m__E002);
		this.m__E007.Add(this.m__E002);
		this.m__E002.name = Path.GetFileNameWithoutExtension(this.m__E009.MainReplay);
		this.m__E00A = new _E608
		{
			LocalPlayer = this.m__E002
		};
		this.m__E004.Add(this.m__E00A);
		UnityEngine.Debug.Log(_E914._E000(33077));
		StringWriter stringWriter = new StringWriter();
		stringWriter.WriteLine(Path.GetFileName(this.m__E009.ProfileFile));
		stringWriter.WriteLine(_E001.x + _E914._E000(24357) + _E001.y + _E914._E000(24357) + _E001.z);
		ReplayRecorder replayRecorder = ReplayRecorder._E000(GameSettings.Instance.Shared.keyBindings, GameSettings.Instance.Shared.axisBindings, this.m__E009.MainReplay, stringWriter);
		this.m__E001 = GamePlayerOwner._E000((_E228)replayRecorder.gameObject.AddComponent<InputTree>(), this.m__E002, MonoBehaviourSingleton<CommonUI>.Instance, MonoBehaviourSingleton<PreloaderUI>.Instance, MonoBehaviourSingleton<GameUI>.Instance);
		this.m__E006--;
		while (this.m__E006 > 0)
		{
			yield return null;
		}
		UnityEngine.Object.DestroyImmediate(_skyboxCamera.gameObject);
		this.m__E001._E211();
	}

	private IEnumerator _E008(int _E000, Vector3 _E001, Quaternion _E002)
	{
		Profile data = File.ReadAllText(this.m__E009.ProfileFile)._E001<_E172<Profile>>().data;
		yield return _E049<_E024>.Instance._E007(data);
		this.m__E002 = Player._E060(_E000, _E001, _E002, _E914._E000(3604), string.Empty, startPointOfView, data, (Func<CharacterController, _E4EB>)(object)_E610._E000, false, false);
		this.m__E007.Add(this.m__E002);
		this.m__E002.name = Path.GetFileNameWithoutExtension(this.m__E009.MainReplay);
		this.m__E00A = new _E608
		{
			LocalPlayer = this.m__E002
		};
		this.m__E004.Add(this.m__E00A);
		UnityEngine.Debug.Log(_E914._E000(33067));
		InputManager inputManager = InputManager._E000(GameSettings.Instance.Shared.keyBindings, GameSettings.Instance.Shared.axisBindings);
		this.m__E001 = GamePlayerOwner._E000((_E228)inputManager.gameObject.AddComponent<InputTree>(), this.m__E002, MonoBehaviourSingleton<CommonUI>.Instance, MonoBehaviourSingleton<PreloaderUI>.Instance, MonoBehaviourSingleton<GameUI>.Instance);
		this.m__E006--;
		while (this.m__E006 > 0)
		{
			yield return null;
		}
		UnityEngine.Object.DestroyImmediate(_skyboxCamera.gameObject);
		this.m__E001._E211();
	}

	private IEnumerator _E009(int _E000, Quaternion _E001, string _E002)
	{
		StreamReader streamReader = new StreamReader(_E002);
		Profile data = File.ReadAllText(Path.Combine(this.m__E009.WorkingDirectory, streamReader.ReadLine()))._E001<_E172<Profile>>().data;
		yield return _E049<_E024>.Instance._E007(data);
		float[] array = streamReader.ReadLine().Split(' ').Select(float.Parse)
			.ToArray();
		Vector3 vector = new Vector3(array[0], array[1], array[2]);
		ReplayInputTree replayInputTree = ReplayInputTree._E000(_E002, streamReader);
		ReplayPlayer replayPlayer = ReplayPlayer._E000(_E000, vector, _E001, _E914._E000(3604), string.Empty, EPointOfView.ThirdPerson, data);
		PlayerCameraController._E000(replayPlayer);
		replayPlayer.name = Path.GetFileNameWithoutExtension(_E002);
		_E609 obj = new _E609
		{
			ReplayPlayer = replayPlayer
		};
		this.m__E004.Add(obj);
		if (!this.m__E009.Recording && !this.m__E009.Walking && this.m__E009.MainReplay == _E002)
		{
			this.m__E00A = obj;
		}
		this.m__E007.Add(replayPlayer);
		PlayerOwner playerOwner = ((!(_E002 == this.m__E009.MainReplay)) ? PlayerOwner._E000(replayPlayer, replayInputTree) : GamePlayerOwner._E000(replayPlayer, replayInputTree, MonoBehaviourSingleton<CommonUI>.Instance, MonoBehaviourSingleton<PreloaderUI>.Instance, MonoBehaviourSingleton<GameUI>.Instance));
		this.m__E006--;
		while (this.m__E006 > 0)
		{
			yield return null;
		}
		playerOwner._E211();
	}

	private void Update()
	{
		this.m__E008 += (Time.deltaTime - this.m__E008) * 0.1f;
		if (Input.GetKeyDown(KeyCode.F3))
		{
			StartCoroutine(_E00A());
		}
		else if (Input.GetKeyDown(KeyCode.F5))
		{
			UnityEngine.Debug.Log(_E914._E000(32906));
			this.m__E004[this.m__E005]._E23F();
			this.m__E005 = (this.m__E005 + 1) % this.m__E004.Count;
			this.m__E004[this.m__E005]._E23E(this.m__E00B);
		}
		else if (Input.GetKeyDown(KeyCode.F6))
		{
			this.m__E00B = ((this.m__E00B == EPointOfView.FirstPerson) ? EPointOfView.ThirdPerson : EPointOfView.FirstPerson);
			this.m__E004[this.m__E005]._E240(this.m__E00B);
		}
		else if (Input.GetKeyDown(KeyCode.F8))
		{
			GameWorld instance = _E049<GameWorld>.Instance;
			instance._E00C();
			_E049<GameWorld>._E001(instance);
			_E049<_E141>._E001(instance);
			UnityEngine.Object.DestroyImmediate(instance.gameObject);
			_E16D obj = _E14A.Manager._E009(_E645.EmptyScene);
			obj._E004 += delegate
			{
				this.m__E009 = null;
				StartCoroutine(_E001());
			};
		}
	}

	private IEnumerator _E00A()
	{
		if (_showClapper)
		{
			_clapper.SetActive(value: true);
			yield return new WaitForEndOfFrame();
			yield return new WaitForEndOfFrame();
			_clapper.SetActive(value: false);
		}
	}

	[CompilerGenerated]
	private void _E00B()
	{
		this.m__E009 = null;
		StartCoroutine(_E001());
	}
}
