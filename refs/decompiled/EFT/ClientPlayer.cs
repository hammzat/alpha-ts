using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using Comfort.Common;
using ComponentAce.Compression.Libs.zlib;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.Networking;

namespace EFT;

internal sealed class ClientPlayer : NetworkPlayer
{
	private sealed class _E6FE
	{
		private readonly ClientPlayer m__E000;

		private readonly _E702 _E001;

		private readonly _E1E0 _E002;

		private _E456 _E003 = _E456.DEFAULT_CLIENT2_SERVER_PACKET;

		internal _E6FE(ClientPlayer _E000, _E702 _E001)
		{
			this.m__E000 = _E000;
			this._E001 = _E001;
			byte[] array = new byte[10000];
			_E002 = new _E1D3(array);
		}

		public void _E000(_E456 _E000)
		{
			_E002.Reset();
			_E002._E0AF((byte)150);
			_E456._E000(_E002, _E000, _E003);
			_E002._E0B2();
			if (_E003.FrameId > _E000.FrameId)
			{
				UnityEngine.Debug.LogErrorFormat(_E914._E000(42863), _E003.FrameId, _E000.FrameId);
			}
			_E003 = _E000;
			byte[] buffer = _E002.Buffer;
			int bytesWritten = _E002.BytesWritten;
			ArraySegment<byte> arraySegment = new ArraySegment<byte>(buffer, 0, bytesWritten);
			_E001(ref arraySegment, PacketPriority.Critical);
		}
	}

	private sealed class _E6FF : PlayerInventoryController
	{
		[CompilerGenerated]
		private sealed class _E700<_E000> where _E000 : _E400
		{
			internal uint _E000;

			internal Action<_E000, _E8D5, int, bool> _E001;

			internal _E000 _E002;

			internal _E8D5 _E003;

			internal void _E000(Result<int, bool> _E000)
			{
				UnityEngine.Debug.Log(_E914._E000(42909) + this._E000);
				if (_E000.Succeed)
				{
					_E001(_E002, _E003, _E000.Value0, _E000.Value1);
					return;
				}
				_E002._E1A5();
				_E003(_E000.Error);
			}
		}

		[CompilerGenerated]
		private sealed class _E701
		{
			internal _E417 _E000;

			internal _E8D5 _E001;

			internal void _E000(_E417 _E000, _E8D5 _E001, int _E002, bool _E003)
			{
				this._E000._E1A5();
				this._E001();
			}
		}

		private new DateTime m__E000;

		[CompilerGenerated]
		private new static _E8D5 m__E001;

		private new ClientPlayer _E000 => (ClientPlayer)_player;

		internal _E6FF(ClientPlayer _E000, Profile _E001)
			: base(_E000, _E001)
		{
		}

		private new void _E000(int _E000, bool _E001, _E400 _E002)
		{
			if (_E000 != Inventory._E005())
			{
				UnityEngine.Debug.LogError(_E914._E000(42807) + ((!_E001) ? _E914._E000(42769) : _E914._E000(42792)) + _E914._E000(24357) + _E002);
				if ((DateTime.Now - this.m__E000).TotalSeconds >= 30.0)
				{
					this._E000._E00E();
				}
				this.m__E000 = DateTime.Now;
			}
		}

		private new uint _E001<_E000>(_E000 _E000, _E8D5 _E001, Action<_E000, _E8D5, int, bool> _E002) where _E000 : _E400
		{
			uint num = this._E000._E003();
			UnityEngine.Debug.Log(_E914._E000(42779) + num);
			_E8D7<int, bool> value = delegate(Result<int, bool> result)
			{
				UnityEngine.Debug.Log(_E914._E000(42909) + num);
				if (result.Succeed)
				{
					_E002(_E000, _E001, result.Value0, result.Value1);
				}
				else
				{
					_E000._E1A5();
					_E001(result.Error);
				}
			};
			this._E000.m__E005[num] = value;
			return num;
		}

		internal override void Execute(_E400 operation, _E8D5 callback)
		{
			if (callback == null)
			{
				callback = delegate
				{
				};
			}
			uint callbackId = _E001(operation, callback, delegate(_E400 _E000, _E8D5 _E001, int _E002, bool _E003)
			{
				base.Execute(_E000, _E001);
			});
			using MemoryStream memoryStream = new MemoryStream();
			using BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
			binaryWriter._E000(_E3FD._E005(operation));
			this._E000.m__E003._E003(new _E4DB
			{
				CallbackId = callbackId,
				CommandBytes = memoryStream.ToArray(),
				InventoryHashSum = Inventory._E005()
			});
		}

