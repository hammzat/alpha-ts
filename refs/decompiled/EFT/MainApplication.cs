using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.UGUI;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

namespace EFT;

public sealed class MainApplication : ClientApplication
{
	[CompilerGenerated]
	private sealed class _E5F1 : IEnumerator, IDisposable, IEnumerator<object>
	{
		internal _E04B _E000;

		internal _E619 _E001;

		internal UiPools _E002;

		internal Result<_E16C, InputTree> _E003;

		internal string _E004;

		internal bool _E005;

		internal _E67E _E006;

		internal int _E007;

		internal object _E008;

		internal MainApplication _E009;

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
				_E12D._E000(LoggerMode.Replace);
				_E008 = ((ClientApplication)_E009).Start();
				_E007 = 1;
				break;
			case 1u:
				this._E000 = _E04B._E000();
				_E009._E000(this._E000);
				_E009.m__E003 = _E009.gameObject.GetComponent<AudioListener>();
				if (_E009.m__E003 == null)
				{
					_E009.m__E003 = _E009.gameObject.AddComponent<AudioListener>();
				}
				_E009.m__E003.enabled = true;
				_E001 = _E619._E000(_E009, _E009._resetSettings);
				_E008 = _E001;
				_E007 = 2;
				break;
			case 2u:
				if (_E001.Succeed)
				{
					_E002 = _E009.gameObject.AddComponent<UiPools>();
					_E008 = _E002._E000();
					_E007 = 3;
					break;
				}
				UnityEngine.Debug.LogError(_E914._E000(36473) + _E001.Error);
				MonoBehaviourSingleton<PreloaderUI>.Instance.ErrorUIScreen._E000(_E009.m__E001, _E001.Error, _E000, 0f);
				goto IL_029f;
			case 3u:
				_E003 = _E001.Result;
				_E004 = this._E000._E002(_E914._E000(36471), null);
				_E005 = !string.IsNullOrEmpty(_E004);
				_E006 = _E67E._E001(_E009._developMode, _E004, _E009.AsyncWorker, _E1C1._E000(_E009._version, _E914._E000(4650), _E914._E000(4631), _E914._E000(4629)), _E009.m__E000, (string)null, 30f);
				_E009.Init(_E003.Value0, _E003.Value1, _E006);
				_E009.StartCoroutine(_E009._E001(_E005));
				goto IL_029f;
			default:
				{
					return false;
				}
				IL_029f:
				_E007 = -1;
				goto default;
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

		internal void _E000()
		{
			_E009.StartCoroutine(_E009.Start());
		}
	}

	[CompilerGenerated]
	private sealed class _E5F2 : IEnumerator, IDisposable, IEnumerator<object>
	{
		internal _E16D _E000;

		internal bool _E001;

		internal int _E002;

		internal object _E003;

		internal bool _E004;

		internal MainApplication _E005;

