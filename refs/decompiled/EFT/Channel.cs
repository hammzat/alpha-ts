using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using UnityEngine;
using UnityEngine.Networking;

namespace EFT;

[_E0CE(10010)]
internal sealed class Channel : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _E43C
	{
		internal Channel _E000;
	}

	[CompilerGenerated]
	private sealed class _E43D
	{
		internal byte _E000;

		internal _E43C _E001;

		internal void _E000(ref ArraySegment<byte> _E000)
		{
			_E001._E000._E007(this._E000, ref _E000);
		}
	}

	public const byte MsgTypeChannelData = 170;

	public const byte MsgTypeChannelConfirm = 171;

	private _E21A m__E000;

	private NetworkConnection m__E001;

	private byte m__E002;

	private byte m__E003;

	private _E034[] m__E004;

	private _E032 m__E005;

	private readonly NetworkWriter m__E006 = new NetworkWriter();

	private _E441 m__E007;

	internal bool _E008;

	[CompilerGenerated]
	private string _E009;

	public ulong ReceivedFrameId => this.m__E005.ReceivedFrameId;

	internal string _E000
	{
		[CompilerGenerated]
		get
		{
			return _E009;
		}
		[CompilerGenerated]
		private set
		{
			_E009 = value;
		}
	}

	internal int _E001 => this.m__E004.Length;

	internal bool _E002
	{
		get
		{
			return this._E008;
		}
		set
		{
			this._E008 = value;
			if (value && MonoBehaviourSingleton<ChannelsProfiler>.Instantiated)
			{
				MonoBehaviourSingleton<ChannelsProfiler>.Instance._E001(this);
			}
		}
	}

	public event Action<byte, ulong> _E000
	{
		add
		{
			this.m__E005._E000 += value;
		}
		remove
		{
			this.m__E005._E000 -= value;
		}
	}

	internal static Channel _E000(GameObject _E000, string _E001, NetworkConnection _E002, _E21A _E003, _E032._E033 _E004, byte _E005, byte _E006, byte _E007, byte _E008, byte _E009)
	{
		Channel channel = _E000.AddComponent<Channel>();
		channel._E000 = _E001 ?? string.Empty;
		channel.m__E001 = _E002;
		channel.m__E002 = _E005;
		channel.m__E003 = _E008;
		channel.m__E004 = new _E034[_E007];
		channel.m__E007 = ((!MonoBehaviourSingleton<ChannelsProfiler>.Instantiated) ? null : MonoBehaviourSingleton<ChannelsProfiler>.Instance._E000(channel, _E003));
		channel.m__E005 = new _E032(_E009, _E004, channel._E008, channel.m__E007);
		for (byte b = 0; b < _E007; b++)
		{
			byte b2 = (byte)(b + _E006);
			_E440 obj = ((channel.m__E007 == null) ? null : channel.m__E007._E001[b]);
			if (obj != null)
			{
				obj.SenderIndex = b;
				obj.ChannelId = b2;
			}
			channel.m__E004[b] = new _E034(delegate(ref ArraySegment<byte> reference)
			{
				channel._E007(b2, ref reference);
			}, channel._E000, b, _E003, obj);
		}
		channel.m__E000 = _E003;
		channel.m__E006.SeekZero();
		channel.m__E006.StartMessage(171);
		return channel;
	}

	public ChannelSenderStatus _E001(int _E000)
	{
		return this.m__E004[_E000].Status;
	}

	public void _E002(byte _E000, ref ArraySegment<byte> _E001, PacketPriority _E002)
	{
		if (_E001.Count > 0 && _E001.Count <= 1390)
		{
			this.m__E004[_E000]._E000(ref _E001, _E002);
		}
		else
		{
			Debug.LogError(_E914._E000(52781) + _E001.Count);
		}
	}

	internal void _E003(byte _E000, NetworkReader _E001)
	{
		byte b = (byte)(_E000 - this.m__E003);
		this.m__E005._E000(b, _E001);
	}

	internal void _E004(NetworkReader _E000)
	{
		int num = _E000._E002();
		while (_E000.Position < num)
		{
			byte b = _E000.ReadByte();
			ulong num2 = _E000.ReadPackedUInt64();
			this.m__E004[b]._E005(num2);
		}
	}

	internal void Reset()
	{
		_E034[] array = this.m__E004;
		foreach (_E034 obj in array)
		{
			obj.Reset();
		}
	}

	internal void Reset(byte index)
	{
		this.m__E004[index].Reset();
	}

	internal void _E005()
	{
		if (this._E002 || this.m__E004 == null)
		{
			return;
		}
		for (int i = 0; i < this.m__E004.Length; i++)
		{
			_E034 obj = this.m__E004[i];
			if (obj != null && obj.Status != ChannelSenderStatus.Free)
			{
				obj._E001();
			}
		}
		_E006();
	}

	private void Update()
	{
		_E006();
	}

	private void _E006()
	{
		if (this.m__E006.Position > 4)
		{
			this.m__E006.FinishMessage();
			byte[] bytes = this.m__E006.AsArray();
			if (!this.m__E001.TransportSend(bytes, this.m__E006.Position, this.m__E002, out var error))
			{
				Debug.Log(_E914._E000(52746) + error);
			}
			this.m__E006.SeekZero();
			this.m__E006.StartMessage(171);
		}
	}

	private void _E007(byte _E000, ref ArraySegment<byte> _E001)
	{
		if (!this.m__E001.TransportSend(_E001.Array, _E001.Count, _E000, out var error))
		{
			Debug.Log(_E914._E000(52990) + error);
		}
	}

	private void _E008(byte _E000, ulong _E001)
	{
		this.m__E006.Write(_E000);
		this.m__E006.WritePackedUInt64(_E001);
	}
}