		protected override void Execute(_E417 operation, _E8D5 callback)
		{
			UnityEngine.Debug.Log(_E914._E000(43001) + operation._E001.Id);
			uint num = _E001(operation, callback, delegate
			{
				operation._E1A5();
				callback();
			});
			this._E000._E008(operation._E001.Id, num);
		}

		protected override void ExecuteStop(_E417 operation)
		{
			operation.Terminating = true;
			UnityEngine.Debug.Log(_E914._E000(42953) + operation._E001.Id);
			this._E000._E009();
		}

		public new void _E002()
		{
			if (((_E32E)this)._E002 != null)
			{
				base.ExecuteStop(((_E32E)this)._E002);
			}
		}

		[CompilerGenerated]
		private static void _E003(string _E000)
		{
		}

		[CompilerGenerated]
		private new void _E004(_E400 _E000, _E8D5 _E001, int _E002, bool _E003)
		{
			base.Execute(_E000, _E001);
		}
	}

	public delegate void _E702(ref ArraySegment<byte> _E000, PacketPriority _E001);

	[CompilerGenerated]
	private sealed class _E703
	{
		internal _E8D5 _E000;

		internal void _E000(bool _E000)
		{
			if (_E000)
			{
				this._E000();
			}
			else
			{
				this._E000(_E914._E000(42082));
			}
		}
	}

	[CompilerGenerated]
	private sealed class _E704
	{
		internal bool _E000;

		internal Process<EmptyHandsController, _E49E> _E001;

		internal Action _E002;

		internal ClientPlayer _E003;

		internal EmptyHandsController _E000()
		{
			return ClientEmptyHandsController._E000(_E003);
		}

		internal void _E001()
		{
			if (this._E000)
			{
				uint callbackId = _E003._E001(this._E001._E001);
				_E003.m__E000.OperationType = _E4CF.EOperationType.CreateEmptyHands;
				_E003.m__E000.CallbackId = callbackId;
			}
		}

		internal void _E002(string _E000)
		{
			ClientPlayer._E000(_E000, this._E002);
		}
	}

	[CompilerGenerated]
	private sealed class _E705
	{
		internal Weapon _E000;

		internal Process<FirearmController, _E49F> _E001;

		internal Action _E002;

		internal ClientPlayer _E003;

		internal FirearmController _E000()
		{
			return ClientFirearmController._E000(_E003, this._E000);
		}

		internal void _E001()
		{
			uint callbackId = _E003._E001(this._E001._E001);
			_E003.m__E000.OperationType = _E4CF.EOperationType.CreateFirearm;
			_E003.m__E000.CallbackId = callbackId;
			_E003.m__E000.ItemId = this._E000.Id;
		}

		internal void _E002(string _E000)
		{
			ClientPlayer._E000(_E000, this._E002);
		}
	}

	[CompilerGenerated]
	private sealed class _E706
	{
		internal _E31D _E000;

		internal Process<GrenadeController, _E4A0> _E001;

		internal Action _E002;

		internal ClientPlayer _E003;

		internal GrenadeController _E000()
		{
			return ClientGrenadeController._E000(_E003, this._E000);
		}

		internal void _E001()
		{
			uint callbackId = _E003._E001(this._E001._E001);
			_E003.m__E000.OperationType = _E4CF.EOperationType.CreateGrenade;
			_E003.m__E000.CallbackId = callbackId;
			_E003.m__E000.ItemId = this._E000.Id;
		}

		internal void _E002(string _E000)
		{
			ClientPlayer._E000(_E000, this._E002);
		}
	}

	[CompilerGenerated]
	private sealed class _E707
	{
		internal _E2BF _E000;

		internal Process<MedsController, _E4A1> _E001;

		internal Action _E002;

		internal ClientPlayer _E003;

		internal MedsController _E000()
		{
			return ClientMedsController._E000(_E003, this._E000);
		}

