using System;
using System.Runtime.CompilerServices;
using ComponentAce.Compression.Libs.zlib;
using UnityEngine;
using UnityEngine.Networking;

namespace EFT;

internal sealed class NetworkGameSession : AbstractGameSession, _E6EE._E6EF, _E6F3
{
	private new _E6EE m__E000;

	private _E6F2 m__E001;

	[CompilerGenerated]
	private new bool m__E002;

	[CompilerGenerated]
	private new NetworkClient m__E003;

	public bool ObserveOnly
	{
		[CompilerGenerated]
		get
		{
			return this.m__E002;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E002 = value;
		}
	}

	public NetworkClient NetworkClient
	{
		[CompilerGenerated]
		get
		{
			return this.m__E003;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E003 = value;
		}
	}

	public bool HasAuthority
	{
		get
		{
			NetworkIdentity component = GetComponent<NetworkIdentity>();
			Debug.LogFormat(_E914._E000(41177), component.hasAuthority, component.localPlayerAuthority);
			return component.hasAuthority;
		}
	}

	void _E6EE._E6EF._E296(NetworkConnection _E000)
	{
		base.Connection = _E000;
		_E003();
	}

	void _E6EE._E6EF._E297(NetworkConnection _E000)
	{
		base.Connection = null;
		this.m__E000._E004();
		this.m__E001._E29F();
	}

	void _E6F3._E2AB()
	{
		((AbstractGameSession)this)._E007();
	}

	void _E6F3._E2AC()
	{
		Debug.Log(_E914._E000(41058));
		_E008();
	}

	void _E6F3._E2AD()
	{
		Debug.Log(_E914._E000(41027));
		_E009();
	}

	void _E6F3._E2AE()
	{
		Debug.Log(_E914._E000(41002));
		_E00A();
	}

	void _E6F3._E0B7()
	{
		Debug.Log(_E914._E000(40969));
		_E00B();
	}

	internal new static NetworkGameSession _E000(NetworkGame _E000, string _E001)
	{
		string text = string.Format(_E914._E000(41195), _E001);
		NetworkGameSession networkGameSession = AbstractGameSession._E000<NetworkGameSession>(_E000.gameObject.transform, text, _E001);
		networkGameSession.NetworkClient = new NetworkClient();
		networkGameSession.NetworkClient.RegisterHandler(147, networkGameSession._E004);
		networkGameSession.m__E000 = _E6EE._E000(networkGameSession);
		networkGameSession.m__E001 = _E000;
		networkGameSession.ObserveOnly = false;
		return networkGameSession;
	}

	internal void _E001(HostTopology _E000, string _E001, int _E002)
	{
		this.m__E000._E002(_E000, _E001, _E002);
	}

	internal void _E002(HostTopology _E000, string _E001, int _E002, int _E003, float _E004)
	{
		this.m__E000._E003(_E000, _E001, _E002, _E003, _E004);
	}

	private void _E003()
	{
		_E11D obj = new _E11D();
		obj._E000 = base.ProfileId;
		obj._E001 = ObserveOnly;
		_E11D msg = obj;
		base.Connection.Send(147, msg);
	}

	private void _E004(NetworkMessage _E000)
	{
		Debug.Log(_E914._E000(41126));
		NetworkConnection conn = _E000.conn;
		NetworkClient.UnregisterHandler(147);
		_E11E obj = _E000.ReadMessage<_E11E>();
		string text = SimpleZlib.Decompress(obj._E003);
		string[] array = text._E001<string[]>();
		string text2 = SimpleZlib.Decompress(obj._E004);
		_E5DC[] array2 = text2._E001<_E5DC[]>();
		Debug.Log(_E914._E000(41109) + text);
		Debug.Log(_E914._E000(41095) + text2);
		ClientScene.RegisterSpawnHandler(AbstractSession._E000, _E005, _E006);
		this.m__E001._E2A2(this, obj._E005, obj._E000, obj._E001, obj._E002, array, array2);
	}

	public override void OnStartAuthority()
	{
		Debug.Log(_E914._E000(41511));
		this.m__E001._E2A3();
	}

	protected override void _E04D(ushort _E000, ushort _E001, int _E002)
	{
		this.m__E001._E2A4(_E000, _E001, _E002);
	}

	protected override void _E04E(int _E000)
	{
		this.m__E001._E2A5(_E000);
	}

	protected override void _E04F(int _E000)
	{
		this.m__E001._E2A6(_E000);
	}

	protected override void _E050(uint _E000)
	{
		NetworkInstanceId networkInstanceId = new NetworkInstanceId(_E000);
		this.m__E001._E2A7(networkInstanceId);
	}

	protected override void _E051()
	{
		this.m__E001._E2A8();
	}

	protected override void _E052()
	{
		this.m__E001._E2A9();
	}

	protected override void _E053(ExitStatus _E000, int _E001)
	{
		this.m__E001._E2AA(_E000, TimeSpan.FromSeconds(_E001));
	}

	private GameObject _E005(Vector3 _E000, NetworkHash128 _E001)
	{
		Debug.Log(_E914._E000(41492));
		return base.gameObject;
	}

	private static void _E006(GameObject _E000)
	{
		Debug.Log(_E914._E000(41479));
	}

	virtual NetworkConnection _E6F3._E2AF()
	{
		return base.Connection;
	}

	private new void _E007()
	{
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		bool flag2 = default(bool);
		return flag2 | flag;
	}

	public override void OnDeserialize(NetworkReader reader, bool initialState)
	{
		base.OnDeserialize(reader, initialState);
	}
}
