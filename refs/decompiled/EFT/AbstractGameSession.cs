using UnityEngine;
using UnityEngine.Networking;

namespace EFT;

internal abstract class AbstractGameSession : AbstractSession
{
	internal sealed class _E11D : MessageBase
	{
		internal string _E000;

		internal bool _E001;

		public override void Deserialize(NetworkReader reader)
		{
			_E000 = reader.ReadString();
			_E001 = reader.ReadBoolean();
			base.Deserialize(reader);
		}

		public override void Serialize(NetworkWriter writer)
		{
			writer.Write(_E000);
			writer.Write(_E001);
			base.Serialize(writer);
		}
	}

	internal sealed class _E11E : MessageBase
	{
		internal NetworkInstanceId _E000;

		internal byte _E001;

		internal _E219 _E002;

		internal byte[] _E003;

		internal byte[] _E004;

		internal bool _E005;

		public override void Deserialize(NetworkReader reader)
		{
			_E000 = new NetworkInstanceId(reader.ReadUInt32());
			_E001 = reader.ReadByte();
			_E002 = _E219.Deserialize(reader);
			_E003 = reader.ReadBytesAndSize();
			_E004 = reader.ReadBytesAndSize();
			_E005 = reader.ReadBoolean();
			base.Deserialize(reader);
		}

		public override void Serialize(NetworkWriter writer)
		{
			writer.Write(_E000.Value);
			writer.Write(_E001);
			_E002.Serialize(writer, gameOnly: true);
			writer.WriteBytesFull(_E003);
			writer.WriteBytesFull(_E004);
			writer.Write(_E005);
			base.Serialize(writer);
		}
	}

	private new static int m__E000;

	private static int m__E001;

	private static int m__E002;

	private static int m__E003;

	private static int m__E004;

	private static int m__E005;

	private static int m__E006;

	private static int m__E007;

	private static int m__E008;

	private static int m__E009;

	private static int m__E00A;

	private static int m__E00B;

	protected new static _E000 _E000<_E000>(Transform _E000, string _E001, string _E002) where _E000 : AbstractGameSession
	{
		_E000 result = AbstractSession._E000<_E000>(_E000, _E001, _E002);
		result.GetComponent<NetworkIdentity>().localPlayerAuthority = true;
		return result;
	}

	public override float GetNetworkSendInterval()
	{
		return 0f;
	}

	public override int GetNetworkChannel()
	{
		return _E443._E000;
	}

	[Command]
	protected virtual void _E048()
	{
	}

	[Command]
	protected virtual void _E049()
	{
	}

	[Command]
	protected virtual void _E04A()
	{
	}

	[Command]
	protected virtual void _E04B()
	{
	}

	[Command]
	protected virtual void _E04C()
	{
	}

	[ClientRpc]
	protected virtual void _E04D(ushort _E000, ushort _E001, int _E002)
	{
	}

	[ClientRpc]
	protected virtual void _E04E(int _E000)
	{
	}

	[ClientRpc]
	protected virtual void _E04F(int _E000)
	{
	}

	[ClientRpc]
	protected virtual void _E050(uint _E000)
	{
	}

	[ClientRpc]
	protected virtual void _E051()
	{
	}

	[ClientRpc]
	protected virtual void _E052()
	{
	}

	[ClientRpc]
	protected virtual void _E053(ExitStatus _E000, int _E001)
	{
	}

	private void _E001()
	{
	}