		internal void _E001()
		{
			uint callbackId = _E003._E001(this._E001._E001);
			_E003.m__E000.OperationType = _E4CF.EOperationType.CreateMeds;
			_E003.m__E000.CallbackId = callbackId;
			_E003.m__E000.ItemId = this._E000.Id;
		}

		internal void _E002(string _E000)
		{
			ClientPlayer._E000(_E000, this._E002);
		}
	}

	[CompilerGenerated]
	private sealed class _E708
	{
		internal _E28D _E000;

		internal Process<FoodDrinkController, _E4A3> _E001;

		internal Action _E002;

		internal ClientPlayer _E003;

		internal FoodDrinkController _E000()
		{
			return ClientFoodDrinkController._E000(_E003, this._E000);
		}

		internal void _E001()
		{
			uint callbackId = _E003._E001(this._E001._E001);
			_E003.m__E000.OperationType = _E4CF.EOperationType.CreateFoodDrink;
			_E003.m__E000.CallbackId = callbackId;
			_E003.m__E000.ItemId = this._E000.Id;
		}

		internal void _E002(string _E000)
		{
			ClientPlayer._E000(_E000, this._E002);
		}
	}

	[CompilerGenerated]
	private sealed class _E709
	{
		internal _E2AC _E000;

		internal Process<KnifeController, _E4A2> _E001;

		internal Action _E002;

		internal ClientPlayer _E003;

		internal KnifeController _E000()
		{
			return ClientKnifeController._E000(_E003, this._E000);
		}

		internal void _E001()
		{
			uint callbackId = _E003._E001(this._E001._E001);
			_E003.m__E000.OperationType = _E4CF.EOperationType.CreateKnife;
			_E003.m__E000.CallbackId = callbackId;
			_E003.m__E000.ItemId = this._E000.Id;
		}

		internal void _E002(string _E000)
		{
			ClientPlayer._E000(_E000, this._E002);
		}
	}

	[CompilerGenerated]
	private sealed class _E70A
	{
		internal _E31D _E000;

		internal Process<QuickGrenadeThrowController, _E4A5> _E001;

		internal Action _E002;

		internal ClientPlayer _E003;

		internal QuickGrenadeThrowController _E000()
		{
			return ClientQuickGrenadeThrowController._E000(_E003, this._E000);
		}

		internal void _E001()
		{
			uint callbackId = _E003._E001(this._E001._E001);
			_E003.m__E000.OperationType = _E4CF.EOperationType.CreateQuickGrenadeThrow;
			_E003.m__E000.CallbackId = callbackId;
			_E003.m__E000.ItemId = this._E000.Id;
		}

		internal void _E002(string _E000)
		{
			ClientPlayer._E000(_E000, this._E002);
		}
	}

	[CompilerGenerated]
	private sealed class _E70B
	{
		internal _E2AC _E000;

		internal Process<QuickKnifeKickController, _E4A6> _E001;

		internal Action _E002;

		internal ClientPlayer _E003;

		internal QuickKnifeKickController _E000()
		{
			return ClientQuickKnifeKickController._E000(_E003, this._E000);
		}

		internal void _E001()
		{
			uint callbackId = _E003._E001(this._E001._E001);
			_E003.m__E000.OperationType = _E4CF.EOperationType.CreateQuickKnifeKick;
			_E003.m__E000.CallbackId = callbackId;
			_E003.m__E000.ItemId = this._E000.Id;
		}

		internal void _E002(string _E000)
		{
			ClientPlayer._E000(_E000, this._E002);
		}
	}

	[CompilerGenerated]
	private sealed class _E70C
	{
		internal uint _E000;

		internal Action<bool> _E001;

		internal void _E000(Result<int, bool> _E000)
		{
			UnityEngine.Debug.Log(_E914._E000(42091) + this._E000 + (string.IsNullOrEmpty(_E000.Error) ? string.Empty : (_E914._E000(42048) + _E000.Error)));
			_E001(_E000.Succeed);
		}
	}

	[CompilerGenerated]
	private sealed class _E70D
	{
		internal _E6FF _E000;

		internal Profile _E001;

		internal ClientPlayer _E002;

		internal PlayerInventoryController _E000()
		{
			return this._E000;
		}

		internal _E494 _E001()
		{
			return _E493._E001(_E002, this._E001.Health, this._E000);
		}
	}

