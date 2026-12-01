using System;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.Networking;

namespace EFT;

public abstract class NetworkPlayer : Player
{
	[Flags]
	public enum EMovementCommand : byte
	{
		Move = 1,
		ChangeSpeed = 2,
		ChangePose = 4,
		Rotate = 8,
		Jump = 0x10,
		EnableSprint = 0x20,
		ToogleProne = 0x40
	}

	internal class NetworkGrenadeController : GrenadeController
	{
	}

	internal class NetworkQuickGrenadeThrowController : QuickGrenadeThrowController
	{
	}

	internal class NetworkKnifeController : KnifeController
	{
	}

	internal class NetworkQuickKnifeKickController : QuickKnifeKickController
	{
	}

	protected NetworkIdentity _networkIdentity;

	protected ReadOnlyCollection<NetworkConnection> _observers;

	protected NetworkBehaviour _handsBehaviour;

	private new _E470 m__E000;

	private new Vector3 m__E001;

	[CompilerGenerated]
	private new _E21A m__E002;

	private new static int m__E003;

	private new static int m__E004;

	private new static int m__E005;

	private new static int m__E006;

	private new static int m__E007;

	private new static int m__E008;

	private new static int m__E009;

	private new static int m__E00A;

	private new static int m__E00B;

	private new static int m__E00C;

	private new static int m__E00D;

	private new static int m__E00E;

	private new static int m__E00F;

	private new static int m__E010;

	private new static int m__E011;

	private new static int m__E012;

	private new static int m__E013;

	private new static int m__E014;

	private new static int m__E015;

	private new static int m__E016;

	private new static int m__E017;

	private new static int m__E018;

	private static int m__E019;

	private new static int m__E01A;

	private new static int m__E01B;

	private static int m__E01C;

	private new static int m__E01D;

	private new static int m__E01E;

	private new static int m__E01F;

	private new static int m__E020;

	private new static int m__E021;

	private new static int m__E022;

	private new static int m__E023;

	private new static int m__E024;

	protected override AbstractHandsController Controller
	{
		get
		{
			return _handsController;
		}
		set
		{
			if (!object.ReferenceEquals(value, _handsController))
			{
				_handsController = value;
			}
		}
	}

	protected _E21A FrameIndexer
	{
		[CompilerGenerated]
		get
		{
			return this.m__E002;
		}
		[CompilerGenerated]
		set
		{
			this.m__E002 = value;
		}
	}

	protected ulong CurrentFrameIndex => FrameIndexer.LocalIndex;

	public _E470 NetworkHealthController
	{
		get
		{
			if (this.m__E000 == null)
			{
				this.m__E000 = HealthController as _E470;
			}
			return this.m__E000;
		}
	}

	internal new static _E000 _E000<_E000>(string _E000, Vector3 _E001, string _E002, _E21A _E003, Func<CharacterController, _E4EB> _E004) where _E000 : NetworkPlayer
	{
		_E000 val = Player.Create<_E000>(_E000, _E001, _E004, _E002);
		val.FrameIndexer = _E003;
		val._networkIdentity = val.GetComponent<NetworkIdentity>();
		return val;
	}

	public override float GetNetworkSendInterval()
	{
		return 0f;
	}

	public override int GetNetworkChannel()
	{
		return _E443._E000;
	}

	internal new void _E001()
	{
		_networkIdentity.RebuildObservers(initialize: false);
	}

	public abstract void _E1E5(_E1DE _E000, ulong _E001);

	[Command]
	protected void CmdKillMe(EBodyPart part, float damage)
	{
		_E125(part, damage);
	}

	[Command]
	protected virtual void CmdPlayerInput(ulong frameIndex, Vector2 direction, Vector2 rotation, Vector3 clientPosition, bool jump, bool sprint, float poseLevel, float characterSpeed, float tilt, int step, bool isProning)
	{
	}

	[Command]
	protected virtual void CmdSendP2PInput(_E4C9 movementInfoPacket)
	{
	}

	[Command]
	public virtual void _E1E6(float _E000)
	{
	}

	[ClientRpc]
	protected virtual void RpcClientConfirmCallback(uint callbackId, string error, int inventoryHashSum, byte badBeforeExecuting)
	{
	}

	[ClientRpc]
	protected virtual void RpcSetDamageCoeff(float damageCoefficient)
	{
	}

	[ClientRpc]
	internal virtual void _E1E7(int _E000)
	{
		_E075(_E000 == 1);
	}

	[Command]
	protected virtual void CmdStopInteract(string itemId, uint callbackId)
	{
	}

	[Command]
	protected virtual void CmdSearchContent(string itemId, uint callbackId)
	{
	}

	[Command]
	protected virtual void CmdStopSearchContent()
	{
	}

	[ClientRpc]
	protected void RpcStartSearchingAction(string itemId)
	{
		Debug.LogFormat(_E914._E000(49276), itemId);
		if (_E002(itemId) is _E2D3 obj)
		{
			base._E003._E0D3(obj);
		}
		else
		{
			Debug.LogError(_E914._E000(49240));
		}
	}

	[ClientRpc]
	protected void RpcStopSearchingAction(string itemId)
	{
		Debug.LogFormat(_E914._E000(49209), itemId);
		if (_E002(itemId) is _E2D3 obj)
		{
			base._E003._E0D4(obj);
		}
		else
		{
			Debug.LogError(_E914._E000(49174));
		}
	}

