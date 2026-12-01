using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using ComponentAce.Compression.Libs.zlib;
using UnityEngine;
using UnityEngine.Networking;

namespace EFT;

internal sealed class World : NetworkBehaviour, EndByExitTrigerScenario._E217
{
	internal const byte _E000 = 155;

	private WorldInteractiveObject[] m__E001;

	private Dictionary<string, WorldInteractiveObject> m__E002;

	private Dictionary<string, WorldInteractiveObject._E235> m__E003;

	private NetworkIdentity m__E004;

	private IDictionary<NetworkConnection, Channel> m__E005;

	private ReadOnlyCollection<NetworkConnection> m__E006;

	private float m__E007;

	private _E1E0 m__E008 = new _E1D3(new byte[5000]);

	private Action<string, Turnable.State> m__E009;

	private Action<string, Turnable.State> m__E00A;

	private Action<string, float> m__E00B;

	private Action<string> m__E00C;

	[CompilerGenerated]
	private static Func<WorldInteractiveObject, bool> m__E00D;

	private static int m__E00E;

	private static int m__E00F;

	private static int m__E010;

	private static int m__E011;

	internal static NetworkHash128 _E000 => NetworkHash128.Parse(_E914._E000(3175));

	internal static World _E001 => _E049<GameWorld>.Instance.GetComponent<World>();