	[CompilerGenerated]
	private sealed class _E70E
	{
		internal LootableContainer _E000;

		internal ClientPlayer _E001;

		internal void _E000()
		{
			_E001.m__E002.Id = this._E000.Id;
			_E001.m__E002.EInteractionType = EInteractionType.Close;
			this._E000._E0BF(EInteractionType.Close);
			if (_E001.MovementContext.LevelOnApproachStart > 0f)
			{
				_E001.MovementContext._E013(_E001.MovementContext.LevelOnApproachStart, _E001: false, 1f);
				_E001.MovementContext.LevelOnApproachStart = -1f;
			}
		}
	}

	private new _E4CF m__E000;

	private new _E4CC m__E001;

	private new _E4CA m__E002;

	private new _E456 m__E003;

	private new _E6FE m__E004;

	private new readonly Dictionary<uint, _E8D7<int, bool>> m__E005 = new Dictionary<uint, _E8D7<int, bool>>();

	private new uint m__E006;

	private new _E70F m__E007;

	public bool TranslateNetCommands;

	public Vector2 LastDirection;

	private new byte m__E008;

	public override void _E11B(_E355 _E000, _E8D5 _E001)
	{
		string id = _E000.RootItem.Id;
		uint callbackId = this._E001(delegate(bool flag)
		{
			if (flag)
			{
				_E001();
			}
			else
			{
				_E001(_E914._E000(42082));
			}
		});
		this.m__E001.Interact = true;
		this.m__E001.LootId = id;
		this.m__E001.CallbackId = callbackId;
	}

	protected override void DropCurrentController(Action callback, bool fastDrop)
	{
		this.m__E000.OperationType = ((!fastDrop) ? _E4CF.EOperationType.Drop : _E4CF.EOperationType.FastDrop);
		base.DropCurrentController(callback, fastDrop);
	}

	protected override void Proceed(bool withNetwork, _E8D6<_E49E> callback, bool scheduled = true)
	{
		Func<EmptyHandsController> func = () => ClientEmptyHandsController._E000(this);
		Process<EmptyHandsController, _E49E> process = new Process<EmptyHandsController, _E49E>(this, func, null);
		Action action = delegate
		{
			if (withNetwork)
			{
				uint callbackId = _E001(process._E001);
				this.m__E000.OperationType = _E4CF.EOperationType.CreateEmptyHands;
				this.m__E000.CallbackId = callbackId;
			}
		};
		process._E000(delegate(string _E000)
		{
			ClientPlayer._E000(_E000, action);
		}, callback, scheduled);
	}

	protected override void Proceed(Weapon weapon, _E8D6<_E49F> callback, bool scheduled = true)
	{
		Func<FirearmController> func = () => ClientFirearmController._E000(this, weapon);
		Process<FirearmController, _E49F> process = new Process<FirearmController, _E49F>(this, func, weapon, _E003: false, AbstractProcess.Completion.Sync, AbstractProcess.Confirmation.Unknown);
		Action action = delegate
		{
			uint callbackId = _E001(process._E001);
			this.m__E000.OperationType = _E4CF.EOperationType.CreateFirearm;
			this.m__E000.CallbackId = callbackId;
			this.m__E000.ItemId = weapon.Id;
		};
		process._E000(delegate(string _E000)
		{
			ClientPlayer._E000(_E000, action);
		}, callback, scheduled);
	}

	protected override void Proceed(_E31D throwWeap, _E8D6<_E4A0> callback, bool scheduled = true)
	{
		Func<GrenadeController> func = () => ClientGrenadeController._E000(this, throwWeap);
		Process<GrenadeController, _E4A0> process = new Process<GrenadeController, _E4A0>(this, func, throwWeap, _E003: false, AbstractProcess.Completion.Sync, AbstractProcess.Confirmation.Unknown);
		Action action = delegate
		{
			uint callbackId = _E001(process._E001);
			this.m__E000.OperationType = _E4CF.EOperationType.CreateGrenade;
			this.m__E000.CallbackId = callbackId;
			this.m__E000.ItemId = throwWeap.Id;
		};
		process._E000(delegate(string _E000)
		{
			ClientPlayer._E000(_E000, action);
		}, callback, scheduled);
	}