	[ClientRpc]
	protected void RpcUpdateAccessStatus(string itemId, SearchedState state, CommandStatus status)
	{
		Debug.LogFormat(_E914._E000(49392), itemId, status);
		if (_E002(itemId) is _E2D3 obj)
		{
			base._E003._E0D7(obj, state, status);
		}
		else
		{
			Debug.LogError(_E914._E000(49361));
		}
	}

	[ClientRpc]
	protected void RpcSetSearched(string itemId, _E247 gridId)
	{
		Debug.Log(_E914._E000(49356) + itemId + _E914._E000(49316) + gridId.Id + _E914._E000(49298) + gridId.ParentId);
		Item item = _E002(itemId);
		_E23C obj = FindContainer(gridId) as _E23C;
		if (item != null && obj != null)
		{
			base._E003._E0D8(item, new _E362(obj, obj.ContainedItems[item]));
		}
		else
		{
			Debug.LogError(_E914._E000(49311));
		}
	}

	[ClientRpc]
	protected virtual void RpcStopSearching()
	{
		Debug.Log(_E914._E000(49521));
		base._E003._E0D9();
	}

	public override void _E121(_E4DC _E000, EBodyPart _E001, _E45F.EDamageType _E002)
	{
		_E000.Damage = ProceedDamageThroughArmor(_E000, _E001, _E002);
		_E11A(_E000, _E001);
	}

	[ClientRpc]
	protected virtual void RpcPlayerDied()
	{
	}

	protected void ProcessNetworkDeath()
	{
		NetworkHealthController._E004();
		Rigidbody component = WeaponRoot.parent.parent.GetComponent<Rigidbody>();
		if (component != null)
		{
			component.AddForce(this.m__E001.normalized * 130f, ForceMode.Impulse);
		}
	}

	[ClientRpc]
	public virtual void _E1E8()
	{
		_E65E.Instance._E003(base.PlayerId, EPhraseTrigger.OnEnemyDown, base.HealthStatus | base.Fraction, 0f);
	}

	[ClientRpc]
	protected virtual void RpcAcceptDownHealth(byte bodyPartByte, float damage, byte damageTypeByte)
	{
		NetworkHealthController._E002((EBodyPart)bodyPartByte, damage, (_E45F.EDamageType)damageTypeByte);
	}

	[ClientRpc]
	public virtual void _E1E9(byte _E000, float _E001)
	{
		NetworkHealthController._E005((EBodyPart)_E000, _E001);
	}

	[ClientRpc]
	public virtual void _E1EA(float _E000, float _E001)
	{
		NetworkHealthController._E006(_E000, _E001);
	}

	[ClientRpc]
	protected virtual void RpcAcceptCreatedEffect(string typeName, string itemId, byte bodyPartByte, float effectTime, float amount, byte statType, byte changeMethod)
	{
		_E476 obj = _E477._E000(typeName, (EBodyPart)bodyPartByte, effectTime, (EStat)statType, (EChangeMethod)changeMethod, amount, NetworkHealthController);
		if (obj == null)
		{
			Debug.LogErrorFormat(_E914._E000(49490), typeName, (EBodyPart)bodyPartByte);
			return;
		}
		if (!string.IsNullOrEmpty(itemId))
		{
			if (obj is _E45F.MedEffect)
			{
				_E2BF med = _E002(itemId) as _E2BF;
				(obj as _E45F.MedEffect).Med = med;
			}
			if (obj is _E45F.Healer)
			{
				(obj as _E45F.Healer).MedItem = _E002(itemId) as _E2BF;
			}
			if (obj is _E45F.FoodDrinkEffect)
			{
				_E28D foodDrink = _E002(itemId) as _E28D;
				(obj as _E45F.FoodDrinkEffect).FoodDrink = foodDrink;
				(obj as _E45F.FoodDrinkEffect).Amount = amount;
			}
			if (obj is _E45F.Stimulator)
			{
				(obj as _E45F.Stimulator).StimulatorInfo = new _E48F(effectTime, new _E490((EStat)statType, (EChangeMethod)changeMethod, amount));
			}
		}
		NetworkHealthController._E000(obj);
	}

	[ClientRpc]
	protected virtual void RpcAccecptDestroyedEffect(string typeName, string itemId, float itemResource, byte bodyPartByte, float effectTime, float amount, byte statType, byte changeMethod)
	{
		_E476 obj = _E477._E000(typeName, (EBodyPart)bodyPartByte, effectTime, (EStat)statType, (EChangeMethod)changeMethod, amount, NetworkHealthController);
		if (obj == null)
		{
			Debug.LogErrorFormat(_E914._E000(49490), typeName, (EBodyPart)bodyPartByte);
			return;
		}
		if (!string.IsNullOrEmpty(itemId))
		{
			if (obj is _E45F.MedEffect)
			{
				_E2BF obj2 = _E002(itemId) as _E2BF;
				obj2.hpResource = (int)itemResource;
				(obj as _E45F.MedEffect).Med = obj2;
			}
			if (obj is _E45F.Healer && _E002(itemId) is _E2BF obj3)
			{
				obj3.hpResource = (int)itemResource;
				(obj as _E45F.Healer).MedItem = obj3;
				obj3._E000();
			}
			if (obj is _E45F.FoodDrinkEffect)
			{
				_E28D foodDrink = _E002(itemId) as _E28D;
				(obj as _E45F.FoodDrinkEffect).FoodDrink = foodDrink;
			}
			if (obj is _E45F.Stimulator)
			{
				(obj as _E45F.Stimulator).StimulatorInfo = new _E48F(effectTime, new _E490((EStat)statType, (EChangeMethod)changeMethod, amount));
			}
		}
		NetworkHealthController._E001(obj);
	}