	public event Action<string, Turnable.State> _E000
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			this.m__E009 = (Action<string, Turnable.State>)Delegate.Combine(this.m__E009, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			this.m__E009 = (Action<string, Turnable.State>)Delegate.Remove(this.m__E009, value);
		}
	}

	public event Action<string, Turnable.State> _E001
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			this.m__E00A = (Action<string, Turnable.State>)Delegate.Combine(this.m__E00A, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			this.m__E00A = (Action<string, Turnable.State>)Delegate.Remove(this.m__E00A, value);
		}
	}

	public event Action<string, float> _E002
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			this.m__E00B = (Action<string, float>)Delegate.Combine(this.m__E00B, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			this.m__E00B = (Action<string, float>)Delegate.Remove(this.m__E00B, value);
		}
	}

	public event Action<string> _E003
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			this.m__E00C = (Action<string>)Delegate.Combine(this.m__E00C, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			this.m__E00C = (Action<string>)Delegate.Remove(this.m__E00C, value);
		}
	}

	void EndByExitTrigerScenario._E217._E068(string _E000, float _E001)
	{
		UnityEngine.Debug.Log(_E914._E000(4063) + _E000 + _E914._E000(4014) + _E001);
		_E015(_E000, _E001);
	}

	void EndByExitTrigerScenario._E217._E069(string _E000)
	{
		UnityEngine.Debug.Log(_E914._E000(3991) + _E000);
		_E016(_E000);
	}

	internal static World _E000(IDictionary<NetworkConnection, Channel> _E000 = null)
	{
		UnityEngine.Debug.Log(_E914._E000(3173));
		GameWorld instance = _E049<GameWorld>.Instance;
		GameObject gameObject = instance.gameObject;
		World world = gameObject.AddComponent<World>();
		world.m__E005 = _E000;
		world._E006();
		instance._E05C(world);
		world.m__E004 = world.GetComponent<NetworkIdentity>();
		return world;
	}

	internal static void _E001()
	{
		UnityEngine.Debug.Log(_E914._E000(3153));
		World component = _E049<GameWorld>.Instance.GetComponent<World>();
		UnityEngine.Object.Destroy(component);
	}

	private void Update()
	{
	}

	public override bool OnSerialize(NetworkWriter writer, bool initialState)
	{
		if (initialState)
		{
			string text = _E049<GameWorld>.Instance._E00F();
			byte[] array = SimpleZlib.CompressToBytes(text, 9);
			UnityEngine.Debug.Log(_E914._E000(3139) + text);
			UnityEngine.Debug.Log(_E914._E000(3145) + text.Length + _E914._E000(3128) + array.Length);
			writer.WriteBytesFull(array);
			return true;
		}
		return false;
	}

	[Command]
	public void _E002(string _E000, Turnable.State _E001)
	{
		if (this.m__E00A != null)
		{
			this.m__E00A(_E000, _E001);
		}
	}

	[ClientRpc]
	public void _E003(string _E000, Turnable.State _E001)
	{
		UnityEngine.Debug.Log(_E914._E000(3091));
		if (this.m__E009 != null)
		{
			this.m__E009(_E000, _E001);
		}
	}

	public override void OnDeserialize(NetworkReader reader, bool initialState)
	{
		if (initialState)
		{
			byte[] bytes = reader.ReadBytesAndSize();
			string text = SimpleZlib.Decompress(bytes);
			UnityEngine.Debug.Log(_E914._E000(3139) + text);
			Stopwatch stopwatch = Stopwatch.StartNew();
			_E049<GameWorld>.Instance._E009(text);
			stopwatch.Stop();
			UnityEngine.Debug.Log(_E914._E000(3095) + stopwatch.ElapsedMilliseconds);
		}
	}

	private void _E004()
	{
		WorldInteractiveObject._E235[] array = _E007();
		this.m__E008.Reset();
		this.m__E008._E0AF((byte)155);
		this.m__E008._E0A8(array.Length, 0, 2047);
		WorldInteractiveObject._E235[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			WorldInteractiveObject._E235 obj = array2[i];
			this.m__E008._E0AB(obj.Id, ' ', 'z');
			this.m__E008._E0AC(obj.State, 4);
		}
		this.m__E008._E0B2();
		byte[] buffer = this.m__E008.Buffer;
		int bytesWritten = this.m__E008.BytesWritten;
		ArraySegment<byte> arraySegment = new ArraySegment<byte>(buffer, 0, bytesWritten);
		_E00B(ref arraySegment, PacketPriority.Critical);
	}

	private void _E005(_E1DE _E000)
	{
		if (this.m__E003 == null)
		{
			this.m__E003 = new Dictionary<string, WorldInteractiveObject._E235>(200);
		}
		for (int i = 0; i < this.m__E001.Length; i++)
		{
			WorldInteractiveObject worldInteractiveObject = this.m__E001[i];
			this.m__E003[worldInteractiveObject.Id] = new WorldInteractiveObject._E235(worldInteractiveObject.Id, worldInteractiveObject.InitialDoorState);
		}
		int num = _E000._E08E(0, 2047);
		for (int j = 0; j < num; j++)
		{
			string text = _E000._E091(' ', 'z');
			WorldInteractiveObject.EDoorState eDoorState = (WorldInteractiveObject.EDoorState)_E000._E092(4);
			this.m__E003[text] = new WorldInteractiveObject._E235(text, eDoorState);
		}
		_E008(this.m__E003);
	}

	public void _E006()
	{
		this.m__E001 = (from _E000 in UnityEngine.Object.FindObjectsOfType<WorldInteractiveObject>()
			where !(_E000 is LootableContainer)
			select _E000).ToArray();
		this.m__E002 = new Dictionary<string, WorldInteractiveObject>();
		for (int num = 0; num < this.m__E001.Length; num++)
		{
			WorldInteractiveObject worldInteractiveObject = this.m__E001[num];
			if (this.m__E002.ContainsKey(worldInteractiveObject.Id))
			{
				UnityEngine.Debug.LogErrorFormat(worldInteractiveObject, _E914._E000(3299), worldInteractiveObject.Id);
			}
			else
			{
				this.m__E002.Add(worldInteractiveObject.Id, worldInteractiveObject);
			}
		}
	}

	public WorldInteractiveObject._E235[] _E007()
	{
		List<WorldInteractiveObject._E235> list = new List<WorldInteractiveObject._E235>(20);
		for (int i = 0; i < this.m__E001.Length; i++)
		{
			WorldInteractiveObject worldInteractiveObject = this.m__E001[i];
			if (worldInteractiveObject.InitialDoorState != worldInteractiveObject.DoorState && worldInteractiveObject.DoorState != WorldInteractiveObject.EDoorState.Interacting)
			{
				list.Add(worldInteractiveObject._E006());
			}
		}
		return list.ToArray();
	}

	public void _E008(Dictionary<string, WorldInteractiveObject._E235> _E000)
	{
		for (int i = 0; i < this.m__E001.Length; i++)
		{
			WorldInteractiveObject worldInteractiveObject = this.m__E001[i];
			if (worldInteractiveObject.DoorState != WorldInteractiveObject.EDoorState.Interacting)
			{
				worldInteractiveObject._E007(_E000[worldInteractiveObject.Id]);
			}
		}
	}

	[ClientRpc]
	private void _E009(string _E000, float _E001)
	{
		UnityEngine.Debug.Log(_E914._E000(3273) + _E000 + _E914._E000(4014) + _E001);
		if (this.m__E00B != null)
		{
			this.m__E00B(_E000, _E001);
		}
	}

	[ClientRpc]
	private void _E00A(string _E000)
	{
		UnityEngine.Debug.Log(_E914._E000(3238) + _E000);
		if (this.m__E00C != null)
		{
			this.m__E00C(_E000);
		}
	}

	internal void _E00B(ref ArraySegment<byte> _E000, PacketPriority _E001)
	{
		if (this.m__E006 == null)
		{
			this.m__E006 = this.m__E004.observers;
		}
		for (int i = 0; i < this.m__E006.Count; i++)
		{
			NetworkConnection key = this.m__E006[i];
			if (this.m__E005.TryGetValue(key, out var value))
			{
				value._E002(_E443._E005, ref _E000, _E001);
			}
			else
			{
				UnityEngine.Debug.LogError(_E914._E000(3228));
			}
		}
	}

	internal void _E00C(_E1DE _E000, ulong _E001)
	{
		_E005(_E000);
	}

	[CompilerGenerated]
	private static bool _E00D(WorldInteractiveObject _E000)
	{
		return !(_E000 is LootableContainer);
	}

	private void _E00E()
	{
	}

	protected static void _E00F(NetworkBehaviour _E000, NetworkReader _E001)
	{
		if (!NetworkServer.active)
		{
			UnityEngine.Debug.LogError(_E914._E000(3444));
		}
		else
		{
			((World)_E000)._E002(_E001.ReadString(), (Turnable.State)_E001.ReadInt32());
		}
	}

	public void _E010(string _E000, Turnable.State _E001)
	{
		if (!NetworkClient.active)
		{
			UnityEngine.Debug.LogError(_E914._E000(3399));
			return;
		}
		if (base.isServer)
		{
			_E002(_E000, _E001);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)5);
		networkWriter.WritePackedUInt32((uint)World.m__E00E);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(_E000);
		networkWriter.Write((int)_E001);
		SendCommandInternal(networkWriter, 0, _E914._E000(3353));
	}

	protected static void _E011(NetworkBehaviour _E000, NetworkReader _E001)
	{
		if (!NetworkClient.active)
		{
			UnityEngine.Debug.LogError(_E914._E000(3342));
		}
		else
		{
			((World)_E000)._E003(_E001.ReadString(), (Turnable.State)_E001.ReadInt32());
		}
	}

	protected static void _E012(NetworkBehaviour _E000, NetworkReader _E001)
	{
		if (!NetworkClient.active)
		{
			UnityEngine.Debug.LogError(_E914._E000(3541));
		}
		else
		{
			((World)_E000)._E009(_E001.ReadString(), _E001.ReadSingle());
		}
	}

	protected static void _E013(NetworkBehaviour _E000, NetworkReader _E001)
	{
		if (!NetworkClient.active)
		{
			UnityEngine.Debug.LogError(_E914._E000(3519));
		}
		else
		{
			((World)_E000)._E00A(_E001.ReadString());
		}
	}

	public void _E014(string _E000, Turnable.State _E001)
	{
		if (!NetworkServer.active)
		{
			UnityEngine.Debug.LogError(_E914._E000(3458));
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)2);
		networkWriter.WritePackedUInt32((uint)World.m__E00F);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(_E000);
		networkWriter.Write((int)_E001);
		SendRPCInternal(networkWriter, 0, _E914._E000(592));
	}

	public void _E015(string _E000, float _E001)
	{
		if (!NetworkServer.active)
		{
			UnityEngine.Debug.LogError(_E914._E000(581));
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)2);
		networkWriter.WritePackedUInt32((uint)World.m__E010);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(_E000);
		networkWriter.Write(_E001);
		SendRPCInternal(networkWriter, 0, _E914._E000(534));
	}

	public void _E016(string _E000)
	{
		if (!NetworkServer.active)
		{
			UnityEngine.Debug.LogError(_E914._E000(518));
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)2);
		networkWriter.WritePackedUInt32((uint)World.m__E011);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(_E000);
		SendRPCInternal(networkWriter, 0, _E914._E000(720));
	}

	static World()
	{
		World.m__E00E = 1131459767;
		NetworkBehaviour.RegisterCommandDelegate(typeof(World), World.m__E00E, _E00F);
		World.m__E00F = -127423967;
		NetworkBehaviour.RegisterRpcDelegate(typeof(World), World.m__E00F, _E011);
		World.m__E010 = -2082302296;
		NetworkBehaviour.RegisterRpcDelegate(typeof(World), World.m__E010, _E012);
		World.m__E011 = -621351090;
		NetworkBehaviour.RegisterRpcDelegate(typeof(World), World.m__E011, _E013);
		NetworkCRC.RegisterBehaviour(_E914._E000(705), 0);
	}
}