	protected override void Proceed(_E2BF meds, _E8D6<_E4A1> callback, bool scheduled = true)
	{
		Func<MedsController> func = () => ClientMedsController._E000(this, meds);
		Process<MedsController, _E4A1> process = new Process<MedsController, _E4A1>(this, func, meds, _E003: false, AbstractProcess.Completion.Sync, AbstractProcess.Confirmation.Unknown);
		Action action = delegate
		{
			uint callbackId = _E001(process._E001);
			this.m__E000.OperationType = _E4CF.EOperationType.CreateMeds;
			this.m__E000.CallbackId = callbackId;
			this.m__E000.ItemId = meds.Id;
		};
		process._E000(delegate(string _E000)
		{
			ClientPlayer._E000(_E000, action);
		}, callback, scheduled);
	}

	protected override void Proceed(_E28D foodDrink, _E8D6<_E4A3> callback, bool scheduled = true)
	{
		Func<FoodDrinkController> func = () => ClientFoodDrinkController._E000(this, foodDrink);
		Process<FoodDrinkController, _E4A3> process = new Process<FoodDrinkController, _E4A3>(this, func, foodDrink, _E003: false, AbstractProcess.Completion.Sync, AbstractProcess.Confirmation.Unknown);
		Action action = delegate
		{
			uint callbackId = _E001(process._E001);
			this.m__E000.OperationType = _E4CF.EOperationType.CreateFoodDrink;
			this.m__E000.CallbackId = callbackId;
			this.m__E000.ItemId = foodDrink.Id;
		};
		process._E000(delegate(string _E000)
		{
			ClientPlayer._E000(_E000, action);
		}, callback, scheduled);
	}

	protected override void Proceed(_E2AC knife, _E8D6<_E4A2> callback, bool scheduled = true)
	{
		Func<KnifeController> func = () => ClientKnifeController._E000(this, knife);
		Process<KnifeController, _E4A2> process = new Process<KnifeController, _E4A2>(this, func, knife, _E003: false, AbstractProcess.Completion.Sync, AbstractProcess.Confirmation.Unknown);
		Action action = delegate
		{
			uint callbackId = _E001(process._E001);
			this.m__E000.OperationType = _E4CF.EOperationType.CreateKnife;
			this.m__E000.CallbackId = callbackId;
			this.m__E000.ItemId = knife.Id;
		};
		process._E000(delegate(string _E000)
		{
			ClientPlayer._E000(_E000, action);
		}, callback, scheduled);
	}

	protected override void Proceed(_E31D throwWeap, _E8D6<_E4A5> callback, bool scheduled = true)
	{
		Func<QuickGrenadeThrowController> func = () => ClientQuickGrenadeThrowController._E000(this, throwWeap);
		Process<QuickGrenadeThrowController, _E4A5> process = new Process<QuickGrenadeThrowController, _E4A5>(this, func, throwWeap, _E003: false, AbstractProcess.Completion.Sync, AbstractProcess.Confirmation.Unknown, _E006: false);
		Action action = delegate
		{
			uint callbackId = _E001(process._E001);
			this.m__E000.OperationType = _E4CF.EOperationType.CreateQuickGrenadeThrow;
			this.m__E000.CallbackId = callbackId;
			this.m__E000.ItemId = throwWeap.Id;
		};
		process._E000(delegate(string _E000)
		{
			ClientPlayer._E000(_E000, action);
		}, callback, scheduled);
	}

	protected override void Proceed(_E2AC knife, _E8D6<_E4A6> callback, bool scheduled = true)
	{
		Func<QuickKnifeKickController> func = () => ClientQuickKnifeKickController._E000(this, knife);
		Process<QuickKnifeKickController, _E4A6> process = new Process<QuickKnifeKickController, _E4A6>(this, func, knife, _E003: false, AbstractProcess.Completion.Sync, AbstractProcess.Confirmation.Unknown, _E006: false);
		Action action = delegate
		{
			uint callbackId = _E001(process._E001);
			this.m__E000.OperationType = _E4CF.EOperationType.CreateQuickKnifeKick;
			this.m__E000.CallbackId = callbackId;
			this.m__E000.ItemId = knife.Id;
		};
		process._E000(delegate(string _E000)
		{
			ClientPlayer._E000(_E000, action);
		}, callback, scheduled);
	}

	private new static void _E000(string _E000, Action _E001)
	{
		if (_E000 == null)
		{
			_E001();
		}
	}

