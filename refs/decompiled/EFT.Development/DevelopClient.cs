using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

namespace EFT.Development;

internal sealed class DevelopClient : AbstractGame, _E21A, _E6EE._E6EF, _E6F1
{
	[CompilerGenerated]
	private sealed class _E6F0
	{
		internal string[] _E000;

		internal Action _E001;

		internal byte _E002;

		internal DevelopClient _E003;

		internal void _E000()
		{
			Debug.Log(_E914._E000(41598));
			_E003.m__E002.gameObject.SetActive(value: true);
			_E039 obj = _E14A.Manager._E06F(this._E000);
			obj._E003 += delegate
			{
				Debug.Log(_E914._E000(41563));
				this._E001();
			};
			_E003.m__E000 = Channel._E000(_E003.gameObject, _E003.m__E002.ProfileId, _E003.m__E002.Connection, _E003, _E003._E006, _E443._E003, (byte)(_E443._E006 + _E002), 1, _E443._E006, _E443._E007);
			_E003.m__E002._E000.RegisterHandler(170, _E003._E004);
			_E003.m__E002._E000.RegisterHandler(171, _E003._E005);
		}

		internal void _E001()
		{
			Debug.Log(_E914._E000(41563));
			this._E001();
		}
	}

	private Channel m__E000;

	private _E6EE m__E001;

	private DevelopClientSession m__E002;

	private _E228 m__E003;

	private _E8D5 m__E004;

	private ClientPlayer m__E005;

	private PlayerOwner m__E006;

	private readonly Dictionary<uint, NetworkPlayer> m__E007 = new Dictionary<uint, NetworkPlayer>();

	[CompilerGenerated]
	private ulong _E008;

	NetworkClient _E6EE._E6EF.NetworkClient => this.m__E002._E000;

	public ulong LocalIndex
	{
		[CompilerGenerated]
		get
		{
			return _E008;
		}
		[CompilerGenerated]
		private set
		{
			_E008 = value;
		}
	}

	void _E6EE._E6EF._E296(NetworkConnection _E000)
	{
		this.m__E002._E001(_E000);
	}

	void _E6EE._E6EF._E297(NetworkConnection _E000)
	{
		this.m__E002._E002(_E000);
	}

	void _E6F1._E298(byte _E000, string[] _E001, string _E002, Action _E003)
	{
		Debug.Log(_E914._E000(44308) + _E002 + _E914._E000(44293));
		_E039 obj = _E14A.Manager._E00A(_E002, LoadSceneMode.Additive);
		obj._E003 += delegate
		{
			Debug.Log(_E914._E000(41598));
			this.m__E002.gameObject.SetActive(value: true);
			_E039 obj2 = _E14A.Manager._E06F(_E001);
			obj2._E003 += delegate
			{
				Debug.Log(_E914._E000(41563));
				_E003();
			};
			this.m__E000 = Channel._E000(base.gameObject, this.m__E002.ProfileId, this.m__E002.Connection, this, _E006, _E443._E003, (byte)(_E443._E006 + _E000), 1, _E443._E006, _E443._E007);
			this.m__E002._E000.RegisterHandler(170, _E004);
			this.m__E002._E000.RegisterHandler(171, _E005);
		};
	}

	GameObject _E6F1._E299(Vector3 _E000, NetworkInstanceId _E001)
	{
		this.m__E005 = ClientPlayer._E002(_E000, this, delegate(ref ArraySegment<byte> reference, PacketPriority packetPriority)
		{
			this.m__E000._E002(0, ref reference, packetPriority);
		});
		this.m__E007.Add(_E001.Value, this.m__E005);
		return this.m__E005.gameObject;
	}

	void _E6F1._E29A(GameObject _E000)
	{
		NetworkInstanceId netId = _E000.GetComponent<NetworkIdentity>().netId;
		this.m__E007.Remove(netId.Value);
		UnityEngine.Object.DestroyImmediate(_E000);
	}

	GameObject _E6F1._E29B(Vector3 _E000, NetworkInstanceId _E001)
	{
		ObservedPlayer observedPlayer = ObservedPlayer._E00C(_E000, this);
		this.m__E007.Add(_E001.Value, observedPlayer);
		return observedPlayer.gameObject;
	}

