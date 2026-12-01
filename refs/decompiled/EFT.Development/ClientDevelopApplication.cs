using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Comfort.Common;
using UnityEngine;
using UnityEngine.Networking;

namespace EFT.Development;

public sealed class ClientDevelopApplication : ClientApplication
{
	[CompilerGenerated]
	private sealed class _E5E7 : IEnumerator, IDisposable, IEnumerator<object>
	{
		internal string _E000;

		internal HostTopology _E001;

		internal int _E002;

		internal object _E003;

		internal ClientDevelopApplication _E004;

		private static _E8D5 _E005;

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
			int num = _E002;
			_E002 = -1;
			if (num == 0)
			{
				this._E000 = _E914._E000(35781);
				if (_E004._observerOnly)
				{
					_E6C3._E005(_E004._mainCamera);
					_E004.m__E000 = DevelopClient._E001(this._E000);
					_E004.m__E000.gameObject.name = _E914._E000(35788);
				}
				else
				{
					_E004._mainCamera.enabled = false;
					_E004.m__E000 = DevelopClient._E000(this._E000, _E004._inputTree);
					_E004.m__E000.gameObject.name = _E914._E000(35748);
				}
				_E001 = new HostTopology(_E443._E000(), 1);
				_E004.m__E000._E002(_E001, _E004._address, _E004._port, _E000);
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

		private static void _E000(string _E000)
		{
		}
	}

	[SerializeField]
	private bool _resetSettings = true;

	[SerializeField]
	private float _keepAliveDelay;

	[SerializeField]
	private string _address = _E914._E000(35822);

	[SerializeField]
	private int _port = 7777;

	[SerializeField]
	private string _profileId;

	[SerializeField]
	private bool _observerOnly;

	[SerializeField]
	private Camera _mainCamera;

	private new DevelopClient m__E000;

	protected override IEnumerator Start()
	{
		if (string.IsNullOrEmpty(_profileId))
		{
			_profileId = Guid.NewGuid().ToString();
		}
		yield return base.Start();
		_E619 obj = _E619._E000(this, _resetSettings);
		yield return obj;
		if (obj.Succeed)
		{
			Result<_E16C, InputTree> result = obj.Result;
			Init(backEnd: _E694._E001(AsyncWorker, _profileId, _address, _port), assetsManager: result.Value0, inputTree: result.Value1);
			_E000();
		}
		else
		{
			_E003(obj.Error);
		}
	}

	private new void _E000()
	{
		_backEnd._E25A(_E914._E000(35796), _E914._E000(35806), delegate(Result<_E6A1, _E6B4, double> _E000)
		{
			if (_E000.Succeed)
			{
				StartCoroutine(_E001());
			}
			else
			{
				_E003(_E000.Error);
			}
		});
	}

	private IEnumerator _E001()
	{
		_E628 obj = _E628._E000(_backEnd.Session);
		yield return obj;
		if (obj.Succeed)
		{
			_E049<_E25D>._E000(obj.Result);
			GameObject gameObject = new GameObject(typeof(_E141).Name);
			gameObject.transform.SetParent(base.transform);
			LocalGameWorld localGameWorld = gameObject.AddComponent<LocalGameWorld>();
			_E049<GameWorld>._E000(localGameWorld);
			_E049<_E141>._E000(localGameWorld);
			yield return localGameWorld._E05E(_E4E1.Default);
			StartCoroutine(_E002());
		}
		else
		{
			_E003(obj.Error);
		}
	}

	private IEnumerator _E002()
	{
		string text = _E914._E000(35781);
		if (_observerOnly)
		{
			_E6C3._E005(_mainCamera);
			this.m__E000 = DevelopClient._E001(text);
			this.m__E000.gameObject.name = _E914._E000(35788);
		}
		else
		{
			_mainCamera.enabled = false;
			this.m__E000 = DevelopClient._E000(text, _inputTree);
			this.m__E000.gameObject.name = _E914._E000(35748);
		}
		HostTopology hostTopology = new HostTopology(_E443._E000(), 1);
		this.m__E000._E002(hostTopology, _address, _port, (_E8D5)(object)_E5E7._E000);
		yield break;
	}

	private void _E003(string _E000)
	{
		throw new NotImplementedException();
	}

	[CompilerGenerated]
	private void _E004(Result<_E6A1, _E6B4, double> _E000)
	{
		if (_E000.Succeed)
		{
			StartCoroutine(_E001());
		}
		else
		{
			_E003(_E000.Error);
		}
	}
}