		private static Action _E006;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return _E003;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _E003;
			}
		}

		public bool MoveNext()
		{
			uint num = (uint)this._E002;
			this._E002 = -1;
			switch (num)
			{
			case 0u:
				this._E000 = _E14A.Manager._E009(_E645.PreloaderUIScene);
				_E003 = this._E000;
				this._E002 = 1;
				break;
			case 1u:
				if (this._E000.Succeed)
				{
					this._E000 = _E14A.Manager._E009(_E645.EnvironmentUIScene);
					_E003 = this._E000;
					this._E002 = 2;
					break;
				}
				goto IL_0152;
			case 2u:
				if (this._E000.Succeed)
				{
					UnityEngine.Object.DestroyImmediate(_E005._temporaryCamera);
					UnityEngine.Object.DontDestroyOnLoad(MonoBehaviourSingleton<EnvironmentUI>.Instance.gameObject);
					this._E000 = _E14A.Manager._E009(_E645.LoginUIScene, LoadSceneMode.Additive);
					_E003 = this._E000;
					this._E002 = 3;
					break;
				}
				goto IL_0152;
			case 3u:
				if (!this._E000.Succeed)
				{
					goto IL_0152;
				}
				_E794._E001._E000 = GameSettings.Instance.Shared.Culture;
				UnityEngine.Object.DontDestroyOnLoad(MonoBehaviourSingleton<LoginUI>.Instance.gameObject);
				_E005._backEnd._E259(_E000);
				goto default;
			default:
				{
					return false;
				}
				IL_0152:
				UnityEngine.Debug.LogError(_E914._E000(36422) + this._E000.Error);
				MonoBehaviourSingleton<PreloaderUI>.Instance.ErrorUIScreen._E000(_E005.m__E001, this._E000.Error, _E001, 0f);
				this._E002 = -1;
				goto default;
			}
			return true;
		}

		[DebuggerHidden]
		public void Dispose()
		{
			this._E002 = -1;
		}

		[DebuggerHidden]
		public void Reset()
		{
			throw new NotSupportedException();
		}

		internal void _E000(string _E000)
		{
			if (_E000 != null && (_E000.Contains(_E914._E000(36390)) || _E000.Contains(_E914._E000(36394))))
			{
				MonoBehaviourSingleton<PreloaderUI>.Instance.ErrorUIScreen._E000(_E914._E000(36382), _E914._E000(36601), _E002, 0f);
			}
			else
			{
				_E005._E002(this._E001);
			}
		}

		internal void _E001()
		{
			_E005.StartCoroutine(_E005._E001(this._E001));
		}

		private static void _E002()
		{
			MonoBehaviourSingleton<PreloaderUI>.Instance.ErrorUIScreen.Close();
			Application.Quit();
		}
	}

	[CompilerGenerated]
	private sealed class _E5F3 : IEnumerator, IDisposable, IEnumerator<object>
	{
		internal _E622 _E000;

		internal Result<_E19B> _E001;

		internal _E50F _E002;

		internal int _E003;

		internal object _E004;

		internal MainApplication _E005;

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
				this._E000 = _E622._E000(_E005._backEnd.Session, _E14A.Manager);
				_E004 = this._E000;
				_E003 = 1;
				break;
			case 1u:
				if (this._E000.Succeed)
				{
					_E001 = default(Result<_E19B>);
					_E005._backEnd.Session._E282(_E000: false, _E000);
					goto case 2u;
				}
				UnityEngine.Debug.LogError(_E914._E000(36803) + this._E000.Error);
				MonoBehaviourSingleton<PreloaderUI>.Instance.ErrorUIScreen._E000(_E005.m__E001, this._E000.Error, _E005._E006, 0f);
				goto IL_0286;
			case 2u:
				if (!_E001.Complete)
				{
					_E004 = null;
					_E003 = 2;
					break;
				}
				if (_E001.Succeed)
				{
					_E547.GlobalTemplates = _E001.Value.Templates;
					if (MonoBehaviourSingleton<LoginUI>.Instantiated)
					{
						MonoBehaviourSingleton<LoginUI>.Instance.gameObject.SetActive(value: false);
					}
					_E005._E005(this._E000.SelectProfileResponse.notifier[_E914._E000(36611)], this._E000.SelectProfileResponse.notifier[_E914._E000(36612)]);
					_E002 = _E005._backEnd.Session.ActiveProfileStatus;
					if (_E002 != null)
					{
						MonoBehaviourSingleton<PreloaderUI>.Instance._E004(_E005._backEnd.Session.Profile, _E005._backEnd.Session.NdaFree);
						_E005._E009(_E002);
					}
					else
					{
						UnityEngine.Debug.LogError(_E914._E000(36849));
					}
					goto IL_0286;
				}
				UnityEngine.Debug.LogError(_E914._E000(36646));
				MonoBehaviourSingleton<PreloaderUI>.Instance.ErrorUIScreen._E000(_E005.m__E001, _E001.Error, _E005._E006, 0f);
				goto default;
			default:
				{
					return false;
				}
				IL_0286:
				_E003 = -1;
				goto default;
			}
			return true;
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

		internal void _E000(Result<_E19B> _E000)
		{
			_E001 = _E000;
		}
	}

	[CompilerGenerated]
	private sealed class _E5F4 : IEnumerator, IDisposable, IEnumerator<object>
	{
		internal MatchMakerSideSelectionScreen.ESideType _E000;

		internal _E18C._E18D _E001;

		internal string _E002;

		internal int _E003;

		internal int _E004;

		internal object _E005;

		internal MatchMakerSideSelectionScreen.ESideType _E006;

		internal _E18C._E18D _E007;

		internal string _E008;

		internal int _E009;

		internal MainApplication _E00A;

		private static Action _E00B;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return _E005;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _E005;
			}
		}

		public bool MoveNext()
		{
			uint num = (uint)_E004;
			_E004 = -1;
			switch (num)
			{
			case 0u:
				MonoBehaviourSingleton<MenuUI>.Instance.MatchmakerTimeHasCome._E000(_E00A._backEnd, this._E000, this._E001, _E000);
				_E005 = _E00A._E00D(this._E001.Scene, _E001);
				_E004 = 1;
				return true;
			case 1u:
				_E004 = -1;
				break;
			}
			return false;
		}

		[DebuggerHidden]
		public void Dispose()
		{
			_E004 = -1;
		}

		[DebuggerHidden]
		public void Reset()
		{
			throw new NotSupportedException();
		}

		private static void _E000()
		{
		}

		internal void _E001(string _E000)
		{
			if (string.IsNullOrEmpty(_E000))
			{
				_E00A.StartCoroutine(_E00A._E00F(_E002));
				return;
			}
			UnityEngine.Debug.LogError(_E914._E000(36775) + _E000);
			MonoBehaviourSingleton<PreloaderUI>.Instance.ErrorUIScreen._E000(_E00A.m__E001, _E000, _E003, 0f);
		}

		internal void _E002()
		{
			_E00A._E011(this._E001, this._E002, this._E003);
		}

		internal void _E003()
		{
			_E00A.StartCoroutine(_E00A._E015());
		}
	}

	[CompilerGenerated]
	private sealed class _E5F5 : IEnumerator, IDisposable, IEnumerator<object>
	{
		internal string _E000;

		internal int _E001;

		internal string _E002;

		internal bool _E003;

		internal MatchmakerTimeHasCome _E004;

		internal _E1A8 _E005;

		internal _E18C._E18D _E006;

		internal string _E007;

		internal EMatchingType _E008;

		internal MatchMakerSideSelectionScreen.ESideType _E009;

		internal _E63E _E00A;

		internal bool _E00B;

		internal _E17C _E00C;

		internal int _E00D;

		internal object _E00E;

		internal string _E00F;

		internal _E18C._E18D _E010;

		internal string _E011;

		internal EMatchingType _E012;

		internal MatchMakerSideSelectionScreen.ESideType _E013;

		internal MainApplication _E014;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return _E00E;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _E00E;
			}
		}

		public bool MoveNext()
		{
			uint num = (uint)_E00D;
			_E00D = -1;
			switch (num)
			{
			case 0u:
				UnityEngine.Debug.Log(_E914._E000(36756) + this._E000);
				UnityEngine.Debug.Log(_E914._E000(35955));
				this._E001 = -1;
				_E014._backEnd.Session._E27A(_E000);
				goto case 1u;
			case 1u:
				if (this._E001 == -1)
				{
					_E00E = null;
					_E00D = 1;
					break;
				}
				UnityEngine.Debug.Log(_E914._E000(35951));
				if (this._E001 == 0)
				{
					MonoBehaviourSingleton<PreloaderUI>.Instance.ErrorUIScreen._E000(_E014.m__E001, _E914._E000(35915)._E000(), _E001, 0f);
					goto default;
				}
				this._E002 = null;
				this._E003 = false;
				this._E004 = MonoBehaviourSingleton<MenuUI>.Instance.MatchmakerTimeHasCome;
				this._E005 = new _E1A8();
				UnityEngine.Debug.Log(_E914._E000(36091));
				UnityEngine.Debug.Log(_E914._E000(36055));
				_E00A = _E63E._E000(this._E004, _E014._backEnd, _E006, _E007, this._E000, _E008, _E009, _E002);
				_E00B = false;
				UnityEngine.Debug.Log(_E914._E000(36019));
				goto case 2u;
			case 2u:
				if (!_E00A.Completed || !this._E003)
				{
					_E00B = _E00A.Failed || (this._E003 && !string.IsNullOrEmpty(this._E002));
					if (!_E00B)
					{
						_E00E = null;
						_E00D = 2;
						break;
					}
				}
				_E00B = _E00A.Failed || (this._E003 && !string.IsNullOrEmpty(this._E002));
				UnityEngine.Debug.Log(_E914._E000(36015));
				if (_E00B)
				{
					UnityEngine.Debug.Log(_E914._E000(35979));
					if (!string.IsNullOrEmpty(this._E002))
					{
						UnityEngine.Debug.Log(_E914._E000(36199));
						MonoBehaviourSingleton<PreloaderUI>.Instance.ErrorUIScreen._E000(_E014.m__E001, this._E002, _E003, 0f);
					}
					else
					{
						UnityEngine.Debug.Log(_E914._E000(36163));
						this._E005._E000();
						this._E004.Close();
						_E014.StartCoroutine(_E014._E015());
					}
				}
				else
				{
					UnityEngine.Debug.Log(_E914._E000(36159));
					this._E004._E001(_E000: false);
					_E00C = _E00A.Result;
					_E014.StartCoroutine(_E014._E00F(_E004));
					_E00D = -1;
				}
				goto default;
			default:
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public void Dispose()
		{
			_E00D = -1;
		}

		[DebuggerHidden]
		public void Reset()
		{
			throw new NotSupportedException();
		}

		internal void _E000(bool _E000)
		{
			UnityEngine.Debug.Log(_E914._E000(36123));
			this._E001 = (_E000 ? 1 : 0);
		}

		internal void _E001()
		{
			_E014.StartCoroutine(_E014._E015());
		}

		internal void _E002(ResourceKey _E000)
		{
			_E014.StartCoroutine(_E014._E00D(_E000, _E005, this._E005));
		}

		internal void _E003()
		{
			this._E004.Close();
			_E014.StartCoroutine(_E014._E015());
		}

		internal void _E004()
		{
			_E014._E011(_E006, _E00C.IpAddress, _E00C.Port);
		}

		internal void _E005(string _E000)
		{
			if (string.IsNullOrEmpty(_E000))
			{
				UnityEngine.Debug.Log(_E914._E000(36343));
				this._E004._E002(_E914._E000(36307));
			}
			this._E002 = _E000;
			this._E003 = true;
		}
	}

	[CompilerGenerated]
	private sealed class _E5F6 : IEnumerator, IDisposable, IEnumerator<object>
	{
		internal ResourceKey _E000;

		internal MatchmakerTimeHasCome _E001;

		internal GameObject _E002;

		internal LocalGameWorld _E003;

		internal _E1A8 _E004;

		internal _E55A _E005;

		internal _E8D5 _E006;

		internal int _E007;

		internal object _E008;

		internal ResourceKey _E009;

		internal _E1A8 _E00A;

		internal _E8D5 _E00B;

		internal MainApplication _E00C;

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
				UnityEngine.Debug.Log(_E914._E000(36319) + this._E000.path + _E914._E000(54872) + this._E000.rcid);
				this._E001 = MonoBehaviourSingleton<MenuUI>.Instance.MatchmakerTimeHasCome;
				UnityEngine.Debug.Log(_E914._E000(36300));
				this._E001._E002(_E914._E000(36264));
				_E008 = null;
				_E007 = 1;
				break;
			case 1u:
				_E002 = new GameObject(_E914._E000(36225));
				_E003 = _E002.AddComponent<LocalGameWorld>();
				_E008 = _E003._E05E(_E00C.m__E002, new _E5D0<_E134>(_E000));
				_E007 = 2;
				break;
			case 2u:
				_E049<GameWorld>._E000(_E003);
				_E049<_E141>._E000(_E003);
				UnityEngine.Debug.Log(_E914._E000(36239));
				this._E001._E002(_E914._E000(33387));
				_E005 = _E14A.Manager._E007(this._E000, _E002: true, _E003: false, _E004: true, _E004, new _E5D0<float>(_E001));
				UnityEngine.Debug.Log(_E914._E000(33364));
				_E008 = _E005;
				_E007 = 3;
				break;
			case 3u:
				_E006(_E005.Error);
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

		internal void _E000(_E134 _E000)
		{
			this._E001._E002(_E000.Stage.ToString(), _E000.Progress);
		}

		internal void _E001(float _E000)
		{
			this._E001._E002(_E914._E000(33387), _E000);
		}
	}

	[CompilerGenerated]
	private sealed class _E5F7 : IEnumerator, IDisposable, IEnumerator<object>
	{
		internal MatchMakerSideSelectionScreen.ESideType _E000;

		internal _E18C._E18D _E001;

		internal bool _E002;

		internal int _E003;

		internal object _E004;

		internal MatchMakerSideSelectionScreen.ESideType _E005;

		internal _E18C._E18D _E006;

		internal bool _E007;

		internal MainApplication _E008;

		private static Action _E009;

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
			uint num = (uint)this._E003;
			this._E003 = -1;
			switch (num)
			{
			case 0u:
				MonoBehaviourSingleton<MenuUI>.Instance.MatchmakerTimeHasCome._E000(_E008._backEnd, this._E000, this._E001, _E000);
				_E004 = _E008._E00D(this._E001.Scene, _E001);
				this._E003 = 1;
				return true;
			case 1u:
				this._E003 = -1;
				break;
			}
			return false;
		}

		[DebuggerHidden]
		public void Dispose()
		{
			this._E003 = -1;
		}

		[DebuggerHidden]
		public void Reset()
		{
			throw new NotSupportedException();
		}

		private static void _E000()
		{
		}

		internal void _E001(string _E000)
		{
			if (string.IsNullOrEmpty(_E000))
			{
				_E008.StartCoroutine(_E008._E00F(_E002));
				return;
			}
			UnityEngine.Debug.LogError(_E914._E000(33328) + _E000);
			MonoBehaviourSingleton<PreloaderUI>.Instance.ErrorUIScreen._E000(_E008.m__E001, _E000, _E003, 0f);
		}

		internal void _E002()
		{
			_E008._E012(this._E001, this._E002);
		}

		internal void _E003()
		{
			_E008.StartCoroutine(_E008._E015());
		}
	}

	[CompilerGenerated]
	private sealed class _E5F8 : IEnumerator, IDisposable, IEnumerator<object>
	{
		internal MatchmakerTimeHasCome _E000;

		internal _E16D _E001;

		internal Action _E002;

		internal int _E003;

		internal object _E004;

		internal Action _E005;

		internal MainApplication _E006;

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
				UnityEngine.Debug.Log(_E914._E000(33299));
				this._E000 = MonoBehaviourSingleton<MenuUI>.Instance.MatchmakerTimeHasCome;
				this._E000._E002(_E914._E000(33287));
				_E001 = _E14A.Manager._E009(_E645.GameUIScene, LoadSceneMode.Additive);
				_E004 = _E001;
				_E003 = 1;
				return true;
			case 1u:
				UnityEngine.Debug.Log(_E914._E000(33529));
				if (_E001.Succeed)
				{
					UnityEngine.Debug.Log(_E914._E000(33517));
					_E006.m__E004._E000(MonoBehaviourSingleton<CommonUI>.Instance.MenuScreen);
					_E006.m__E004.enabled = false;
					UnityEngine.Object.DontDestroyOnLoad(MonoBehaviourSingleton<GameUI>.Instance.gameObject);
					UnityEngine.Debug.Log(_E914._E000(33473));
					_E002();
					UnityEngine.Debug.Log(_E914._E000(33461));
				}
				else
				{
					UnityEngine.Debug.Log(_E914._E000(33449));
					UnityEngine.Debug.LogError(_E914._E000(33437) + _E001.Error);
					MonoBehaviourSingleton<PreloaderUI>.Instance.ErrorUIScreen._E000(_E006.m__E001, _E001.Error, _E000, 0f);
					_E003 = -1;
				}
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

		internal void _E000()
		{
			UnityEngine.Debug.Log(_E914._E000(33662));
			_E006.StartCoroutine(_E006._E015());
		}
	}

	[CompilerGenerated]
	private sealed class _E5FA : IEnumerator, IDisposable, IEnumerator<object>
	{
		internal _E16D _E000;

		internal Profile._E514 _E001;

		internal _E18C._E18D _E002;

		internal ExitStatus _E003;

		internal TimeSpan _E004;

		internal int _E005;

		internal object _E006;

		internal _E18C._E18D _E007;

		internal ExitStatus _E008;

		internal TimeSpan _E009;

		internal MainApplication _E00A;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return _E006;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _E006;
			}
		}

		public bool MoveNext()
		{
			uint num = (uint)_E005;
			_E005 = -1;
			switch (num)
			{
			case 0u:
				UnityEngine.Object.DontDestroyOnLoad(MonoBehaviourSingleton<EnvironmentUI>.Instance.gameObject);
				this._E000 = _E14A.Manager._E009(_E645.SessionEndUIScene, LoadSceneMode.Additive);
				_E006 = this._E000;
				_E005 = 1;
				return true;
			case 1u:
				if (this._E000.Succeed)
				{
					this._E001 = null;
					if (_E00A._localGame)
					{
						this._E001 = _E00A._backEnd.Session.Profile.Stats;
					}
					MonoBehaviourSingleton<CommonUI>.Instance.InventoryScreen.Close();
					_E00A._backEnd.Session._E264(_E000);
				}
				else
				{
					UnityEngine.Debug.LogError(_E914._E000(33618) + this._E000.Error);
					MonoBehaviourSingleton<PreloaderUI>.Instance.ErrorUIScreen._E000(_E00A.m__E001, this._E000.Error, _E001, 0f);
				}
				_E005 = -1;
				break;
			}
			return false;
		}

		[DebuggerHidden]
		public void Dispose()
		{
			_E005 = -1;
		}

		[DebuggerHidden]
		public void Reset()
		{
			throw new NotSupportedException();
		}

		internal void _E000(Result<Profile[]> _E000)
		{
			if (_E00A._localGame)
			{
				_E00A._backEnd.Session.Profile.Stats = this._E001;
			}
			_E640._E000(MonoBehaviourSingleton<SessionEndUI>.Instance, _E00A._backEnd.Session.Profile, this._E002, _E003, _E004, _E002);
		}

		internal void _E001()
		{
			_E00A.StartCoroutine(_E00A._E015());
		}

		internal void _E002()
		{
			_E00A.StartCoroutine(_E00A._E015());
		}
	}

	[CompilerGenerated]
	private sealed class _E5FB : IEnumerator, IDisposable, IEnumerator<object>
	{
		internal GameWorld _E000;

		internal _E16D _E001;

		internal int _E002;

		internal object _E003;

		internal MainApplication _E004;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return _E003;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _E003;
			}
		}

		public bool MoveNext()
		{
			uint num = (uint)_E002;
			_E002 = -1;
			switch (num)
			{
			case 0u:
				if (_E049<GameWorld>.Instantiated)
				{
					this._E000 = _E049<GameWorld>.Instance;
					this._E000._E00C();
					_E049<GameWorld>._E001(_E049<GameWorld>.Instance);
					UnityEngine.Object.Destroy(this._E000.gameObject);
				}
				if (_E049<_E141>.Instantiated)
				{
					_E049<_E141>._E001(_E049<_E141>.Instance);
				}
				if (_E049<MenuUI>.Instantiated)
				{
					UnityEngine.Object.DestroyImmediate(MonoBehaviourSingleton<MenuUI>.Instance.EventSystem.gameObject);
					UnityEngine.Object.DestroyImmediate(MonoBehaviourSingleton<MenuUI>.Instance.gameObject);
				}
				if (_E049<CommonUI>.Instantiated)
				{
					MonoBehaviourSingleton<CommonUI>.Instance.InventoryScreen.Close();
				}
				_E001 = _E14A.Manager._E009(_E645.MenuUIScene);
				_E003 = _E001;
				_E002 = 1;
				return true;
			case 1u:
				if (_E001.Succeed)
				{
					_E004.m__E003.enabled = true;
					UnityEngine.Object.DontDestroyOnLoad(MonoBehaviourSingleton<MenuUI>.Instance.gameObject);
					UnityEngine.Object.DontDestroyOnLoad(MonoBehaviourSingleton<MenuUI>.Instance.EventSystem);
					_E004._E006();
				}
				else
				{
					UnityEngine.Debug.LogError(_E914._E000(33613) + _E001.Error);
					MonoBehaviourSingleton<PreloaderUI>.Instance.ErrorUIScreen._E000(_E004.m__E001, _E001.Error, _E000, 0f);
				}
				_E002 = -1;
				break;
			}
			return false;
		}

		[DebuggerHidden]
		public void Dispose()
		{
			_E002 = -1;
		}

		[DebuggerHidden]
		public void Reset()
		{
			throw new NotSupportedException();
		}

		internal void _E000()
		{
			_E004.StartCoroutine(_E004._E015());
		}
	}

	[CompilerGenerated]
	private sealed class _E5FC
	{
		internal Login _E000;

		internal _E62B _E001;

		internal MainApplication _E002;

		internal void _E000()
		{
			_E5EF._E003(this._E000);
			if (!_E049<_E758>.Instantiated)
			{
				_E049<_E758>._E000(new _E758());
			}
			this._E002._E004();
		}

		internal void _E001()
		{
			UnityEngine.Debug.LogError(_E914._E000(33580) + this._E001.Error);
			MonoBehaviourSingleton<PreloaderUI>.Instance.ErrorUIScreen._E000(this._E002.m__E001, this._E001.Error, delegate
			{
				this._E002._E002(_E000: false);
			}, 0f);
		}

		internal void _E002()
		{
			this._E002._E002(_E000: false);
		}
	}

	[CompilerGenerated]
	private sealed class _E5FD
	{
		internal _E16D _E000;

		internal MainApplication _E001;

		internal void _E000()
		{
			UnityEngine.Object.DontDestroyOnLoad(MonoBehaviourSingleton<CommonUI>.Instance.gameObject);
			this._E001.m__E004.Add(MonoBehaviourSingleton<CommonUI>.Instance.MenuScreen);
			this._E001.m__E004.Add(MonoBehaviourSingleton<CommonUI>.Instance.ReconnectionScreen);
			this._E001.m__E004.Add(MonoBehaviourSingleton<CommonUI>.Instance.InventoryScreen);
			this._E001.m__E004.Add(MonoBehaviourSingleton<CommonUI>.Instance.InventoryScreen._weaponModdingScreen);
			this._E001.m__E004.Add(MonoBehaviourSingleton<CommonUI>.Instance.SettingsScreen);
			this._E000 = _E14A.Manager._E009(_E645.MenuUIScene, LoadSceneMode.Additive);
			this._E000._E005 += delegate
			{
				UnityEngine.Debug.LogError(_E914._E000(33782) + this._E000.Error);
				MonoBehaviourSingleton<PreloaderUI>.Instance.ErrorUIScreen._E000(this._E001.m__E001, this._E000.Error, this._E001._E004, 0f);
			};
			this._E000._E004 += delegate
			{
				UnityEngine.Object.DontDestroyOnLoad(MonoBehaviourSingleton<MenuUI>.Instance.gameObject);
				UnityEngine.Object.DontDestroyOnLoad(MonoBehaviourSingleton<MenuUI>.Instance.EventSystem);
				this._E001.m__E004.Add(MonoBehaviourSingleton<MenuUI>.Instance.MatchMakerAcceptScreen);
				this._E001.m__E004.Add(MonoBehaviourSingleton<MenuUI>.Instance.MatchMakerSelectionLocationScreen);
				this._E001.m__E004.Add(MonoBehaviourSingleton<MenuUI>.Instance.MatchMakerSideSelectionScreen);
				this._E001.m__E004.Add(MonoBehaviourSingleton<MenuUI>.Instance.MatchmakerFinalCountdown);
				this._E001.m__E004.Add(MonoBehaviourSingleton<MenuUI>.Instance.MatchmakerOfflineRaid);
				this._E001.m__E004.Add(MonoBehaviourSingleton<MenuUI>.Instance.MatchmakerTimeHasCome);
				this._E001.m__E004.Add(MonoBehaviourSingleton<MenuUI>.Instance.TradersScreen);
				MonoBehaviourSingleton<MenuUI>.Instance.OperationQueueIndicator._E000(this._E001._backEnd.Session);
				this._E001._E006();
			};
		}

		internal void _E001()
		{
			UnityEngine.Debug.LogError(_E914._E000(33565) + this._E000.Error);
			MonoBehaviourSingleton<PreloaderUI>.Instance.ErrorUIScreen._E000(this._E001.m__E001, this._E000.Error, this._E001._E004, 0f);
		}

		internal void _E002()
		{
			UnityEngine.Debug.LogError(_E914._E000(33782) + this._E000.Error);
			MonoBehaviourSingleton<PreloaderUI>.Instance.ErrorUIScreen._E000(this._E001.m__E001, this._E000.Error, this._E001._E004, 0f);
		}

		internal void _E003()
		{
			UnityEngine.Object.DontDestroyOnLoad(MonoBehaviourSingleton<MenuUI>.Instance.gameObject);
			UnityEngine.Object.DontDestroyOnLoad(MonoBehaviourSingleton<MenuUI>.Instance.EventSystem);
			this._E001.m__E004.Add(MonoBehaviourSingleton<MenuUI>.Instance.MatchMakerAcceptScreen);
			this._E001.m__E004.Add(MonoBehaviourSingleton<MenuUI>.Instance.MatchMakerSelectionLocationScreen);
			this._E001.m__E004.Add(MonoBehaviourSingleton<MenuUI>.Instance.MatchMakerSideSelectionScreen);
			this._E001.m__E004.Add(MonoBehaviourSingleton<MenuUI>.Instance.MatchmakerFinalCountdown);
			this._E001.m__E004.Add(MonoBehaviourSingleton<MenuUI>.Instance.MatchmakerOfflineRaid);
			this._E001.m__E004.Add(MonoBehaviourSingleton<MenuUI>.Instance.MatchmakerTimeHasCome);
			this._E001.m__E004.Add(MonoBehaviourSingleton<MenuUI>.Instance.TradersScreen);
			MonoBehaviourSingleton<MenuUI>.Instance.OperationQueueIndicator._E000(this._E001._backEnd.Session);
			this._E001._E006();
		}
	}

	[CompilerGenerated]
	private sealed class _E5FE
	{
		internal _E628 _E000;

		internal MainApplication _E001;

		private static Action m__E002;

		internal void _E000()
		{
			this._E001.m__E004.Add(MonoBehaviourSingleton<MenuUI>.Instance.TradersScreen);
			this._E001.m__E004.Add(MonoBehaviourSingleton<MenuUI>.Instance.TradersScreen._traderScreensGroup);
			this._E001.m__E004.enabled = true;
			if (_E049<_E25D>.Instantiated)
			{
				_E049<_E25D>._E001(_E049<_E25D>.Instance);
			}
			_E049<_E25D>._E000(this._E000.Result);
			if (!_E049<_E4E2>.Instantiated)
			{
				_E049<_E4E2>._E000(new _E4E2
				{
					UsePools = false
				});
			}
			this._E001._backEnd.Session._E082(delegate(Result<_E19A> _E000)
			{
				if (_E049<_E136>.Instantiated)
				{
					_E049<_E136>._E001(_E049<_E136>.Instance);
				}
				_E049<_E136>._E000(_E000.Value.config);
				_E049<_E25D>.Instance._E002(_E000.Value.ItemPresets);
				_E12C._E000(_E000.Value.time);
				this._E001._backEnd.Session._E264(delegate(Result<Profile[]> result)
				{
					if (result.Succeed)
					{
						if (result.Value == null || result.Value.Length <= 0)
						{
							this._E001._E007();
						}
						else
						{
							this._E001.StartCoroutine(this._E001._E008());
						}
					}
					else
					{
						MonoBehaviourSingleton<PreloaderUI>.Instance.ErrorUIScreen._E000(string.Empty, _E914._E000(33712), delegate
						{
						}, 0f);
					}
				});
			});
		}

		internal void _E001()
		{
			UnityEngine.Debug.LogError(_E914._E000(33772) + this._E000.Error);
			MonoBehaviourSingleton<PreloaderUI>.Instance.ErrorUIScreen._E000(this._E001.m__E001, this._E000.Error, this._E001._E006, 0f);
		}

		internal void _E002(Result<_E19A> _E000)
		{
			if (_E049<_E136>.Instantiated)
			{
				_E049<_E136>._E001(_E049<_E136>.Instance);
			}
			_E049<_E136>._E000(_E000.Value.config);
			_E049<_E25D>.Instance._E002(_E000.Value.ItemPresets);
			_E12C._E000(_E000.Value.time);
			this._E001._backEnd.Session._E264(delegate(Result<Profile[]> result)
			{
				if (result.Succeed)
				{
					if (result.Value == null || result.Value.Length <= 0)
					{
						this._E001._E007();
					}
					else
					{
						this._E001.StartCoroutine(this._E001._E008());
					}
				}
				else
				{
					MonoBehaviourSingleton<PreloaderUI>.Instance.ErrorUIScreen._E000(string.Empty, _E914._E000(33712), delegate
					{
					}, 0f);
				}
			});
		}

		internal void _E003(Result<Profile[]> _E000)
		{
			if (_E000.Succeed)
			{
				if (_E000.Value == null || _E000.Value.Length <= 0)
				{
					this._E001._E007();
				}
				else
				{
					this._E001.StartCoroutine(this._E001._E008());
				}
			}
			else
			{
				MonoBehaviourSingleton<PreloaderUI>.Instance.ErrorUIScreen._E000(string.Empty, _E914._E000(33712), delegate
				{
				}, 0f);
			}
		}

		private static void _E004()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _E5FF
	{
		internal _E61B _E000;

		internal MainApplication _E001;

		internal void _E000()
		{
			this._E001.StartCoroutine(this._E001._E008());
		}

		internal void _E001()
		{
			UnityEngine.Debug.LogError(_E914._E000(32865) + this._E000.Error);
			MonoBehaviourSingleton<PreloaderUI>.Instance.ErrorUIScreen._E000(this._E001.m__E001, this._E000.Error, delegate
			{
				this._E001._E002(_E000: false);
			}, 0f);
		}

		internal void _E002()
		{
			this._E001._E002(_E000: false);
		}
	}

	[CompilerGenerated]
	private sealed class _E600
	{
		internal _E50F _E000;

		internal MainApplication _E001;
	}

	[CompilerGenerated]
	private sealed class _E601
	{
		internal _E18C._E18D _E000;

		internal MatchMakerSideSelectionScreen.ESideType _E001;

		internal _E600 _E002;

		internal MainApplication _E003;

		internal bool _E000(_E18C._E18D _E000)
		{
			return _E000.Id == this._E002._E000.location;
		}

		internal void _E001()
		{
			this._E003.StartCoroutine(this._E003._E00B(this._E002._E000.ip, this._E002._E000.port, this._E000, this._E001));
		}

		internal void _E002()
		{
			this._E003._backEnd.Session._E27E(delegate
			{
				this._E003._E00A();
			});
		}

		internal void _E003()
		{
			this._E003.StartCoroutine(this._E003._E001(_E000: true));
		}

		internal void _E004(string _E000)
		{
			this._E003._E00A();
		}
	}

	[CompilerGenerated]
	private sealed class _E602
	{
		internal bool _E000;

		internal _E62F _E001;

		internal MainApplication _E002;

		internal void _E000(bool _E000, bool _E001, bool _E002)
		{
			this._E002._localGame = _E000;
			this._E002._botsEnabled = _E001;
			this._E000 = _E002;
		}

		internal void _E001()
		{
			this._E002._E003();
		}

		internal void _E002()
		{
			MainApplication mainApplication = this._E002;
			IEnumerator routine;
			if (this._E002._localGame)
			{
				IEnumerator enumerator = this._E002._E00E(this._E001.ChosenLocation, this._E001.ChosenSide, this._E000);
				routine = enumerator;
			}
			else
			{
				routine = this._E002._E00C(this._E001.ChosenLocation, _E914._E000(32857), this._E001.GroupId, this._E001.MatchingType, this._E001.ChosenSide);
			}
			mainApplication.StartCoroutine(routine);
		}

		internal void _E003()
		{
			UnityEngine.Debug.LogError(_E914._E000(32838) + this._E001.Error);
			MonoBehaviourSingleton<PreloaderUI>.Instance.ErrorUIScreen._E000(this._E002.m__E001, this._E001.Error, delegate
			{
				this._E002._E00A();
			}, 0f);
		}

		internal void _E004()
		{
			this._E002._E00A();
		}
	}

	[CompilerGenerated]
	private sealed class _E603
	{
		internal _E18C._E18D _E000;

		internal string _E001;

		internal int _E002;

		internal MainApplication _E003;

		internal void _E000(Result<Profile[]> _E000)
		{
			UnityEngine.Debug.Log(_E914._E000(32804));
			if (_E000.Succeed && _E003._backEnd.Session.ActiveProfileStatus.status == EProfileStatus.Busy)
			{
				UnityEngine.Debug.Log(_E914._E000(32770));
				string id = _E003._backEnd.Session.Profile.Id;
				NetworkGame networkGame = NetworkGame._E000(_E003._backEnd, _E003._inputTree, MonoBehaviourSingleton<MenuUI>.Instance, MonoBehaviourSingleton<CommonUI>.Instance, MonoBehaviourSingleton<PreloaderUI>.Instance, MonoBehaviourSingleton<GameUI>.Instance, _E003.m__E003, this._E000, delegate
				{
					UnityEngine.Debug.Log(_E914._E000(32956));
					_E003.m__E003.enabled = false;
					MonoBehaviourSingleton<EnvironmentUI>.Instance.gameObject.SetActive(value: false);
					UnityEngine.Object.DestroyImmediate(MonoBehaviourSingleton<MenuUI>.Instance.gameObject);
				}, delegate(Result<ExitStatus, TimeSpan> result)
				{
					_E003._E013(this._E000, result);
				});
				UnityEngine.Debug.Log(_E914._E000(33016));
				NetworkGameSession networkGameSession = NetworkGameSession._E000(networkGame, id);
				HostTopology hostTopology = new HostTopology(_E443._E000(), 1);
				UnityEngine.Debug.Log(_E914._E000(32982));
				networkGameSession._E001(hostTopology, this._E001, this._E002);
			}
			else
			{
				_E003._E013(this._E000, new Result<ExitStatus, TimeSpan>
				{
					Error = _E914._E000(32972)
				});
			}
		}

		internal void _E001()
		{
			UnityEngine.Debug.Log(_E914._E000(32956));
			_E003.m__E003.enabled = false;
			MonoBehaviourSingleton<EnvironmentUI>.Instance.gameObject.SetActive(value: false);
			UnityEngine.Object.DestroyImmediate(MonoBehaviourSingleton<MenuUI>.Instance.gameObject);
		}

		internal void _E002(Result<ExitStatus, TimeSpan> _E000)
		{
			_E003._E013(this._E000, _E000);
		}
	}

	[CompilerGenerated]
	private sealed class _E604
	{
		private sealed class _E605
		{
			internal Result<ExitStatus, TimeSpan> _E000;

			internal _E604 _E001;

			internal void _E000(string _E000)
			{
				_E001._E001._E013(_E001._E000, this._E000);
			}
		}

		internal _E18C._E18D _E000;

		internal MainApplication _E001;

		internal void _E000(Result<ExitStatus, TimeSpan> _E000)
		{
			if (_E001._localGameSaveResults && _E000.Succeed)
			{
				_E001._backEnd.Session._E281(_E001._backEnd.Session.Profile, _E000.Value0, delegate
				{
					_E001._E013(this._E000, _E000);
				});
			}
			else
			{
				_E001._E013(this._E000, _E000);
			}
		}
	}

	[CompilerGenerated]
	private sealed class _E606
	{
		internal GameWorld _E000;

		internal Result<ExitStatus, TimeSpan> _E001;

		internal _E18C._E18D _E002;

		internal MainApplication _E003;

		internal void _E000()
		{
			if (MonoBehaviourSingleton<EnvironmentUI>.Instantiated)
			{
				UnityEngine.Object.Destroy(MonoBehaviourSingleton<EnvironmentUI>.Instance.gameObject);
			}
			UnityEngine.Object.Destroy(this._E000.gameObject);
			_E65E.Instance.Reset();
			if (_E049<BetterAudio>.Instantiated)
			{
				_E049<BetterAudio>._E001(_E049<BetterAudio>.Instance);
			}
			_E16D obj = _E14A.Manager._E009(_E645.EnvironmentUIScene);
			obj._E003 += delegate
			{
				UnityEngine.Object.Destroy(MonoBehaviourSingleton<GameUI>.Instance.gameObject);
				MainApplication mainApplication = _E003;
				IEnumerator routine;
				if (this._E001.Succeed)
				{
					IEnumerator enumerator = _E003._E014(_E002, this._E001.Value0, this._E001.Value1);
					routine = enumerator;
				}
				else
				{
					routine = _E003._E015();
				}
				mainApplication.StartCoroutine(routine);
			};
			MonoBehaviourSingleton<PreloaderUI>.Instance._E001(0.5f, -1f);
		}

		internal void _E001()
		{
			UnityEngine.Object.Destroy(MonoBehaviourSingleton<GameUI>.Instance.gameObject);
			MainApplication mainApplication = _E003;
			IEnumerator routine;
			if (this._E001.Succeed)
			{
				IEnumerator enumerator = _E003._E014(_E002, this._E001.Value0, this._E001.Value1);
				routine = enumerator;
			}
			else
			{
				routine = _E003._E015();
			}
			mainApplication.StartCoroutine(routine);
		}
	}

	[SerializeField]
	private bool _resetSettings;

	[SerializeField]
	private float _keepAliveDelay;

	[SerializeField]
	private bool _localGame;

	[SerializeField]
	private string _localGameDate;

	[SerializeField]
	private string _localGameTime;

	[SerializeField]
	private float _localGameTimeFactor = 1f;

	[SerializeField]
	[HideInInspector]
	private _E219 _localGameDateTime;

	[SerializeField]
	private bool _localGameSaveResults;

	[SerializeField]
	private string _version;

	[SerializeField]
	private bool _observerOnly;

	[SerializeField]
	private bool _botsEnabled;

	[SerializeField]
	private bool _developMode;

	[SerializeField]
	private Camera _temporaryCamera;

	private new string m__E000 = _E914._E000(35172);

	private string m__E001 = string.Empty;

	private _E4E1 m__E002;

	private AudioListener m__E003;

	private UIInputRoot m__E004;

	private int m__E005 = 4;

	private int m__E006;

	[CompilerGenerated]
	private static _E8D5 m__E007;

	private void OnValidate()
	{
		_E219._E002(ref _localGameDate, ref _localGameTime, ref _localGameTimeFactor, _E003: false);
	}

	protected override IEnumerator Start()
	{
		_E12D._E000(LoggerMode.Replace);
		yield return base.Start();
		_E04B obj = _E04B._E000();
		_E000(obj);
		this.m__E003 = base.gameObject.GetComponent<AudioListener>();
		if (this.m__E003 == null)
		{
			this.m__E003 = base.gameObject.AddComponent<AudioListener>();
		}
		this.m__E003.enabled = true;
		_E619 obj2 = _E619._E000(this, _resetSettings);
		yield return obj2;
		if (obj2.Succeed)
		{
			UiPools uiPools = base.gameObject.AddComponent<UiPools>();
			yield return uiPools._E000();
			Result<_E16C, InputTree> result = obj2.Result;
			string text = obj._E002(_E914._E000(36471), null);
			bool flag = !string.IsNullOrEmpty(text);
			Init(backEnd: _E67E._E001(_developMode, text, AsyncWorker, _E1C1._E000(_version, _E914._E000(4650), _E914._E000(4631), _E914._E000(4629)), this.m__E000, (string)null, 30f), assetsManager: result.Value0, inputTree: result.Value1);
			StartCoroutine(_E001(flag));
		}
		else
		{
			UnityEngine.Debug.LogError(_E914._E000(36473) + obj2.Error);
			MonoBehaviourSingleton<PreloaderUI>.Instance.ErrorUIScreen._E000(this.m__E001, obj2.Error, ((_E5F1)(object)this)._E000, 0f);
		}
	}

	private new void _E000(_E04B _E000)
	{
		string text = _E000._E002(_E5EF._E000(), null);
		if (text != null)
		{
			_E5EF._E004(text);
		}
		_E5F0 applicationConfig = _E125.ApplicationConfig;
		if (applicationConfig.IsConfigLoadedFromFile)
		{
			ObservedPlayer.UseFixedUpdate = applicationConfig.ObservedFix > 0;
			this.m__E000 = applicationConfig.BackendUrl;
			_version = applicationConfig.Version;
			this.m__E001 = applicationConfig.BuildVersion;
			_localGame = applicationConfig.LocalGame;
			_botsEnabled = applicationConfig.UsecBotCount > 0 || applicationConfig.SavageBotCount > 0;
			this.m__E005 = applicationConfig.UsecBotCount;
			this.m__E006 = applicationConfig.SavageBotCount;
			_localGameSaveResults = applicationConfig.SaveResuls;
			_resetSettings = applicationConfig.ResetSettings;
			Application.targetFrameRate = Math.Max(applicationConfig.TargetFrameRate, -1);
			this.m__E002 = _E4E1._E000(applicationConfig.AmmoPoolSize, applicationConfig.WeaponsPoolSize, applicationConfig.MagsPoolSize, applicationConfig.ItemsPoolSize, applicationConfig.PlayersPoolSize);
		}
		else
		{
			this.m__E002 = _E4E1.Default;
		}
		if (_localGame)
		{
			_localGameDateTime = _E219._E000(DateTime.UtcNow, ref _localGameDate, ref _localGameTime, ref _localGameTimeFactor);
		}
	}

	protected override void Init(_E16C assetsManager, InputTree inputTree, _E6A0 backEnd)
	{
		base.Init(assetsManager, inputTree, backEnd);
		this.m__E004 = base.gameObject.AddComponent<UIInputRoot>();
		this.m__E004.enabled = true;
		_inputTree.Add(this.m__E004);
	}

	private IEnumerator _E001(bool _E000)
	{
		_E16D obj = _E14A.Manager._E009(_E645.PreloaderUIScene);
		yield return obj;
		if (obj.Succeed)
		{
			obj = _E14A.Manager._E009(_E645.EnvironmentUIScene);
			yield return obj;
			if (obj.Succeed)
			{
				UnityEngine.Object.DestroyImmediate(_temporaryCamera);
				UnityEngine.Object.DontDestroyOnLoad(MonoBehaviourSingleton<EnvironmentUI>.Instance.gameObject);
				obj = _E14A.Manager._E009(_E645.LoginUIScene, LoadSceneMode.Additive);
				yield return obj;
				if (obj.Succeed)
				{
					_E794._E001._E000 = GameSettings.Instance.Shared.Culture;
					UnityEngine.Object.DontDestroyOnLoad(MonoBehaviourSingleton<LoginUI>.Instance.gameObject);
					_backEnd._E259(((_E5F2)(object)this)._E000);
					yield break;
				}
			}
		}
		UnityEngine.Debug.LogError(_E914._E000(36422) + obj.Error);
		MonoBehaviourSingleton<PreloaderUI>.Instance.ErrorUIScreen._E000(this.m__E001, obj.Error, ((_E5F2)(object)this)._E001, 0f);
	}

	private void _E002(bool _E000)
	{
		Login login = _E5EF._E002();
		_E62B obj = _E62B._E000(_backEnd, MonoBehaviourSingleton<LoginUI>.Instance, login, _E000);
		obj._E004 += delegate
		{
			_E5EF._E003(login);
			if (!_E049<_E758>.Instantiated)
			{
				_E049<_E758>._E000(new _E758());
			}
			_E004();
		};
		obj._E005 += delegate
		{
			UnityEngine.Debug.LogError(_E914._E000(33580) + obj.Error);
			MonoBehaviourSingleton<PreloaderUI>.Instance.ErrorUIScreen._E000(this.m__E001, obj.Error, delegate
			{
				_E002(_E000: false);
			}, 0f);
		};
	}

	private void _E003()
	{
		_backEnd._E25B(delegate(string _E000)
		{
			MonoBehaviourSingleton<PreloaderUI>.Instance._E003();
			if (MonoBehaviourSingleton<CommonUI>.Instantiated)
			{
				UnityEngine.Object.DestroyImmediate(MonoBehaviourSingleton<CommonUI>.Instance.gameObject);
			}
			if (MonoBehaviourSingleton<MenuUI>.Instantiated)
			{
				UnityEngine.Object.DestroyImmediate(MonoBehaviourSingleton<MenuUI>.Instance.gameObject);
			}
			MonoBehaviourSingleton<LoginUI>.Instance.gameObject.SetActive(value: true);
			if (_E000 == null)
			{
				_E002(_E000: false);
			}
		});
	}

	private void _E004()
	{
		_E16D obj = _E14A.Manager._E009(_E645.CommonUIScene);
		obj._E004 += delegate
		{
			UnityEngine.Object.DontDestroyOnLoad(MonoBehaviourSingleton<CommonUI>.Instance.gameObject);
			this.m__E004.Add(MonoBehaviourSingleton<CommonUI>.Instance.MenuScreen);
			this.m__E004.Add(MonoBehaviourSingleton<CommonUI>.Instance.ReconnectionScreen);
			this.m__E004.Add(MonoBehaviourSingleton<CommonUI>.Instance.InventoryScreen);
			this.m__E004.Add(MonoBehaviourSingleton<CommonUI>.Instance.InventoryScreen._weaponModdingScreen);
			this.m__E004.Add(MonoBehaviourSingleton<CommonUI>.Instance.SettingsScreen);
			obj = _E14A.Manager._E009(_E645.MenuUIScene, LoadSceneMode.Additive);
			obj._E005 += delegate
			{
				UnityEngine.Debug.LogError(_E914._E000(33782) + obj.Error);
				MonoBehaviourSingleton<PreloaderUI>.Instance.ErrorUIScreen._E000(this.m__E001, obj.Error, _E004, 0f);
			};
			obj._E004 += delegate
			{
				UnityEngine.Object.DontDestroyOnLoad(MonoBehaviourSingleton<MenuUI>.Instance.gameObject);
				UnityEngine.Object.DontDestroyOnLoad(MonoBehaviourSingleton<MenuUI>.Instance.EventSystem);
				this.m__E004.Add(MonoBehaviourSingleton<MenuUI>.Instance.MatchMakerAcceptScreen);
				this.m__E004.Add(MonoBehaviourSingleton<MenuUI>.Instance.MatchMakerSelectionLocationScreen);
				this.m__E004.Add(MonoBehaviourSingleton<MenuUI>.Instance.MatchMakerSideSelectionScreen);
				this.m__E004.Add(MonoBehaviourSingleton<MenuUI>.Instance.MatchmakerFinalCountdown);
				this.m__E004.Add(MonoBehaviourSingleton<MenuUI>.Instance.MatchmakerOfflineRaid);
				this.m__E004.Add(MonoBehaviourSingleton<MenuUI>.Instance.MatchmakerTimeHasCome);
				this.m__E004.Add(MonoBehaviourSingleton<MenuUI>.Instance.TradersScreen);
				MonoBehaviourSingleton<MenuUI>.Instance.OperationQueueIndicator._E000(_backEnd.Session);
				_E006();
			};
		};
		obj._E005 += delegate
		{
			UnityEngine.Debug.LogError(_E914._E000(33565) + obj.Error);
			MonoBehaviourSingleton<PreloaderUI>.Instance.ErrorUIScreen._E000(this.m__E001, obj.Error, _E004, 0f);
		};
	}

	private void _E005(string _E000, string _E001)
	{
		_E6C5 obj = new _E6C5(AsyncWorker);
		if (_E049<_E6D2>.Instantiated)
		{
			_E049<_E6D2>.Instance.Dispose();
			_E049<_E6D2>._E001(_E049<_E6D2>.Instance);
		}
		_E049<_E6D2>._E000(new _E6D2());
		_E049<_E6D2>.Instance._E000(obj, _backEnd.Session, _E000, _E001);
		MonoBehaviourSingleton<PreloaderUI>.Instance.NotifierView._E000(_E049<_E6D2>.Instance);
	}

	private void _E006()
	{
		_E049<GUISounds>.Instance._E002(new System.Random().Next(1, 3));
		_E628 obj = _E628._E000(_backEnd.Session);
		obj._E004 += delegate
		{
			this.m__E004.Add(MonoBehaviourSingleton<MenuUI>.Instance.TradersScreen);
			this.m__E004.Add(MonoBehaviourSingleton<MenuUI>.Instance.TradersScreen._traderScreensGroup);
			this.m__E004.enabled = true;
			if (_E049<_E25D>.Instantiated)
			{
				_E049<_E25D>._E001(_E049<_E25D>.Instance);
			}
			_E049<_E25D>._E000(obj.Result);
			if (!_E049<_E4E2>.Instantiated)
			{
				_E049<_E4E2>._E000(new _E4E2
				{
					UsePools = false
				});
			}
			_backEnd.Session._E082(delegate(Result<_E19A> _E000)
			{
				if (_E049<_E136>.Instantiated)
				{
					_E049<_E136>._E001(_E049<_E136>.Instance);
				}
				_E049<_E136>._E000(_E000.Value.config);
				_E049<_E25D>.Instance._E002(_E000.Value.ItemPresets);
				_E12C._E000(_E000.Value.time);
				_backEnd.Session._E264(delegate(Result<Profile[]> result)
				{
					if (result.Succeed)
					{
						if (result.Value == null || result.Value.Length <= 0)
						{
							_E007();
						}
						else
						{
							StartCoroutine(_E008());
						}
					}
					else
					{
						MonoBehaviourSingleton<PreloaderUI>.Instance.ErrorUIScreen._E000(string.Empty, _E914._E000(33712), delegate
						{
						}, 0f);
					}
				});
			});
		};
		obj._E005 += delegate
		{
			UnityEngine.Debug.LogError(_E914._E000(33772) + obj.Error);
			MonoBehaviourSingleton<PreloaderUI>.Instance.ErrorUIScreen._E000(this.m__E001, obj.Error, _E006, 0f);
		};
	}

	private void _E007()
	{
		MonoBehaviourSingleton<LoginUI>.Instance.ProfileLoadingScreen.Close();
		MonoBehaviourSingleton<EnvironmentUI>.Instance._E001();
		_E61B obj = _E61B._E000(_backEnd.Session, MonoBehaviourSingleton<LoginUI>.Instance, MonoBehaviourSingleton<EnvironmentUI>.Instance, _E14A.Manager);
		obj._E004 += delegate
		{
			StartCoroutine(_E008());
		};
		obj._E005 += delegate
		{
			UnityEngine.Debug.LogError(_E914._E000(32865) + obj.Error);
			MonoBehaviourSingleton<PreloaderUI>.Instance.ErrorUIScreen._E000(this.m__E001, obj.Error, delegate
			{
				_E002(_E000: false);
			}, 0f);
		};
	}

	private IEnumerator _E008()
	{
		_E622 obj = _E622._E000(_backEnd.Session, _E14A.Manager);
		yield return obj;
		if (obj.Succeed)
		{
			Result<_E19B> result = default(Result<_E19B>);
			_backEnd.Session._E282(_E000: false, ((_E5F3)(object)this)._E000);
			while (!result.Complete)
			{
				yield return null;
			}
			if (result.Succeed)
			{
				_E547.GlobalTemplates = result.Value.Templates;
				if (MonoBehaviourSingleton<LoginUI>.Instantiated)
				{
					MonoBehaviourSingleton<LoginUI>.Instance.gameObject.SetActive(value: false);
				}
				_E005(obj.SelectProfileResponse.notifier[_E914._E000(36611)], obj.SelectProfileResponse.notifier[_E914._E000(36612)]);
				_E50F activeProfileStatus = _backEnd.Session.ActiveProfileStatus;
				if (activeProfileStatus != null)
				{
					MonoBehaviourSingleton<PreloaderUI>.Instance._E004(_backEnd.Session.Profile, _backEnd.Session.NdaFree);
					_E009(activeProfileStatus);
				}
				else
				{
					UnityEngine.Debug.LogError(_E914._E000(36849));
				}
			}
			else
			{
				UnityEngine.Debug.LogError(_E914._E000(36646));
				MonoBehaviourSingleton<PreloaderUI>.Instance.ErrorUIScreen._E000(this.m__E001, result.Error, _E006, 0f);
			}
		}
		else
		{
			UnityEngine.Debug.LogError(_E914._E000(36803) + obj.Error);
			MonoBehaviourSingleton<PreloaderUI>.Instance.ErrorUIScreen._E000(this.m__E001, obj.Error, _E006, 0f);
		}
	}

	private void _E009(_E50F _E000)
	{
		if (_E000.status == EProfileStatus.Free)
		{
			_E00A();
		}
		else
		{
			if (_localGame)
			{
				return;
			}
			string gameMode = _E000.gameMode;
			MatchMakerSideSelectionScreen.ESideType eSideType = (_E000.savage ? MatchMakerSideSelectionScreen.ESideType.Savage : MatchMakerSideSelectionScreen.ESideType.Pmc);
			_E18C._E18D obj = _backEnd.Session.LocationSettings.locations.Values.SingleOrDefault((_E18C._E18D obj2) => obj2.Id == _E000.location);
			if (obj != null)
			{
				switch (_E000.status)
				{
				case EProfileStatus.Busy:
					_E00A(ReconnectionScreen._E000(_backEnd.Session.Profile, null, delegate
					{
						StartCoroutine(_E00B(_E000.ip, _E000.port, obj, eSideType));
					}, delegate
					{
						_backEnd.Session._E27E(delegate
						{
							_E00A();
						});
					}, obj, eSideType));
					return;
				case EProfileStatus.MatchWait:
					MonoBehaviourSingleton<CommonUI>.Instance.MenuScreen.Close();
					StartCoroutine(_E00C(obj, gameMode, string.Empty, EMatchingType.Single, eSideType));
					return;
				}
				UnityEngine.Debug.LogError(_E914._E000(35137) + _E000.status);
			}
			else
			{
				UnityEngine.Debug.LogError(_E914._E000(35129));
			}
			MonoBehaviourSingleton<PreloaderUI>.Instance.ErrorUIScreen._E000(this.m__E001, _E914._E000(35086), delegate
			{
				StartCoroutine(_E001(_E000: true));
			}, 0f);
		}
	}

	private void _E00A(Action _E000 = null)
	{
		bool flag = false;
		_E62F obj = _E62F._E000(_backEnd, this.m__E001, MonoBehaviourSingleton<EnvironmentUI>.Instance, MonoBehaviourSingleton<MenuUI>.Instance, MonoBehaviourSingleton<CommonUI>.Instance, delegate(bool localGame, bool _E001, bool _E002)
		{
			_localGame = localGame;
			_botsEnabled = _E001;
			flag = _E002;
		}, delegate
		{
			_E003();
		});
		obj._E001(_E000);
		obj._E004 += delegate
		{
			MainApplication mainApplication = this;
			IEnumerator routine;
			if (_localGame)
			{
				IEnumerator enumerator = _E00E(obj.ChosenLocation, obj.ChosenSide, flag);
				routine = enumerator;
			}
			else
			{
				routine = _E00C(obj.ChosenLocation, _E914._E000(32857), obj.GroupId, obj.MatchingType, obj.ChosenSide);
			}
			mainApplication.StartCoroutine(routine);
		};
		obj._E005 += delegate
		{
			UnityEngine.Debug.LogError(_E914._E000(32838) + obj.Error);
			MonoBehaviourSingleton<PreloaderUI>.Instance.ErrorUIScreen._E000(this.m__E001, obj.Error, delegate
			{
				_E00A();
			}, 0f);
		};
	}

	private IEnumerator _E00B(string _E000, int _E001, _E18C._E18D _E002, MatchMakerSideSelectionScreen.ESideType _E003)
	{
		MonoBehaviourSingleton<MenuUI>.Instance.MatchmakerTimeHasCome._E000(_backEnd, _E003, _E002, (Action)_E5F4._E000);
		yield return _E00D(_E002.Scene, ((_E5F4)(object)this)._E001);
	}

	private IEnumerator _E00C(_E18C._E18D _E000, string _E001, string _E002, EMatchingType _E003, MatchMakerSideSelectionScreen.ESideType _E004)
	{
		UnityEngine.Debug.Log(_E914._E000(36756) + _E002);
		UnityEngine.Debug.Log(_E914._E000(35955));
		int num = -1;
		_backEnd.Session._E27A(((_E5F5)(object)this)._E000);
		while (num == -1)
		{
			yield return null;
		}
		UnityEngine.Debug.Log(_E914._E000(35951));
		if (num == 0)
		{
			MonoBehaviourSingleton<PreloaderUI>.Instance.ErrorUIScreen._E000(this.m__E001, _E914._E000(35915)._E000(), ((_E5F5)(object)this)._E001, 0f);
			yield break;
		}
		string text = null;
		bool flag = false;
		MatchmakerTimeHasCome matchmakerTimeHasCome = MonoBehaviourSingleton<MenuUI>.Instance.MatchmakerTimeHasCome;
		_E1A8 obj = new _E1A8();
		UnityEngine.Debug.Log(_E914._E000(36091));
		UnityEngine.Debug.Log(_E914._E000(36055));
		_E63E obj2 = _E63E._E000(matchmakerTimeHasCome, _backEnd, _E000, _E001, _E002, _E003, _E004, ((_E5F5)(object)this)._E002);
		bool flag2 = false;
		UnityEngine.Debug.Log(_E914._E000(36019));
		while ((!obj2.Completed || !flag) && !obj2.Failed && (!flag || string.IsNullOrEmpty(text)))
		{
			yield return null;
		}
		flag2 = obj2.Failed || (flag && !string.IsNullOrEmpty(text));
		UnityEngine.Debug.Log(_E914._E000(36015));
		if (flag2)
		{
			UnityEngine.Debug.Log(_E914._E000(35979));
			if (!string.IsNullOrEmpty(text))
			{
				UnityEngine.Debug.Log(_E914._E000(36199));
				MonoBehaviourSingleton<PreloaderUI>.Instance.ErrorUIScreen._E000(this.m__E001, text, ((_E5F5)(object)this)._E003, 0f);
				yield break;
			}
			UnityEngine.Debug.Log(_E914._E000(36163));
			obj._E000();
			matchmakerTimeHasCome.Close();
			StartCoroutine(_E015());
		}
		else
		{
			UnityEngine.Debug.Log(_E914._E000(36159));
			matchmakerTimeHasCome._E001(_E000: false);
			_E17C result = obj2.Result;
			StartCoroutine(_E00F(((_E5F5)(object)this)._E004));
		}
	}

	private IEnumerator _E00D(ResourceKey _E000, _E8D5 _E001, _E1A8 _E002 = null)
	{
		UnityEngine.Debug.Log(_E914._E000(36319) + _E000.path + _E914._E000(54872) + _E000.rcid);
		MatchmakerTimeHasCome matchmakerTimeHasCome = MonoBehaviourSingleton<MenuUI>.Instance.MatchmakerTimeHasCome;
		UnityEngine.Debug.Log(_E914._E000(36300));
		matchmakerTimeHasCome._E002(_E914._E000(36264));
		yield return null;
		GameObject gameObject = new GameObject(_E914._E000(36225));
		LocalGameWorld localGameWorld = gameObject.AddComponent<LocalGameWorld>();
		yield return localGameWorld._E05E(this.m__E002, new _E5D0<_E134>(((_E5F6)(object)this)._E000));
		_E049<GameWorld>._E000(localGameWorld);
		_E049<_E141>._E000(localGameWorld);
		UnityEngine.Debug.Log(_E914._E000(36239));
		matchmakerTimeHasCome._E002(_E914._E000(33387));
		_E55A obj = _E14A.Manager._E007(_E000, _E002: true, _E003: false, _E004: true, _E002, new _E5D0<float>(((_E5F6)(object)this)._E001));
		UnityEngine.Debug.Log(_E914._E000(33364));
		yield return obj;
		_E001(obj.Error);
	}

	private IEnumerator _E00E(_E18C._E18D _E000, MatchMakerSideSelectionScreen.ESideType _E001, bool _E002)
	{
		MonoBehaviourSingleton<MenuUI>.Instance.MatchmakerTimeHasCome._E000(_backEnd, _E001, _E000, (Action)_E5F7._E000);
		yield return _E00D(_E000.Scene, ((_E5F7)(object)this)._E001);
	}

	private IEnumerator _E00F(Action _E000)
	{
		UnityEngine.Debug.Log(_E914._E000(33299));
		MatchmakerTimeHasCome matchmakerTimeHasCome = MonoBehaviourSingleton<MenuUI>.Instance.MatchmakerTimeHasCome;
		matchmakerTimeHasCome._E002(_E914._E000(33287));
		_E16D obj = _E14A.Manager._E009(_E645.GameUIScene, LoadSceneMode.Additive);
		yield return obj;
		UnityEngine.Debug.Log(_E914._E000(33529));
		if (obj.Succeed)
		{
			UnityEngine.Debug.Log(_E914._E000(33517));
			this.m__E004._E000(MonoBehaviourSingleton<CommonUI>.Instance.MenuScreen);
			this.m__E004.enabled = false;
			UnityEngine.Object.DontDestroyOnLoad(MonoBehaviourSingleton<GameUI>.Instance.gameObject);
			UnityEngine.Debug.Log(_E914._E000(33473));
			_E000();
			UnityEngine.Debug.Log(_E914._E000(33461));
		}
		else
		{
			UnityEngine.Debug.Log(_E914._E000(33449));
			UnityEngine.Debug.LogError(_E914._E000(33437) + obj.Error);
			MonoBehaviourSingleton<PreloaderUI>.Instance.ErrorUIScreen._E000(this.m__E001, obj.Error, ((_E5F8)(object)this)._E000, 0f);
		}
	}

	private IEnumerator _E010(_E18C._E18D _E000)
	{
		yield return _E14A.Manager._E009(_E645.EmptyScene);
		MonoBehaviourSingleton<EnvironmentUI>.Instance.gameObject.SetActive(value: false);
		UnityEngine.Object.DestroyImmediate(MonoBehaviourSingleton<MenuUI>.Instance.gameObject);
		_E013(_E000, new Result<ExitStatus, TimeSpan>(ExitStatus.Killed, new TimeSpan(0, 0, UnityEngine.Random.Range(1, 10), UnityEngine.Random.Range(0, 60))));
	}

	private void _E011(_E18C._E18D _E000, string _E001, int _E002)
	{
		UnityEngine.Debug.Log(_E914._E000(35310));
		_E049<GUISounds>.Instance._E003();
		MatchmakerTimeHasCome matchmakerTimeHasCome = MonoBehaviourSingleton<MenuUI>.Instance.MatchmakerTimeHasCome;
		matchmakerTimeHasCome._E002(_E914._E000(35268));
		UnityEngine.Debug.Log(_E914._E000(35232));
		_backEnd.Session._E264(delegate(Result<Profile[]> result)
		{
			UnityEngine.Debug.Log(_E914._E000(32804));
			if (result.Succeed && _backEnd.Session.ActiveProfileStatus.status == EProfileStatus.Busy)
			{
				UnityEngine.Debug.Log(_E914._E000(32770));
				string id = _backEnd.Session.Profile.Id;
				NetworkGame networkGame = NetworkGame._E000(_backEnd, _inputTree, MonoBehaviourSingleton<MenuUI>.Instance, MonoBehaviourSingleton<CommonUI>.Instance, MonoBehaviourSingleton<PreloaderUI>.Instance, MonoBehaviourSingleton<GameUI>.Instance, this.m__E003, _E000, delegate
				{
					UnityEngine.Debug.Log(_E914._E000(32956));
					this.m__E003.enabled = false;
					MonoBehaviourSingleton<EnvironmentUI>.Instance.gameObject.SetActive(value: false);
					UnityEngine.Object.DestroyImmediate(MonoBehaviourSingleton<MenuUI>.Instance.gameObject);
				}, delegate(Result<ExitStatus, TimeSpan> result2)
				{
					_E013(_E000, result2);
				});
				UnityEngine.Debug.Log(_E914._E000(33016));
				NetworkGameSession networkGameSession = NetworkGameSession._E000(networkGame, id);
				HostTopology hostTopology = new HostTopology(_E443._E000(), 1);
				UnityEngine.Debug.Log(_E914._E000(32982));
				networkGameSession._E001(hostTopology, _E001, _E002);
			}
			else
			{
				_E013(_E000, new Result<ExitStatus, TimeSpan>
				{
					Error = _E914._E000(32972)
				});
			}
		});
	}

	private void _E012(_E18C._E18D _E000, bool _E001)
	{
		_E049<GUISounds>.Instance._E003();
		MatchmakerTimeHasCome matchmakerTimeHasCome = MonoBehaviourSingleton<MenuUI>.Instance.MatchmakerTimeHasCome;
		matchmakerTimeHasCome._E002(_E914._E000(35230)._E000());
		LocalGame localGame = LocalGame._E000(_inputTree, _backEnd.Session.Profile, _localGameDateTime, this.m__E005, this.m__E006, _botsEnabled, MonoBehaviourSingleton<MenuUI>.Instance, MonoBehaviourSingleton<CommonUI>.Instance, MonoBehaviourSingleton<PreloaderUI>.Instance, MonoBehaviourSingleton<GameUI>.Instance, _E000, _E001, delegate(Result<ExitStatus, TimeSpan> result)
		{
			if (_localGameSaveResults && result.Succeed)
			{
				_backEnd.Session._E281(_backEnd.Session.Profile, result.Value0, delegate
				{
					_E013(_E000, result);
				});
			}
			else
			{
				_E013(_E000, result);
			}
		});
		this.m__E003.enabled = false;
		localGame._E002(5, _botsEnabled, EPlayerSide.Savage, _E000.waves, delegate
		{
			MonoBehaviourSingleton<EnvironmentUI>.Instance.gameObject.SetActive(value: false);
			UnityEngine.Object.DestroyImmediate(MonoBehaviourSingleton<MenuUI>.Instance.gameObject);
		});
	}

	private void _E013(_E18C._E18D _E000, Result<ExitStatus, TimeSpan> _E001)
	{
		this.m__E003.enabled = true;
		GameWorld instance = _E049<GameWorld>.Instance;
		instance._E00C();
		_E049<GameWorld>._E001(instance);
		_E049<_E141>._E001(instance);
		if (MonoBehaviourSingleton<MenuUI>.Instantiated)
		{
			UnityEngine.Object.Destroy(MonoBehaviourSingleton<MenuUI>.Instance.gameObject);
		}
		MonoBehaviourSingleton<PreloaderUI>.Instance._E000(1f, 1f, delegate
		{
			if (MonoBehaviourSingleton<EnvironmentUI>.Instantiated)
			{
				UnityEngine.Object.Destroy(MonoBehaviourSingleton<EnvironmentUI>.Instance.gameObject);
			}
			UnityEngine.Object.Destroy(instance.gameObject);
			_E65E.Instance.Reset();
			if (_E049<BetterAudio>.Instantiated)
			{
				_E049<BetterAudio>._E001(_E049<BetterAudio>.Instance);
			}
			_E16D obj = _E14A.Manager._E009(_E645.EnvironmentUIScene);
			obj._E003 += delegate
			{
				UnityEngine.Object.Destroy(MonoBehaviourSingleton<GameUI>.Instance.gameObject);
				MainApplication mainApplication = this;
				IEnumerator routine;
				if (_E001.Succeed)
				{
					IEnumerator enumerator = _E014(_E000, _E001.Value0, _E001.Value1);
					routine = enumerator;
				}
				else
				{
					routine = _E015();
				}
				mainApplication.StartCoroutine(routine);
			};
			MonoBehaviourSingleton<PreloaderUI>.Instance._E001(0.5f, -1f);
		});
	}

	private IEnumerator _E014(_E18C._E18D _E000, ExitStatus _E001, TimeSpan _E002)
	{
		UnityEngine.Object.DontDestroyOnLoad(MonoBehaviourSingleton<EnvironmentUI>.Instance.gameObject);
		_E16D obj = _E14A.Manager._E009(_E645.SessionEndUIScene, LoadSceneMode.Additive);
		yield return obj;
		if (obj.Succeed)
		{
			Profile._E514 obj2 = null;
			if (_localGame)
			{
				obj2 = _backEnd.Session.Profile.Stats;
			}
			MonoBehaviourSingleton<CommonUI>.Instance.InventoryScreen.Close();
			_backEnd.Session._E264(((_E5FA)(object)this)._E000);
		}
		else
		{
			UnityEngine.Debug.LogError(_E914._E000(33618) + obj.Error);
			MonoBehaviourSingleton<PreloaderUI>.Instance.ErrorUIScreen._E000(this.m__E001, obj.Error, ((_E5FA)(object)this)._E001, 0f);
		}
	}

	private IEnumerator _E015()
	{
		if (_E049<GameWorld>.Instantiated)
		{
			GameWorld instance = _E049<GameWorld>.Instance;
			instance._E00C();
			_E049<GameWorld>._E001(_E049<GameWorld>.Instance);
			UnityEngine.Object.Destroy(instance.gameObject);
		}
		if (_E049<_E141>.Instantiated)
		{
			_E049<_E141>._E001(_E049<_E141>.Instance);
		}
		if (_E049<MenuUI>.Instantiated)
		{
			UnityEngine.Object.DestroyImmediate(MonoBehaviourSingleton<MenuUI>.Instance.EventSystem.gameObject);
			UnityEngine.Object.DestroyImmediate(MonoBehaviourSingleton<MenuUI>.Instance.gameObject);
		}
		if (_E049<CommonUI>.Instantiated)
		{
			MonoBehaviourSingleton<CommonUI>.Instance.InventoryScreen.Close();
		}
		_E16D obj = _E14A.Manager._E009(_E645.MenuUIScene);
		yield return obj;
		if (obj.Succeed)
		{
			this.m__E003.enabled = true;
			UnityEngine.Object.DontDestroyOnLoad(MonoBehaviourSingleton<MenuUI>.Instance.gameObject);
			UnityEngine.Object.DontDestroyOnLoad(MonoBehaviourSingleton<MenuUI>.Instance.EventSystem);
			_E006();
		}
		else
		{
			UnityEngine.Debug.LogError(_E914._E000(33613) + obj.Error);
			MonoBehaviourSingleton<PreloaderUI>.Instance.ErrorUIScreen._E000(this.m__E001, obj.Error, ((_E5FB)(object)this)._E000, 0f);
		}
	}

	protected override void ShowConsole()
	{
		Console = MonoBehaviourSingleton<PreloaderUI>.Instance.Console;
		Console._E006(delegate
		{
			Console._E007();
			Console = null;
		}, delegate(bool _E000)
		{
			_localGame = _E000;
		});
	}

	[CompilerGenerated]
	private void _E016(string _E000)
	{
		MonoBehaviourSingleton<PreloaderUI>.Instance._E003();
		if (MonoBehaviourSingleton<CommonUI>.Instantiated)
		{
			UnityEngine.Object.DestroyImmediate(MonoBehaviourSingleton<CommonUI>.Instance.gameObject);
		}
		if (MonoBehaviourSingleton<MenuUI>.Instantiated)
		{
			UnityEngine.Object.DestroyImmediate(MonoBehaviourSingleton<MenuUI>.Instance.gameObject);
		}
		MonoBehaviourSingleton<LoginUI>.Instance.gameObject.SetActive(value: true);
		if (_E000 == null)
		{
			_E002(_E000: false);
		}
	}

	[CompilerGenerated]
	private static void _E017(string _E000)
	{
		MonoBehaviourSingleton<EnvironmentUI>.Instance.gameObject.SetActive(value: false);
		UnityEngine.Object.DestroyImmediate(MonoBehaviourSingleton<MenuUI>.Instance.gameObject);
	}

	[CompilerGenerated]
	private void _E018()
	{
		Console._E007();
		Console = null;
	}

	[CompilerGenerated]
	private void _E019(bool _E000)
	{
		_localGame = _E000;
	}
}