	void _E6F1._E29C(GameObject _E000)
	{
		NetworkInstanceId netId = _E000.GetComponent<NetworkIdentity>().netId;
		this.m__E007.Remove(netId.Value);
		UnityEngine.Object.DestroyImmediate(_E000);
	}

	void _E6F1._E29D()
	{
		if (this.m__E005 != null)
		{
			this.m__E006 = PlayerOwner._E000(this.m__E005, this.m__E003);
			this.m__E006._E211();
			this.m__E005.TranslateNetCommands = true;
			PlayerCameraController._E000(this.m__E005);
		}
		this.m__E004();
	}

	void _E6F1._E29E()
	{
		if (this.m__E006 != null)
		{
			this.m__E006._E212();
			UnityEngine.Object.DestroyImmediate(this.m__E006);
		}
		if (this.m__E005 != null)
		{
			this.m__E005.TranslateNetCommands = false;
			this.m__E005 = null;
		}
		this.m__E002._E00E();
	}

	void _E6F1._E29F()
	{
		Debug.Log(_E914._E000(44528) + this.m__E002.ExitStatus);
		if (this.m__E005 != null)
		{
			this.m__E006._E212();
			this.m__E005.TranslateNetCommands = false;
		}
		this.m__E002._E00F();
	}

	void _E6F1._E2A0()
	{
		Debug.Log(_E914._E000(44496));
	}

	void _E6F1._E2A1()
	{
		Debug.LogError(_E914._E000(44470));
		if (this.m__E006 != null)
		{
			this.m__E006._E212();
			UnityEngine.Object.DestroyImmediate(this.m__E006);
		}
		if (this.m__E005 != null)
		{
			this.m__E005.TranslateNetCommands = false;
			this.m__E005 = null;
		}
	}

	internal static DevelopClient _E000(string _E000, _E228 _E001)
	{
		GameObject gameObject = new GameObject();
		DevelopClient developClient = gameObject.AddComponent<DevelopClient>();
		NetworkClient networkClient = new NetworkClient();
		developClient.m__E002 = DevelopClientSession._E000(gameObject.transform, networkClient, developClient, _E000, _E004: false);
		developClient.m__E001 = _E6EE._E000(developClient);
		developClient.m__E003 = _E001;
		return developClient;
	}

	internal static DevelopClient _E001(string _E000)
	{
		GameObject gameObject = new GameObject();
		DevelopClient developClient = gameObject.AddComponent<DevelopClient>();
		NetworkClient networkClient = new NetworkClient();
		developClient.m__E002 = DevelopClientSession._E000(gameObject.transform, networkClient, developClient, _E000, _E004: true);
		developClient.m__E001 = _E6EE._E000(developClient);
		return developClient;
	}

	private void FixedUpdate()
	{
		if (this.m__E000 != null)
		{
			this.m__E000._E005();
		}
		LocalIndex += 1;
	}

	internal void _E002(HostTopology _E000, string _E001, int _E002, _E8D5 _E003)
	{
		this.m__E004 = _E003;
		this.m__E001._E002(_E000, _E001, _E002);
	}

	internal void _E003(HostTopology _E000, string _E001, int _E002, int _E003, float _E004, _E8D5 _E005)
	{
		this.m__E004 = _E005;
		this.m__E001._E003(_E000, _E001, _E002, _E003, _E004);
	}

	private void _E004(NetworkMessage _E000)
	{
		this.m__E000._E003((byte)_E000.channelId, _E000.reader);
	}

	private void _E005(NetworkMessage _E000)
	{
		this.m__E000._E004(_E000.reader);
	}

	private bool _E006(_E1DE _E000, ulong _E001)
	{
		byte b = _E000._E095();
		if (b == 151)
		{
			uint num = _E000._E099();
			if (this.m__E007.TryGetValue(num, out var value))
			{
				value._E1E5(_E000, _E001);
				return true;
			}
			Debug.LogError(_E914._E000(44449) + num);
		}
		else
		{
			Debug.LogError(_E914._E000(44431) + b);
		}
		return false;
	}

	[CompilerGenerated]
	private void _E007(ref ArraySegment<byte> _E000, PacketPriority _E001)
	{
		this.m__E000._E002(0, ref _E000, _E001);
	}
}