	private new uint _E001(Action<bool> _E000)
	{
		uint num = _E003();
		UnityEngine.Debug.Log(_E914._E000(41458) + num);
		this.m__E005[num] = delegate(Result<int, bool> result)
		{
			UnityEngine.Debug.Log(_E914._E000(42091) + num + (string.IsNullOrEmpty(result.Error) ? string.Empty : (_E914._E000(42048) + result.Error)));
			_E000(result.Succeed);
		};
		return num;
	}

	protected override void RpcStopSearching()
	{
		UnityEngine.Debug.Log(_E914._E000(41451));
		((_E6FF)((Player)this)._E003)._E002();
	}

	internal new static ClientPlayer _E002(Vector3 _E000, _E21A _E001, _E702 _E002)
	{
		ClientPlayer clientPlayer = NetworkPlayer._E000<ClientPlayer>(_E12F.PLAYER_BUNDLE_NAME, _E000, string.Empty, _E001, null);
		clientPlayer.m__E004 = new _E6FE(clientPlayer, _E002);
		clientPlayer._networkIdentity.localPlayerAuthority = true;
		clientPlayer._handsBehaviour = clientPlayer.gameObject.AddComponent<NetworkBehaviour>();
		clientPlayer._fbbik.solver.Quick = true;
		return clientPlayer;
	}

	private new uint _E003()
	{
		uint num;
		do
		{
			num = ++this.m__E006;
		}
		while (this.m__E005.ContainsKey(num));
		return num;
	}

	protected override void FixedUpdate()
	{
		base.FixedUpdate();
		if (TranslateNetCommands)
		{
			_E004();
		}
	}

	protected override void CreateMovementContext()
	{
		LayerMask mOVEMENT_MASK = EFTHardSettings.Instance.MOVEMENT_MASK;
		this.m__E007 = _E70F._E000(this, base.Animator, CharacterController, mOVEMENT_MASK);
		this.m__E007._E001(base.FrameIndexer);
		base.MovementContext = this.m__E007;
	}

	public override void _E125(EBodyPart _E000, float _E001)
	{
		base._E125(_E000, _E001);
		_E003(_E000, _E001);
	}

	protected override void RpcPlayerDied()
	{
		ProcessNetworkDeath();
	}

	private new void _E004()
	{
		_E4C9 obj = new _E4C9(base.FrameIndexer.LocalIndex, base.MovementContext.TransformPosition, base.MovementContext.Rotation, (!base.MovementContext.IsSprintEnabled) ? this.m__E008 : EMovementCommand.EnableSprint._E001(this.m__E008), base.MovementContext.CurrentState.Name, _E4BA._E000(LastDirection), base.MovementContext.PoseLevel, base.MovementContext._E00B(base.MovementContext.CharacterMovementSpeed), base.MovementContext.Tilt, base.MovementContext.Step, this.m__E002, this.m__E001);
		this.m__E002 = default(_E4CA);
		this.m__E001 = default(_E4CC);
		this.m__E003._E002(obj);
		this.m__E003._E007(this.m__E000);
		ClientFirearmController clientFirearmController = base.HandsController as ClientFirearmController;
		ClientGrenadeController clientGrenadeController = base.HandsController as ClientGrenadeController;
		ClientKnifeController clientKnifeController = base.HandsController as ClientKnifeController;
		if (clientFirearmController != null)
		{
			this.m__E003._E004(clientFirearmController.FirearmPacket);
			clientFirearmController.FirearmPacket = default(_E4D3);
		}
		else if (clientGrenadeController != null)
		{
			this.m__E003._E005(clientGrenadeController.GrenadePacket);
			clientGrenadeController.GrenadePacket = default(_E4D8);
		}
		else if (clientKnifeController != null)
		{
			this.m__E003._E006(clientKnifeController.KnifePacket);
			clientKnifeController.KnifePacket = default(_E4D9);
		}
		this.m__E008 = 0;
		LastDirection = Vector2.zero;
		this.m__E000 = default(_E4CF);
		this.m__E003.FrameId = base.FrameIndexer.LocalIndex;
		this.m__E004._E000(this.m__E003);
		this.m__E003 = default(_E456);
	}