	[ClientRpc]
	public virtual void _E1EB(string _E000, float _E001)
	{
		if (Profile.Inventory._E001(_E000) is _E263 obj)
		{
			obj.Durability = _E001;
		}
	}

	[Command]
	protected virtual void CmdToggleGoggles()
	{
	}

	[ClientRpc]
	protected virtual void RpcToggleGoggles()
	{
	}

	[ClientRpc]
	public virtual void _E1EC(EPhraseTrigger _E000, float _E001)
	{
	}

	[Command]
	public virtual void _E1ED(EPhraseTrigger _E000, float _E001)
	{
		_E020(_E000, _E001);
	}

	[ClientRpc]
	public virtual void _E1EE(int _E000, Vector3 _E001, Vector3 _E002)
	{
		this.m__E001 = _E001;
		_E11E(EPhraseTrigger.OnBeingHurt, 0f);
		if (_E000 < 0 || UnityEngine.Random.Range(0, 100) > 70)
		{
			return;
		}
		if (UnityEngine.Random.Range(0, 100) > 30)
		{
			BaseSpeaker baseSpeaker = _E65E.Instance._E002(_E000);
			if (Vector3.Distance(baseSpeaker.transform.position, base.transform.position) > 10f)
			{
				_E65E.Instance._E003(_E000, EPhraseTrigger.OnEnemyShot, base.HealthStatus | base.Fraction, 0f);
			}
		}
		HitReaction.Hit(null, _E001.normalized, _E002, any: true);
	}

	[Command]
	public virtual void _E1EF(string _E000, float _E001)
	{
		bool flag = false;
		if (_E002(_E000) is _E28D obj)
		{
			_E476 obj2 = _healthController._E1C8(obj, _E001);
			if (obj2 == null)
			{
				flag = true;
			}
		}
		else
		{
			flag = true;
		}
		if (flag)
		{
			Debug.LogError(_E914._E000(49447));
		}
	}

	[Command]
	public virtual void _E1F0(string _E000, EBodyPart _E001)
	{
		if (_E002(_E000) is _E2BF obj)
		{
			_healthController._E1C7(obj, _E001);
		}
		else
		{
			Debug.LogError(_E914._E000(49438));
		}
	}

	[ClientRpc]
	protected virtual void RpcChangeSkillExperience(byte skillId, float value)
	{
		_E527 obj = base.Skills._E00C((ESkillId)skillId);
		if (obj == null)
		{
			Debug.LogError(_E914._E000(49651) + (ESkillId)skillId);
		}
		else
		{
			obj._E216(value, _E001: true);
		}
	}

	[ClientRpc]
	protected virtual void RpcChangeMasteringLevel(string weaponId, float value)
	{
		_E528 obj = ((!base.Skills.Mastering.ContainsKey(weaponId)) ? base.Skills._E00A(weaponId, value) : base.Skills.Mastering[weaponId]);
		obj._E216(value, _E001: true);
	}

	[Command]
	protected virtual void CmdInventoryDump()
	{
	}

	[ClientRpc]
	protected virtual void RpcInventoryDump(byte[] bytes)
	{
	}

	private new void _E002()
	{
	}

