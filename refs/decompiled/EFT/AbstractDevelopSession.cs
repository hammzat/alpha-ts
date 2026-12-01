using UnityEngine;
using UnityEngine.Networking;

namespace EFT;

internal abstract class AbstractDevelopSession : AbstractSession
{
	internal sealed class _E11B : MessageBase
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

	internal sealed class _E11C : MessageBase
	{
		internal NetworkInstanceId _E000;

		internal byte _E001;

		internal string _E002;

		internal string[] _E003;

		internal bool _E004;

		public override void Deserialize(NetworkReader reader)
		{
			_E000 = new NetworkInstanceId(reader.ReadUInt32());
			_E001 = reader.ReadByte();
			_E002 = reader.ReadString();
			int num = reader.ReadInt32();
			_E003 = new string[num];
			for (int i = 0; i < num; i++)
			{
				_E003[i] = reader.ReadString();
			}
			_E004 = reader.ReadBoolean();
			base.Deserialize(reader);
		}

		public override void Serialize(NetworkWriter writer)
		{
			writer.Write(_E000.Value);
			writer.Write(_E001);
			writer.Write(_E002);
			if (_E003 == null)
			{
				writer.Write(0);
			}
			else
			{
				writer.Write(_E003.Length);
				string[] array = _E003;
				foreach (string value in array)
				{
					writer.Write(value);
				}
			}
			writer.Write(_E004);
			base.Serialize(writer);
		}
	}

	private new static int m__E000;

	private static int m__E001;

	private static int m__E002;

	private static int m__E003;

	private static int m__E004;

	private static int m__E005;

	protected new static _E000 _E000<_E000>(Transform _E000, string _E001, string _E002) where _E000 : AbstractDevelopSession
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
	protected virtual void _E042()
	{
	}

	[Command]
	protected virtual void _E043()
	{
	}

	[Command]
	protected virtual void _E044()
	{
	}

	[ClientRpc]
	protected virtual void _E045()
	{
	}

	[ClientRpc]
	protected virtual void _E046(uint _E000)
	{
	}

	[ClientRpc]
	protected virtual void _E047(ExitStatus _E000)
	{
	}

	private void _E001()
	{
	}

	protected static void _E002(NetworkBehaviour _E000, NetworkReader _E001)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(31536));
		}
		else
		{
			((AbstractDevelopSession)_E000)._E042();
		}
	}

	protected static void _E003(NetworkBehaviour _E000, NetworkReader _E001)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(31519));
		}
		else
		{
			((AbstractDevelopSession)_E000)._E043();
		}
	}

	protected static void _E004(NetworkBehaviour _E000, NetworkReader _E001)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(31742));
		}
		else
		{
			((AbstractDevelopSession)_E000)._E044();
		}
	}

	public void _E005()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(31692));
			return;
		}
		if (base.isServer)
		{
			_E042();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)5);
		networkWriter.WritePackedUInt32((uint)AbstractDevelopSession.m__E000);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		SendCommandInternal(networkWriter, 0, _E914._E000(31618));
	}

	public void _E006()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(30835));
			return;
		}
		if (base.isServer)
		{
			_E043();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)5);
		networkWriter.WritePackedUInt32((uint)AbstractDevelopSession.m__E001);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		SendCommandInternal(networkWriter, 0, _E914._E000(30809));
	}

	public void _E007()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(30786));
			return;
		}
		if (base.isServer)
		{
			_E044();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)5);
		networkWriter.WritePackedUInt32((uint)AbstractDevelopSession.m__E002);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		SendCommandInternal(networkWriter, 0, _E914._E000(30751));
	}

	protected static void _E008(NetworkBehaviour _E000, NetworkReader _E001)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(30967));
		}
		else
		{
			((AbstractDevelopSession)_E000)._E045();
		}
	}

	protected static void _E009(NetworkBehaviour _E000, NetworkReader _E001)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(30930));
		}
		else
		{
			((AbstractDevelopSession)_E000)._E046(_E001.ReadPackedUInt32());
		}
	}

	protected static void _E00A(NetworkBehaviour _E000, NetworkReader _E001)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(30909));
		}
		else
		{
			((AbstractDevelopSession)_E000)._E047((ExitStatus)_E001.ReadInt32());
		}
	}

	public void _E00B()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(30879));
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)2);
		networkWriter.WritePackedUInt32((uint)AbstractDevelopSession.m__E003);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		SendRPCInternal(networkWriter, 0, _E914._E000(31073));
	}

	public void _E00C(uint _E000)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(31082));
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)2);
		networkWriter.WritePackedUInt32((uint)AbstractDevelopSession.m__E004);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32(_E000);
		SendRPCInternal(networkWriter, 0, _E914._E000(31036));
	}

	public void _E00D(ExitStatus _E000)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(30997));
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)2);
		networkWriter.WritePackedUInt32((uint)AbstractDevelopSession.m__E005);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		networkWriter.Write((int)_E000);
		SendRPCInternal(networkWriter, 0, _E914._E000(31230));
	}

	static AbstractDevelopSession()
	{
		AbstractDevelopSession.m__E000 = 866628991;
		NetworkBehaviour.RegisterCommandDelegate(typeof(AbstractDevelopSession), AbstractDevelopSession.m__E000, _E002);
		AbstractDevelopSession.m__E001 = 1783404528;
		NetworkBehaviour.RegisterCommandDelegate(typeof(AbstractDevelopSession), AbstractDevelopSession.m__E001, _E003);
		AbstractDevelopSession.m__E002 = 338809875;
		NetworkBehaviour.RegisterCommandDelegate(typeof(AbstractDevelopSession), AbstractDevelopSession.m__E002, _E004);
		AbstractDevelopSession.m__E003 = 692640858;
		NetworkBehaviour.RegisterRpcDelegate(typeof(AbstractDevelopSession), AbstractDevelopSession.m__E003, _E008);
		AbstractDevelopSession.m__E004 = -1713125081;
		NetworkBehaviour.RegisterRpcDelegate(typeof(AbstractDevelopSession), AbstractDevelopSession.m__E004, _E009);
		AbstractDevelopSession.m__E005 = -2940909;
		NetworkBehaviour.RegisterRpcDelegate(typeof(AbstractDevelopSession), AbstractDevelopSession.m__E005, _E00A);
		NetworkCRC.RegisterBehaviour(_E914._E000(31206), 0);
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