	public override void _E10C(Vector2 _E000)
	{
		if (_E000.sqrMagnitude > 0f)
		{
			base._E10C(_E000);
			LastDirection = _E000;
			this.m__E008 = EMovementCommand.Move._E001(this.m__E008);
		}
	}

	public override void _E112(Vector2 _E000)
	{
		if (_E000.sqrMagnitude > 0f)
		{
			base._E112(_E000);
			this.m__E008 = EMovementCommand.Rotate._E001(this.m__E008);
		}
	}

	public override void _E114()
	{
		bool isInPronePose = base.MovementContext.IsInPronePose;
		base._E114();
		if (base.MovementContext.PlayerAnimator._E017())
		{
			this.m__E008 = EMovementCommand.Jump._E001(this.m__E008);
		}
		if (base.MovementContext.IsInPronePose != isInPronePose)
		{
			this.m__E008 = EMovementCommand.ToogleProne._E001(this.m__E008);
		}
	}

	public override void _E115(bool _E000)
	{
		base._E115(_E000);
		this.m__E008 = EMovementCommand.EnableSprint._E001(this.m__E008);
	}

	public override void _E10D(float _E000)
	{
		bool isInPronePose = base.MovementContext.IsInPronePose;
		base._E10D(_E000);
		this.m__E008 = EMovementCommand.ChangePose._E001(this.m__E008);
		if (base.MovementContext.IsInPronePose != isInPronePose)
		{
			this.m__E008 = EMovementCommand.ToogleProne._E001(this.m__E008);
		}
	}

	internal override void _E10E()
	{
		bool isInPronePose = base.MovementContext.IsInPronePose;
		base._E10E();
		if (base.MovementContext.IsInPronePose != isInPronePose)
		{
			this.m__E008 = EMovementCommand.ToogleProne._E001(this.m__E008);
		}
	}

	public override void _E10F(float _E000)
	{
		base._E10F(_E000);
		this.m__E008 = EMovementCommand.ChangeSpeed._E001(this.m__E008);
	}

	public override void _E116()
	{
		bool isInPronePose = base.MovementContext.IsInPronePose;
		base._E116();
		if (base.MovementContext.IsInPronePose != isInPronePose)
		{
			this.m__E008 = EMovementCommand.ToogleProne._E001(this.m__E008);
		}
	}

	public new void _E005()
	{
		UnityEngine.Debug.LogWarning(_E914._E000(41413));
	}

	public override void OnDeserialize(NetworkReader reader, bool initialState)
	{
		if (initialState)
		{
			_E006(reader);
		}
		else
		{
			_E007(reader);
		}
	}