	protected static void InvokeCmdCmdKillMe(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(49633));
		}
		else
		{
			((NetworkPlayer)obj).CmdKillMe((EBodyPart)reader.ReadInt32(), reader.ReadSingle());
		}
	}

	protected static void InvokeCmdCmdPlayerInput(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(49605));
		}
		else
		{
			((NetworkPlayer)obj).CmdPlayerInput(reader.ReadPackedUInt64(), reader.ReadVector2(), reader.ReadVector2(), reader.ReadVector3(), reader.ReadBoolean(), reader.ReadBoolean(), reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle(), (int)reader.ReadPackedUInt32(), reader.ReadBoolean());
		}
	}

	protected static void InvokeCmdCmdSendP2PInput(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(49580));
		}
		else
		{
			((NetworkPlayer)obj).CmdSendP2PInput(_E913._E002(reader));
		}
	}

	protected static void InvokeCmdCmdSetDamageCoeff(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(50810));
		}
		else
		{
			((NetworkPlayer)obj)._E1E6(reader.ReadSingle());
		}
	}

	protected static void InvokeCmdCmdStopInteract(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(50758));
		}
		else
		{
			((NetworkPlayer)obj).CmdStopInteract(reader.ReadString(), reader.ReadPackedUInt32());
		}
	}

	protected static void InvokeCmdCmdSearchContent(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(50732));
		}
		else
		{
			((NetworkPlayer)obj).CmdSearchContent(reader.ReadString(), reader.ReadPackedUInt32());
		}
	}

	protected static void InvokeCmdCmdStopSearchContent(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(50937));
		}
		else
		{
			((NetworkPlayer)obj).CmdStopSearchContent();
		}
	}

	protected static void InvokeCmdCmdToggleGoggles(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(50890));
		}
		else
		{
			((NetworkPlayer)obj).CmdToggleGoggles();
		}
	}

	protected static void InvokeCmdCmdTriggerPhrase(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(50839));
		}
		else
		{
			((NetworkPlayer)obj)._E1ED((EPhraseTrigger)reader.ReadInt32(), reader.ReadSingle());
		}
	}

	protected static void InvokeCmdCmdApplyFoodDrink(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(51068));
		}
		else
		{
			((NetworkPlayer)obj)._E1EF(reader.ReadString(), reader.ReadSingle());
		}
	}

	protected static void InvokeCmdCmdApplyMed(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(51016));
		}
		else
		{
			((NetworkPlayer)obj)._E1F0(reader.ReadString(), (EBodyPart)reader.ReadInt32());
		}
	}

	protected static void InvokeCmdCmdInventoryDump(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(50962));
		}
		else
		{
			((NetworkPlayer)obj).CmdInventoryDump();
		}
	}

	public new void _E003(EBodyPart _E000, float _E001)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(51199));
			return;
		}
		if (base.isServer)
		{
			CmdKillMe(_E000, _E001);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)5);
		networkWriter.WritePackedUInt32((uint)NetworkPlayer.m__E003);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		networkWriter.Write((int)_E000);
		networkWriter.Write(_E001);
		SendCommandInternal(networkWriter, 0, _E914._E000(51146));
	}

	public new void _E004(ulong _E000, Vector2 _E001, Vector2 _E002, Vector3 _E003, bool _E004, bool _E005, float _E006, float _E007, float _E008, int _E009, bool _E00A)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(51120));
			return;
		}
		if (base.isServer)
		{
			CmdPlayerInput(_E000, _E001, _E002, _E003, _E004, _E005, _E006, _E007, _E008, _E009, _E00A);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)5);
		networkWriter.WritePackedUInt32((uint)NetworkPlayer.m__E004);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt64(_E000);
		networkWriter.Write(_E001);
		networkWriter.Write(_E002);
		networkWriter.Write(_E003);
		networkWriter.Write(_E004);
		networkWriter.Write(_E005);
		networkWriter.Write(_E006);
		networkWriter.Write(_E007);
		networkWriter.Write(_E008);
		networkWriter.WritePackedUInt32((uint)_E009);
		networkWriter.Write(_E00A);
		SendCommandInternal(networkWriter, 0, _E914._E000(51078));
	}

	public new void _E005(_E4C9 _E000)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(50295));
			return;
		}
		if (base.isServer)
		{
			CmdSendP2PInput(_E000);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)5);
		networkWriter.WritePackedUInt32((uint)NetworkPlayer.m__E005);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		_E913._E005(networkWriter, _E000);
		SendCommandInternal(networkWriter, 0, _E914._E000(50244));
	}

	public void _E006(float _E000)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(50228));
			return;
		}
		if (base.isServer)
		{
			_E1E6(_E000);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)5);
		networkWriter.WritePackedUInt32((uint)NetworkPlayer.m__E006);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(_E000);
		SendCommandInternal(networkWriter, 0, _E914._E000(50191));
	}

	public void _E007(string _E000, uint _E001)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(50429));
			return;
		}
		if (base.isServer)
		{
			CmdStopInteract(_E000, _E001);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)5);
		networkWriter.WritePackedUInt32((uint)NetworkPlayer.m__E00A);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(_E000);
		networkWriter.WritePackedUInt32(_E001);
		SendCommandInternal(networkWriter, 0, _E914._E000(50354));
	}

	public void _E008(string _E000, uint _E001)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(50338));
			return;
		}
		if (base.isServer)
		{
			CmdSearchContent(_E000, _E001);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)5);
		networkWriter.WritePackedUInt32((uint)NetworkPlayer.m__E00B);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(_E000);
		networkWriter.WritePackedUInt32(_E001);
		SendCommandInternal(networkWriter, 0, _E914._E000(50550));
	}

	public void _E009()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(50533));
			return;
		}
		if (base.isServer)
		{
			CmdStopSearchContent();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)5);
		networkWriter.WritePackedUInt32((uint)NetworkPlayer.m__E00C);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		SendCommandInternal(networkWriter, 0, _E914._E000(50493));
	}

	public void _E00A()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(50448));
			return;
		}
		if (base.isServer)
		{
			CmdToggleGoggles();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)5);
		networkWriter.WritePackedUInt32((uint)NetworkPlayer.m__E01A);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		SendCommandInternal(networkWriter, 0, _E914._E000(50660));
	}

	public void _E00B(EPhraseTrigger _E000, float _E001)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(50651));
			return;
		}
		if (base.isServer)
		{
			_E1ED(_E000, _E001);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)5);
		networkWriter.WritePackedUInt32((uint)NetworkPlayer.m__E01D);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		networkWriter.Write((int)_E000);
		networkWriter.Write(_E001);
		SendCommandInternal(networkWriter, 0, _E914._E000(50607));
	}

	public void _E00C(string _E000, float _E001)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(50590));
			return;
		}
		if (base.isServer)
		{
			_E1EF(_E000, _E001);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)5);
		networkWriter.WritePackedUInt32((uint)NetworkPlayer.m__E01F);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(_E000);
		networkWriter.Write(_E001);
		SendCommandInternal(networkWriter, 0, _E914._E000(55889));
	}

	public void _E00D(string _E000, EBodyPart _E001)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(55879));
			return;
		}
		if (base.isServer)
		{
			_E1F0(_E000, _E001);
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)5);
		networkWriter.WritePackedUInt32((uint)NetworkPlayer.m__E020);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(_E000);
		networkWriter.Write((int)_E001);
		SendCommandInternal(networkWriter, 0, _E914._E000(55824));
	}

	public void _E00E()
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(55836));
			return;
		}
		if (base.isServer)
		{
			CmdInventoryDump();
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)5);
		networkWriter.WritePackedUInt32((uint)NetworkPlayer.m__E023);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		SendCommandInternal(networkWriter, 0, _E914._E000(56016));
	}

	protected static void InvokeRpcRpcClientConfirmCallback(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(56007));
		}
		else
		{
			((NetworkPlayer)obj).RpcClientConfirmCallback(reader.ReadPackedUInt32(), reader.ReadString(), (int)reader.ReadPackedUInt32(), (byte)reader.ReadPackedUInt32());
		}
	}

	protected static void InvokeRpcRpcSetDamageCoeff(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(55952));
		}
		else
		{
			((NetworkPlayer)obj).RpcSetDamageCoeff(reader.ReadSingle());
		}
	}

	protected static void InvokeRpcRpcSwitchRenderers(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(56184));
		}
		else
		{
			((NetworkPlayer)obj)._E1E7((int)reader.ReadPackedUInt32());
		}
	}

	protected static void InvokeRpcRpcStartSearchingAction(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(56135));
		}
		else
		{
			((NetworkPlayer)obj).RpcStartSearchingAction(reader.ReadString());
		}
	}

	protected static void InvokeRpcRpcStopSearchingAction(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(56081));
		}
		else
		{
			((NetworkPlayer)obj).RpcStopSearchingAction(reader.ReadString());
		}
	}

	protected static void InvokeRpcRpcUpdateAccessStatus(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(56316));
		}
		else
		{
			((NetworkPlayer)obj).RpcUpdateAccessStatus(reader.ReadString(), (SearchedState)reader.ReadInt32(), (CommandStatus)reader.ReadInt32());
		}
	}

	protected static void InvokeRpcRpcSetSearched(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(56264));
		}
		else
		{
			((NetworkPlayer)obj).RpcSetSearched(reader.ReadString(), _E913._E006(reader));
		}
	}

	protected static void InvokeRpcRpcStopSearching(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(56211));
		}
		else
		{
			((NetworkPlayer)obj).RpcStopSearching();
		}
	}

	protected static void InvokeRpcRpcPlayerDied(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(55412));
		}
		else
		{
			((NetworkPlayer)obj).RpcPlayerDied();
		}
	}

	protected static void InvokeRpcRpcEnemyKilled(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(55384));
		}
		else
		{
			((NetworkPlayer)obj)._E1E8();
		}
	}

	protected static void InvokeRpcRpcAcceptDownHealth(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(55331));
		}
		else
		{
			((NetworkPlayer)obj).RpcAcceptDownHealth((byte)reader.ReadPackedUInt32(), reader.ReadSingle(), (byte)reader.ReadPackedUInt32());
		}
	}

	protected static void InvokeRpcRpcSyncHealth(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(55305));
		}
		else
		{
			((NetworkPlayer)obj)._E1E9((byte)reader.ReadPackedUInt32(), reader.ReadSingle());
		}
	}

	protected static void InvokeRpcRpcSyncHidrationAndEnergy(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(55533));
		}
		else
		{
			((NetworkPlayer)obj)._E1EA(reader.ReadSingle(), reader.ReadSingle());
		}
	}

	protected static void InvokeRpcRpcAcceptCreatedEffect(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(55485));
		}
		else
		{
			((NetworkPlayer)obj).RpcAcceptCreatedEffect(reader.ReadString(), reader.ReadString(), (byte)reader.ReadPackedUInt32(), reader.ReadSingle(), reader.ReadSingle(), (byte)reader.ReadPackedUInt32(), (byte)reader.ReadPackedUInt32());
		}
	}

	protected static void InvokeRpcRpcAccecptDestroyedEffect(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(55432));
		}
		else
		{
			((NetworkPlayer)obj).RpcAccecptDestroyedEffect(reader.ReadString(), reader.ReadString(), reader.ReadSingle(), (byte)reader.ReadPackedUInt32(), reader.ReadSingle(), reader.ReadSingle(), (byte)reader.ReadPackedUInt32(), (byte)reader.ReadPackedUInt32());
		}
	}

	protected static void InvokeRpcRpcArmorPointsChange(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(55640));
		}
		else
		{
			((NetworkPlayer)obj)._E1EB(reader.ReadString(), reader.ReadSingle());
		}
	}

	protected static void InvokeRpcRpcToggleGoggles(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(55589));
		}
		else
		{
			((NetworkPlayer)obj).RpcToggleGoggles();
		}
	}

	protected static void InvokeRpcRpcTriggerPhrase(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(55566));
		}
		else
		{
			((NetworkPlayer)obj)._E1EC((EPhraseTrigger)reader.ReadInt32(), reader.ReadSingle());
		}
	}

	protected static void InvokeRpcRpcBeeingHit(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(55767));
		}
		else
		{
			((NetworkPlayer)obj)._E1EE((int)reader.ReadPackedUInt32(), reader.ReadVector3(), reader.ReadVector3());
		}
	}

	protected static void InvokeRpcRpcChangeSkillExperience(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(55732));
		}
		else
		{
			((NetworkPlayer)obj).RpcChangeSkillExperience((byte)reader.ReadPackedUInt32(), reader.ReadSingle());
		}
	}

	protected static void InvokeRpcRpcChangeMasteringLevel(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(55685));
		}
		else
		{
			((NetworkPlayer)obj).RpcChangeMasteringLevel(reader.ReadString(), reader.ReadSingle());
		}
	}

	protected static void InvokeRpcRpcInventoryDump(NetworkBehaviour obj, NetworkReader reader)
	{
		if (!NetworkClient.active)
		{
			Debug.LogError(_E914._E000(56919));
		}
		else
		{
			((NetworkPlayer)obj).RpcInventoryDump(reader.ReadBytesAndSize());
		}
	}

	public void _E00F(uint _E000, string _E001, int _E002, byte _E003)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(56888));
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)2);
		networkWriter.WritePackedUInt32((uint)NetworkPlayer.m__E007);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32(_E000);
		networkWriter.Write(_E001);
		networkWriter.WritePackedUInt32((uint)_E002);
		networkWriter.WritePackedUInt32(_E003);
		SendRPCInternal(networkWriter, 0, _E914._E000(57072));
	}

	public void _E010(float _E000)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(57071));
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)2);
		networkWriter.WritePackedUInt32((uint)NetworkPlayer.m__E008);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(_E000);
		SendRPCInternal(networkWriter, 0, _E914._E000(57022));
	}

	public void _E011(int _E000)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(57004));
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)2);
		networkWriter.WritePackedUInt32((uint)NetworkPlayer.m__E009);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)_E000);
		SendRPCInternal(networkWriter, 0, _E914._E000(57186));
	}

	public void _E012(string _E000)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(57175));
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)2);
		networkWriter.WritePackedUInt32((uint)NetworkPlayer.m__E00D);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(_E000);
		SendRPCInternal(networkWriter, 0, _E914._E000(57128));
	}

	public new void _E013(string _E000)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(57088));
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)2);
		networkWriter.WritePackedUInt32((uint)NetworkPlayer.m__E00E);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(_E000);
		SendRPCInternal(networkWriter, 0, _E914._E000(57306));
	}

	public void _E014(string _E000, SearchedState _E001, CommandStatus _E002)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(57267));
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)2);
		networkWriter.WritePackedUInt32((uint)NetworkPlayer.m__E00F);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(_E000);
		networkWriter.Write((int)_E001);
		networkWriter.Write((int)_E002);
		SendRPCInternal(networkWriter, 0, _E914._E000(57222));
	}

	public void _E015(string _E000, _E247 _E001)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(56440));
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)2);
		networkWriter.WritePackedUInt32((uint)NetworkPlayer.m__E010);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(_E000);
		_E913._E007(networkWriter, _E001);
		SendRPCInternal(networkWriter, 0, _E914._E000(56394));
	}

	public void _E016()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(56379));
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)2);
		networkWriter.WritePackedUInt32((uint)NetworkPlayer.m__E011);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		SendRPCInternal(networkWriter, 0, _E914._E000(56331));
	}

	public void _E017()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(56570));
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)2);
		networkWriter.WritePackedUInt32((uint)NetworkPlayer.m__E012);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		SendRPCInternal(networkWriter, 0, _E914._E000(56517));
	}

	public void _E018()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(56503));
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)2);
		networkWriter.WritePackedUInt32((uint)NetworkPlayer.m__E013);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		SendRPCInternal(networkWriter, 0, _E914._E000(56449));
	}

	public void _E019(byte _E000, float _E001, byte _E002)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(56690));
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)2);
		networkWriter.WritePackedUInt32((uint)NetworkPlayer.m__E014);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32(_E000);
		networkWriter.Write(_E001);
		networkWriter.WritePackedUInt32(_E002);
		SendRPCInternal(networkWriter, 0, _E914._E000(56647));
	}

	public void _E01A(byte _E000, float _E001)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(56635));
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)2);
		networkWriter.WritePackedUInt32((uint)NetworkPlayer.m__E015);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32(_E000);
		networkWriter.Write(_E001);
		SendRPCInternal(networkWriter, 0, _E914._E000(56582));
	}

	public void _E01B(float _E000, float _E001)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(56816));
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)2);
		networkWriter.WritePackedUInt32((uint)NetworkPlayer.m__E016);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(_E000);
		networkWriter.Write(_E001);
		SendRPCInternal(networkWriter, 0, _E914._E000(56783));
	}

	public void _E01C(string _E000, string _E001, byte _E002, float _E003, float _E004, byte _E005, byte _E006)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(56741));
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)2);
		networkWriter.WritePackedUInt32((uint)NetworkPlayer.m__E017);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(_E000);
		networkWriter.Write(_E001);
		networkWriter.WritePackedUInt32(_E002);
		networkWriter.Write(_E003);
		networkWriter.Write(_E004);
		networkWriter.WritePackedUInt32(_E005);
		networkWriter.WritePackedUInt32(_E006);
		SendRPCInternal(networkWriter, 0, _E914._E000(53887));
	}

	public void _E01D(string _E000, string _E001, float _E002, byte _E003, float _E004, float _E005, byte _E006, byte _E007)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(53840));
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)2);
		networkWriter.WritePackedUInt32((uint)NetworkPlayer.m__E018);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(_E000);
		networkWriter.Write(_E001);
		networkWriter.Write(_E002);
		networkWriter.WritePackedUInt32(_E003);
		networkWriter.Write(_E004);
		networkWriter.Write(_E005);
		networkWriter.WritePackedUInt32(_E006);
		networkWriter.WritePackedUInt32(_E007);
		SendRPCInternal(networkWriter, 0, _E914._E000(53807));
	}

	public void _E01E(string _E000, float _E001)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(53765));
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)2);
		networkWriter.WritePackedUInt32((uint)NetworkPlayer.m__E019);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(_E000);
		networkWriter.Write(_E001);
		SendRPCInternal(networkWriter, 0, _E914._E000(53977));
	}

	public void _E01F()
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(53964));
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)2);
		networkWriter.WritePackedUInt32((uint)NetworkPlayer.m__E01B);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		SendRPCInternal(networkWriter, 0, _E914._E000(53916));
	}

	public void _E020(EPhraseTrigger _E000, float _E001)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(54131));
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)2);
		networkWriter.WritePackedUInt32((uint)NetworkPlayer.m__E01C);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		networkWriter.Write((int)_E000);
		networkWriter.Write(_E001);
		SendRPCInternal(networkWriter, 0, _E914._E000(54083));
	}

	public void _E021(int _E000, Vector3 _E001, Vector3 _E002)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(54066));
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)2);
		networkWriter.WritePackedUInt32((uint)NetworkPlayer.m__E01E);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32((uint)_E000);
		networkWriter.Write(_E001);
		networkWriter.Write(_E002);
		SendRPCInternal(networkWriter, 0, _E914._E000(54046));
	}

	public void _E022(byte _E000, float _E001)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(54025));
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)2);
		networkWriter.WritePackedUInt32((uint)NetworkPlayer.m__E021);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		networkWriter.WritePackedUInt32(_E000);
		networkWriter.Write(_E001);
		SendRPCInternal(networkWriter, 0, _E914._E000(54209));
	}

	public void _E023(string _E000, float _E001)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(54200));
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)2);
		networkWriter.WritePackedUInt32((uint)NetworkPlayer.m__E022);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		networkWriter.Write(_E000);
		networkWriter.Write(_E001);
		SendRPCInternal(networkWriter, 0, _E914._E000(53361));
	}

	public void _E024(byte[] _E000)
	{
		if (!NetworkServer.active)
		{
			Debug.LogError(_E914._E000(53353));
			return;
		}
		NetworkWriter networkWriter = new NetworkWriter();
		networkWriter.Write((short)0);
		networkWriter.Write((short)2);
		networkWriter.WritePackedUInt32((uint)NetworkPlayer.m__E024);
		networkWriter.Write(GetComponent<NetworkIdentity>().netId);
		networkWriter.WriteBytesFull(_E000);
		SendRPCInternal(networkWriter, 0, _E914._E000(53305));
	}

	static NetworkPlayer()
	{
		NetworkPlayer.m__E003 = -249139387;
		NetworkBehaviour.RegisterCommandDelegate(typeof(NetworkPlayer), NetworkPlayer.m__E003, InvokeCmdCmdKillMe);
		NetworkPlayer.m__E004 = 1930730778;
		NetworkBehaviour.RegisterCommandDelegate(typeof(NetworkPlayer), NetworkPlayer.m__E004, InvokeCmdCmdPlayerInput);
		NetworkPlayer.m__E005 = 2102444979;
		NetworkBehaviour.RegisterCommandDelegate(typeof(NetworkPlayer), NetworkPlayer.m__E005, InvokeCmdCmdSendP2PInput);
		NetworkPlayer.m__E006 = 1769900727;
		NetworkBehaviour.RegisterCommandDelegate(typeof(NetworkPlayer), NetworkPlayer.m__E006, InvokeCmdCmdSetDamageCoeff);
		NetworkPlayer.m__E00A = -335664441;
		NetworkBehaviour.RegisterCommandDelegate(typeof(NetworkPlayer), NetworkPlayer.m__E00A, InvokeCmdCmdStopInteract);
		NetworkPlayer.m__E00B = 1961573666;
		NetworkBehaviour.RegisterCommandDelegate(typeof(NetworkPlayer), NetworkPlayer.m__E00B, InvokeCmdCmdSearchContent);
		NetworkPlayer.m__E00C = -795093056;
		NetworkBehaviour.RegisterCommandDelegate(typeof(NetworkPlayer), NetworkPlayer.m__E00C, InvokeCmdCmdStopSearchContent);
		NetworkPlayer.m__E01A = -2138577201;
		NetworkBehaviour.RegisterCommandDelegate(typeof(NetworkPlayer), NetworkPlayer.m__E01A, InvokeCmdCmdToggleGoggles);
		NetworkPlayer.m__E01D = -1981236734;
		NetworkBehaviour.RegisterCommandDelegate(typeof(NetworkPlayer), NetworkPlayer.m__E01D, InvokeCmdCmdTriggerPhrase);
		NetworkPlayer.m__E01F = -1865438789;
		NetworkBehaviour.RegisterCommandDelegate(typeof(NetworkPlayer), NetworkPlayer.m__E01F, InvokeCmdCmdApplyFoodDrink);
		NetworkPlayer.m__E020 = -1414617747;
		NetworkBehaviour.RegisterCommandDelegate(typeof(NetworkPlayer), NetworkPlayer.m__E020, InvokeCmdCmdApplyMed);
		NetworkPlayer.m__E023 = -1832338207;
		NetworkBehaviour.RegisterCommandDelegate(typeof(NetworkPlayer), NetworkPlayer.m__E023, InvokeCmdCmdInventoryDump);
		NetworkPlayer.m__E007 = -392642507;
		NetworkBehaviour.RegisterRpcDelegate(typeof(NetworkPlayer), NetworkPlayer.m__E007, InvokeRpcRpcClientConfirmCallback);
		NetworkPlayer.m__E008 = 343818253;
		NetworkBehaviour.RegisterRpcDelegate(typeof(NetworkPlayer), NetworkPlayer.m__E008, InvokeRpcRpcSetDamageCoeff);
		NetworkPlayer.m__E009 = -2029650985;
		NetworkBehaviour.RegisterRpcDelegate(typeof(NetworkPlayer), NetworkPlayer.m__E009, InvokeRpcRpcSwitchRenderers);
		NetworkPlayer.m__E00D = -1957940333;
		NetworkBehaviour.RegisterRpcDelegate(typeof(NetworkPlayer), NetworkPlayer.m__E00D, InvokeRpcRpcStartSearchingAction);
		NetworkPlayer.m__E00E = -1238757687;
		NetworkBehaviour.RegisterRpcDelegate(typeof(NetworkPlayer), NetworkPlayer.m__E00E, InvokeRpcRpcStopSearchingAction);
		NetworkPlayer.m__E00F = 1946162020;
		NetworkBehaviour.RegisterRpcDelegate(typeof(NetworkPlayer), NetworkPlayer.m__E00F, InvokeRpcRpcUpdateAccessStatus);
		NetworkPlayer.m__E010 = -1821332252;
		NetworkBehaviour.RegisterRpcDelegate(typeof(NetworkPlayer), NetworkPlayer.m__E010, InvokeRpcRpcSetSearched);
		NetworkPlayer.m__E011 = 2046473907;
		NetworkBehaviour.RegisterRpcDelegate(typeof(NetworkPlayer), NetworkPlayer.m__E011, InvokeRpcRpcStopSearching);
		NetworkPlayer.m__E012 = 1943776490;
		NetworkBehaviour.RegisterRpcDelegate(typeof(NetworkPlayer), NetworkPlayer.m__E012, InvokeRpcRpcPlayerDied);
		NetworkPlayer.m__E013 = -564706240;
		NetworkBehaviour.RegisterRpcDelegate(typeof(NetworkPlayer), NetworkPlayer.m__E013, InvokeRpcRpcEnemyKilled);
		NetworkPlayer.m__E014 = -2037601397;
		NetworkBehaviour.RegisterRpcDelegate(typeof(NetworkPlayer), NetworkPlayer.m__E014, InvokeRpcRpcAcceptDownHealth);
		NetworkPlayer.m__E015 = 1622233948;
		NetworkBehaviour.RegisterRpcDelegate(typeof(NetworkPlayer), NetworkPlayer.m__E015, InvokeRpcRpcSyncHealth);
		NetworkPlayer.m__E016 = -1691042855;
		NetworkBehaviour.RegisterRpcDelegate(typeof(NetworkPlayer), NetworkPlayer.m__E016, InvokeRpcRpcSyncHidrationAndEnergy);
		NetworkPlayer.m__E017 = -875210356;
		NetworkBehaviour.RegisterRpcDelegate(typeof(NetworkPlayer), NetworkPlayer.m__E017, InvokeRpcRpcAcceptCreatedEffect);
		NetworkPlayer.m__E018 = 65847916;
		NetworkBehaviour.RegisterRpcDelegate(typeof(NetworkPlayer), NetworkPlayer.m__E018, InvokeRpcRpcAccecptDestroyedEffect);
		NetworkPlayer.m__E019 = -898573523;
		NetworkBehaviour.RegisterRpcDelegate(typeof(NetworkPlayer), NetworkPlayer.m__E019, InvokeRpcRpcArmorPointsChange);
		NetworkPlayer.m__E01B = 447819449;
		NetworkBehaviour.RegisterRpcDelegate(typeof(NetworkPlayer), NetworkPlayer.m__E01B, InvokeRpcRpcToggleGoggles);
		NetworkPlayer.m__E01C = 605159916;
		NetworkBehaviour.RegisterRpcDelegate(typeof(NetworkPlayer), NetworkPlayer.m__E01C, InvokeRpcRpcTriggerPhrase);
		NetworkPlayer.m__E01E = 1027122222;
		NetworkBehaviour.RegisterRpcDelegate(typeof(NetworkPlayer), NetworkPlayer.m__E01E, InvokeRpcRpcBeeingHit);
		NetworkPlayer.m__E021 = 1115725094;
		NetworkBehaviour.RegisterRpcDelegate(typeof(NetworkPlayer), NetworkPlayer.m__E021, InvokeRpcRpcChangeSkillExperience);
		NetworkPlayer.m__E022 = -911913671;
		NetworkBehaviour.RegisterRpcDelegate(typeof(NetworkPlayer), NetworkPlayer.m__E022, InvokeRpcRpcChangeMasteringLevel);
		NetworkPlayer.m__E024 = 754058443;
		NetworkBehaviour.RegisterRpcDelegate(typeof(NetworkPlayer), NetworkPlayer.m__E024, InvokeRpcRpcInventoryDump);
		NetworkCRC.RegisterBehaviour(_E914._E000(53288), 0);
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