	protected static void _E002(NetworkBehaviour _E000, NetworkReader _E001)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(31199));
		}
		else
		{
			((AbstractGameSession)_E000)._E048();
		}
	}

	protected static void _E003(NetworkBehaviour _E000, NetworkReader _E001)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(31142));
		}
		else
		{
			((AbstractGameSession)_E000)._E049();
		}
	}

	protected static void _E004(NetworkBehaviour _E000, NetworkReader _E001)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(31119));
		}
		else
		{
			((AbstractGameSession)_E000)._E04A();
		}
	}

	protected static void _E005(NetworkBehaviour _E000, NetworkReader _E001)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(32350));
		}
		else
		{
			((AbstractGameSession)_E000)._E04B();
		}
	}

	protected static void _E006(NetworkBehaviour _E000, NetworkReader _E001)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(32293));
		}
		else
		{
			((AbstractGameSession)_E000)._E04C();
		}
	}

	public void _E007()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(32271));
			return;
		}
		if (base.isServer)
		{
			_E048();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)5);
		networkWriter.WritePackedUInt32((uint)AbstractGameSession.m__E000);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		SendCommandInternal(networkWriter, 0, _E914._E000(32477));
	}

	public void _E008()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(32462));
			return;
		}
		if (base.isServer)
		{
			_E049();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)5);
		networkWriter.WritePackedUInt32((uint)AbstractGameSession.m__E001);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		SendCommandInternal(networkWriter, 0, _E914._E000(32414));
	}

	public void _E009()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(32393));
			return;
		}
		if (base.isServer)
		{
			_E04A();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)5);
		networkWriter.WritePackedUInt32((uint)AbstractGameSession.m__E002);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		SendCommandInternal(networkWriter, 0, _E914._E000(32583));
	}

	public void _E00A()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(32568));
			return;
		}
		if (base.isServer)
		{
			_E04B();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)5);
		networkWriter.WritePackedUInt32((uint)AbstractGameSession.m__E003);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		SendCommandInternal(networkWriter, 0, _E914._E000(32526));
	}

	public void _E00B()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(32767));
			return;
		}
		if (base.isServer)
		{
			_E04C();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)5);
		networkWriter.WritePackedUInt32((uint)AbstractGameSession.m__E004);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		SendCommandInternal(networkWriter, 0, _E914._E000(32712));
	}

	protected static void _E00C(NetworkBehaviour _E000, NetworkReader _E001)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(32692));
		}
		else
		{
			((AbstractGameSession)_E000)._E04D((ushort)_E001.ReadPackedUInt32(), (ushort)_E001.ReadPackedUInt32(), (int)_E001.ReadPackedUInt32());
		}
	}

	protected static void _E00D(NetworkBehaviour _E000, NetworkReader _E001)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(32670));
		}
		else
		{
			((AbstractGameSession)_E000)._E04E((int)_E001.ReadPackedUInt32());
		}
	}

	protected static void _E00E(NetworkBehaviour _E000, NetworkReader _E001)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(31840));
		}
		else
		{
			((AbstractGameSession)_E000)._E04F((int)_E001.ReadPackedUInt32());
		}
	}

	protected static void _E00F(NetworkBehaviour _E000, NetworkReader _E001)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(31819));
		}
		else
		{
			((AbstractGameSession)_E000)._E050(_E001.ReadPackedUInt32());
		}
	}

	protected static void _E010(NetworkBehaviour _E000, NetworkReader _E001)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(31763));
		}
		else
		{
			((AbstractGameSession)_E000)._E051();
		}
	}

	protected static void _E011(NetworkBehaviour _E000, NetworkReader _E001)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(31988));
		}
		else
		{
			((AbstractGameSession)_E000)._E052();
		}
	}

	protected static void _E012(NetworkBehaviour _E000, NetworkReader _E001)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(31966));
		}
		else
		{
			((AbstractGameSession)_E000)._E053((ExitStatus)_E001.ReadInt32(), (int)_E001.ReadPackedUInt32());
		}
	}

	public void _E013(ushort _E000, ushort _E001, int _E002)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(31905));
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)2);
		networkWriter.WritePackedUInt32((uint)AbstractGameSession.m__E005);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32(_E000);
		networkWriter.WritePackedUInt32(_E001);
		networkWriter.WritePackedUInt32((uint)_E002);
		SendRPCInternal(networkWriter, 0, _E914._E000(32114));
	}

	public void _E014(int _E000)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(32098));
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)2);
		networkWriter.WritePackedUInt32((uint)AbstractGameSession.m__E006);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)_E000);
		SendRPCInternal(networkWriter, 0, _E914._E000(32051));
	}

	public void _E015(int _E000)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(32035));
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)2);
		networkWriter.WritePackedUInt32((uint)AbstractGameSession.m__E007);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)_E000);
		SendRPCInternal(networkWriter, 0, _E914._E000(32013));
	}

	public void _E016(uint _E000)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(32254));
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)2);
		networkWriter.WritePackedUInt32((uint)AbstractGameSession.m__E008);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32(_E000);
		SendRPCInternal(networkWriter, 0, _E914._E000(32205));
	}

	public void _E017()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(32163));
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)2);
		networkWriter.WritePackedUInt32((uint)AbstractGameSession.m__E009);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		SendRPCInternal(networkWriter, 0, _E914._E000(29299));
	}

	public void _E018()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(29282));
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)2);
		networkWriter.WritePackedUInt32((uint)AbstractGameSession.m__E00A);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		SendRPCInternal(networkWriter, 0, _E914._E000(29235));
	}

	public void _E019(ExitStatus _E000, int _E001)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(29219));
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)2);
		networkWriter.WritePackedUInt32((uint)AbstractGameSession.m__E00B);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		networkWriter.Write((int)_E000);
		networkWriter.WritePackedUInt32((uint)_E001);
		SendRPCInternal(networkWriter, 0, _E914._E000(29197));
	}

	static AbstractGameSession()
	{
		AbstractGameSession.m__E000 = -89101062;
		NetworkBehaviour.RegisterCommandDelegate(typeof(AbstractGameSession), AbstractGameSession.m__E000, _E002);
		AbstractGameSession.m__E001 = -1220356686;
		NetworkBehaviour.RegisterCommandDelegate(typeof(AbstractGameSession), AbstractGameSession.m__E001, _E003);
		AbstractGameSession.m__E002 = 273195288;
		NetworkBehaviour.RegisterCommandDelegate(typeof(AbstractGameSession), AbstractGameSession.m__E002, _E004);
		AbstractGameSession.m__E003 = -1501005473;
		NetworkBehaviour.RegisterCommandDelegate(typeof(AbstractGameSession), AbstractGameSession.m__E003, _E005);
		AbstractGameSession.m__E004 = -750099178;
		NetworkBehaviour.RegisterCommandDelegate(typeof(AbstractGameSession), AbstractGameSession.m__E004, _E006);
		AbstractGameSession.m__E005 = 2117859815;
		NetworkBehaviour.RegisterRpcDelegate(typeof(AbstractGameSession), AbstractGameSession.m__E005, _E00C);
		AbstractGameSession.m__E006 = -1157222870;
		NetworkBehaviour.RegisterRpcDelegate(typeof(AbstractGameSession), AbstractGameSession.m__E006, _E00D);
		AbstractGameSession.m__E007 = -1838445225;
		NetworkBehaviour.RegisterRpcDelegate(typeof(AbstractGameSession), AbstractGameSession.m__E007, _E00E);
		AbstractGameSession.m__E008 = 94275293;
		NetworkBehaviour.RegisterRpcDelegate(typeof(AbstractGameSession), AbstractGameSession.m__E008, _E00F);
		AbstractGameSession.m__E009 = -1243884988;
		NetworkBehaviour.RegisterRpcDelegate(typeof(AbstractGameSession), AbstractGameSession.m__E009, _E010);
		AbstractGameSession.m__E00A = -758380962;
		NetworkBehaviour.RegisterRpcDelegate(typeof(AbstractGameSession), AbstractGameSession.m__E00A, _E011);
		AbstractGameSession.m__E00B = -1825579357;
		NetworkBehaviour.RegisterRpcDelegate(typeof(AbstractGameSession), AbstractGameSession.m__E00B, _E012);
		NetworkCRC.RegisterBehaviour(_E914._E000(29438), 0);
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