	private void _E006(NetworkReader _E000)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		int playerId = _E000.ReadInt32();
		bool flag = _E000.ReadBoolean();
		Quaternion rotation = _E000.ReadQuaternion();
		byte[] bytes = _E000.ReadBytesAndSize();
		string text = SimpleZlib.Decompress(bytes);
		Profile profile = text._E001<Profile>();
		stopwatch.Stop();
		UnityEngine.Debug.Log(text);
		UnityEngine.Debug.Log(_E914._E000(41379) + stopwatch.ElapsedMilliseconds);
		stopwatch = Stopwatch.StartNew();
		_E53B statisticsManager = new _E53B(this);
		_E6FF obj = new _E6FF(this, profile);
		Init(playerId, rotation, _E914._E000(3604), EPointOfView.FirstPerson, profile, () => obj, () => _E493._E001(this, profile.Health, obj), statisticsManager, new _E755());
		EController eController = (EController)_E000.ReadByte();
		switch (eController)
		{
		case EController.Empty:
			SpawnController(ClientEmptyHandsController._E000(this));
			break;
		case EController.Firearm:
		{
			_E1C5 obj2 = new _E1C5();
			obj2.Deserialize(_E000);
			_E1C5 obj3 = new _E1C5();
			obj3.Deserialize(_E000);
			SpawnController(ClientFirearmController._E002(this, _E000.ReadString(), obj2, obj3));
			break;
		}
		case EController.FoodDrink:
			SpawnController(ClientFoodDrinkController._E001(this, _E000.ReadString()));
			break;
		case EController.Meds:
			SpawnController(ClientMedsController._E001(this, _E000.ReadString()));
			break;
		case EController.Grenade:
			SpawnController(ClientGrenadeController._E001(this, _E000.ReadString()));
			break;
		case EController.Knife:
			SpawnController(ClientKnifeController._E001(this, _E000.ReadString()));
			break;
		case EController.QuickGrenade:
			SpawnController(ClientQuickGrenadeThrowController._E001(this, _E000.ReadString()));
			break;
		case EController.QuickKnife:
			SpawnController(ClientQuickKnifeKickController._E001(this, _E000.ReadString()));
			break;
		case EController.None:
			UnityEngine.Debug.LogWarning(_E914._E000(41372));
			return;
		default:
			throw new Exception(_E914._E000(42615) + eController);
		}
		stopwatch.Stop();
		UnityEngine.Debug.Log(_E914._E000(42583) + stopwatch.ElapsedMilliseconds);
	}

	private void _E007(NetworkReader _E000)
	{
		throw new Exception(_E914._E000(37554));
	}

	public override void _E1E5(_E1DE _E000, ulong _E001)
	{
	}

	protected override void Update()
	{
		if (Input.GetKeyDown(KeyCode.Keypad2))
		{
			_E00E();
		}
		base.Update();
	}

	public override void _E126(LootableContainer _E000)
	{
		if (_E000 != null && _openAction != null)
		{
			_openAction(_E000, delegate
			{
				this.m__E002.Id = _E000.Id;
				this.m__E002.EInteractionType = EInteractionType.Close;
				_E000._E0BF(EInteractionType.Close);
				if (base.MovementContext.LevelOnApproachStart > 0f)
				{
					base.MovementContext._E013(base.MovementContext.LevelOnApproachStart, _E001: false, 1f);
					base.MovementContext.LevelOnApproachStart = -1f;
				}
			});
		}
		_openAction = null;
	}

	internal override void _E118(WorldInteractiveObject _E000, EInteractionType _E001)
	{
		base._E118(_E000, _E001);
		this.m__E002.Id = _E000.Id;
		this.m__E002.EInteractionType = _E001;
	}

	internal override void _E117(bool _E000 = false)
	{
		base._E117();
		_E00A();
	}

	public override void _E11E(EPhraseTrigger _E000, float _E001 = 0f)
	{
		_E00B(_E000, _E001);
	}

	public override void _E1EC(EPhraseTrigger _E000, float _E001)
	{
		base._E11E(_E000, _E001);
	}

	protected override void RpcClientConfirmCallback(uint callbackId, string error, int inventoryHashSum, byte badBeforeExecuting)
	{
		UnityEngine.Debug.LogFormat(_E914._E000(42573) + callbackId + (string.IsNullOrEmpty(error) ? string.Empty : (_E914._E000(7208) + error)));
		if (!string.IsNullOrEmpty(error))
		{
			UnityEngine.Debug.LogError(_E914._E000(42499) + error + _E914._E000(42731));
		}
		if (this.m__E005.TryGetValue(callbackId, out var value))
		{
			this.m__E005.Remove(callbackId);
			value((!string.IsNullOrEmpty(error)) ? new Result<int, bool>(inventoryHashSum, badBeforeExecuting != 0)
			{
				Error = error
			} : new Result<int, bool>(inventoryHashSum, badBeforeExecuting != 0));
		}
		else
		{
			UnityEngine.Debug.LogError(_E914._E000(42713) + callbackId);
		}
	}

	protected override void RpcSetDamageCoeff(float damageCoefficient)
	{
		HealthController.DamageCoeff = damageCoefficient;
	}

	protected override void OnSkillLevelChanged(_E527 skill)
	{
		base.OnSkillLevelChanged(skill);
		string text = string.Format(_E914._E000(42657)._E000(), skill.Id.ToString()._E000(), skill.Level);
		if (_E049<_E6D2>.Instantiated)
		{
			_E049<_E6D2>.Instance._E004(new _E6D0
			{
				Text = text
			});
		}
	}

	protected override void RpcInventoryDump(byte[] bytes)
	{
		_E5C4._E004(((Player)this)._E003.Inventory)._E003(_E914._E000(42645), LogType.Warning);
		Encoding.UTF8.GetString(bytes)._E003(_E914._E000(42866), LogType.Warning);
	}

	private void _E008()
	{
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		bool flag2 = default(bool);
		return flag2 | flag;
	}
}
