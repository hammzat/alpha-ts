using System;
using System.Collections;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT;

public class PlayerOwner : InputNode
{
	[CompilerGenerated]
	private sealed class _E508
	{
		internal _E343 _E000;

		internal PlayerOwner _E001;

		internal void _E000(_E49D _E000)
		{
			this._E001._E002();
		}

		internal bool _E001(EquipmentSlot _E000)
		{
			return this._E000._E000(_E000).ContainedItem != null;
		}
	}

	[CompilerGenerated]
	private sealed class _E509
	{
		internal _E4A0 _E000;

		internal Item _E001;

		internal PlayerOwner _E002;

		private static _E8D6<_E49E> m__E003;

		private static _E8D6<_E49D> _E004;

		private static _E8D6<_E49E> _E005;

		internal void _E000(Result<_E4A0> _E000)
		{
			IContainer container = this._E002.Player._E003.Inventory.Equipment._E0C4(this._E001);
			if (container == null)
			{
				this._E002.Player._E04B(delegate
				{
				});
				return;
			}
			if (this._E001 != null && object.ReferenceEquals(this._E002.Player.HandsController, this._E000))
			{
				this._E002.Player._E053(this._E001, delegate
				{
				});
				return;
			}
			Debug.LogErrorFormat(_E914._E000(59920));
			this._E002.Player._E04B(delegate
			{
			});
		}

		private static void _E001(Result<_E49E> _E000)
		{
		}

		private static void _E002(Result<_E49D> _E000)
		{
		}

		private static void _E003(Result<_E49E> _E000)
		{
		}
	}

	[CompilerGenerated]
	private sealed class _E50A
	{
		internal Item _E000;

		internal _E4A1 _E001;

		internal PlayerOwner _E002;

		private static _E8D6<_E49D> _E003;

		internal void _E000(string _E000)
		{
			if (this._E000 != null && object.ReferenceEquals(_E002.Player.HandsController, this._E001))
			{
				_E002.Player._E053(this._E000, delegate
				{
				});
			}
		}

		private static void _E001(Result<_E49D> _E000)
		{
		}
	}

	[CompilerGenerated]
	private sealed class _E50B
	{
		internal Item _E000;

		internal _E4A3 _E001;

		internal PlayerOwner _E002;

		private static _E8D6<_E49D> _E003;

		internal void _E000(string _E000)
		{
			if (this._E000 != null && object.ReferenceEquals(_E002.Player.HandsController, this._E001))
			{
				_E002.Player._E053(this._E000, delegate
				{
				});
			}
		}

		private static void _E001(Result<_E49D> _E000)
		{
		}
	}

	[CompilerGenerated]
	private sealed class _E50C
	{
		internal _E4A5 _E000;

		internal Item _E001;

		internal PlayerOwner _E002;

		private static _E8D6<_E49E> m__E003;

		private static _E8D6<_E49D> _E004;

		private static _E8D6<_E49E> _E005;

		internal void _E000(Result<_E4A4<_E31D>> _E000)
		{
			IContainer container = this._E002.Player._E003.Inventory.Equipment._E0C4(this._E001);
			if (container == null)
			{
				this._E002.Player._E04B(delegate
				{
				});
				return;
			}
			if (this._E001 != null && object.ReferenceEquals(this._E002.Player.HandsController, this._E000))
			{
				this._E002.Player._E053(this._E001, delegate
				{
				});
				return;
			}
			Debug.LogErrorFormat(_E914._E000(59920));
			this._E002.Player._E04B(delegate
			{
			});
		}

		private static void _E001(Result<_E49E> _E000)
		{
		}

		private static void _E002(Result<_E49D> _E000)
		{
		}

		private static void _E003(Result<_E49E> _E000)
		{
		}
	}

	[CompilerGenerated]
	private sealed class _E50D
	{
		internal _E4A6 _E000;

		internal Item _E001;

		internal PlayerOwner _E002;

		private static _E8D6<_E49E> m__E003;

		private static _E8D6<_E49D> _E004;

		private static _E8D6<_E49E> _E005;

		internal void _E000(Result<_E4A4<_E2AC>> _E000)
		{
			IContainer container = this._E002.Player._E003.Inventory.Equipment._E0C4(this._E001);
			if (container == null)
			{
				this._E002.Player._E04B(delegate
				{
				});
				return;
			}
			if (this._E001 != null && object.ReferenceEquals(this._E002.Player.HandsController, this._E000))
			{
				this._E002.Player._E053(this._E001, delegate
				{
				});
				return;
			}
			Debug.LogErrorFormat(_E914._E000(59920));
			this._E002.Player._E04B(delegate
			{
			});
		}

		private static void _E001(Result<_E49E> _E000)
		{
		}

		private static void _E002(Result<_E49D> _E000)
		{
		}

		private static void _E003(Result<_E49E> _E000)
		{
		}
	}

	[CompilerGenerated]
	private sealed class _E50E
	{
		internal WorldInteractiveObject _E000;

		internal bool _E000(Item _E000)
		{
			return _E000.TemplateId == this._E000.KeyId;
		}
	}

	private new const int m__E000 = 6000;

	private _E4A8 m__E001;

	private _E4A7 m__E002;

	private _E4A9 m__E003;

	public Item _previousItem;

	private readonly EquipmentSlot[] m__E004 = new EquipmentSlot[4]
	{
		EquipmentSlot.FirstPrimaryWeapon,
		EquipmentSlot.SecondPrimaryWeapon,
		EquipmentSlot.Holster,
		EquipmentSlot.Scabbard
	};

	private readonly _E5B5<Vector3> m__E005 = new _E5B5<Vector3>(6000);

	private int m__E006;

	[CompilerGenerated]
	private Player m__E007;

	[CompilerGenerated]
	private _E228 m__E008;

	[CompilerGenerated]
	private static _E8D6<_E49D> m__E009;

	[CompilerGenerated]
	private static Func<Item, bool> _E00A;

	public Player Player
	{
		[CompilerGenerated]
		get
		{
			return this.m__E007;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E007 = value;
		}
	}

	public _E228 InputTree
	{
		[CompilerGenerated]
		get
		{
			return this.m__E008;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E008 = value;
		}
	}

	internal static PlayerOwner _E000(Player _E000, _E228 _E001)
	{
		PlayerOwner playerOwner = _E000.gameObject.AddComponent<PlayerOwner>();
		playerOwner.Player = _E000;
		playerOwner.InputTree = _E001;
		playerOwner.m__E001 = new _E4A8(_E000);
		playerOwner.m__E002 = new _E4A7(_E000);
		return playerOwner;
	}

	internal static _E000 _E001<_E000>(Player _E000, _E228 _E001) where _E000 : PlayerOwner
	{
		_E000 val = _E000.gameObject.AddComponent<_E000>();
		val.Player = _E000;
		val.InputTree = _E001;
		((PlayerOwner)val).m__E001 = new _E4A8(_E000);
		((PlayerOwner)val).m__E002 = new _E4A7(_E000);
		return val;
	}

	internal virtual void _E211()
	{
		Player._E002 += delegate
		{
			_E002();
		};
		_E002();
		_E343 equipment = Player._E003.Inventory.Equipment;
		EquipmentSlot equipmentSlot = this.m__E004.FirstOrDefault((EquipmentSlot _E000) => equipment._E000(_E000).ContainedItem != null);
		Player._E055(equipmentSlot, delegate
		{
		});
		Debug.LogError(_E914._E000(59989));
		InputTree.Add(this);
	}

	internal virtual void _E212()
	{
		InputTree._E0BA(this);
	}

	protected override ETranslateResult TranslateCommand(ECommand command)
	{
		if (_E004(command))
		{
			return ETranslateResult.BlockAll;
		}
		this.m__E001._E001(command);
		if (this.m__E003 != null)
		{
			this.m__E003._E1DF(command);
		}
		this.m__E002._E001(command);
		return ETranslateResult.Ignore;
	}

	protected override void TranslateAxes(ref float[] axes)
	{
		this.m__E001._E000(ref axes);
		if (this.m__E003 != null && axes != null)
		{
			this.m__E003._E1E0(ref axes);
		}
		this.m__E002._E002(ref axes);
	}

	protected override ECursorResult ShouldLockCursor()
	{
		return ECursorResult.LockCursor;
	}

	private void _E002()
	{
		ResetHands();
		if (Player.HandsController is _E49F handsController)
		{
			SetHandsController(handsController);
		}
		else if (Player.HandsController is _E49E handsController2)
		{
			SetHandsController(handsController2);
		}
		else if (Player.HandsController is _E4A0 handsController3)
		{
			SetHandsController(handsController3);
		}
		else if (Player.HandsController is _E4A1 handsController4)
		{
			SetHandsController(handsController4);
		}
		else if (Player.HandsController is _E4A3 handsController5)
		{
			SetHandsController(handsController5);
		}
		else if (Player.HandsController is _E4A2 handsController6)
		{
			SetHandsController(handsController6);
		}
		else if (Player.HandsController is _E4A5 handsController7)
		{
			SetHandsController(handsController7);
		}
		else if (Player.HandsController is _E4A6 handsController8)
		{
			SetHandsController(handsController8);
		}
	}

	protected virtual void SetHandsController(_E49F controller)
	{
		_E4AA obj = new _E4AA(Player, controller);
		this.m__E003 = obj;
		_previousItem = controller.Item;
	}

	protected virtual void SetHandsController(_E4A0 grenadeController)
	{
		_E4B5 obj = new _E4B5(grenadeController);
		this.m__E003 = obj;
		Item previousItem = _previousItem;
		_previousItem = grenadeController.Item;
		grenadeController._E18F(delegate
		{
			IContainer container = Player._E003.Inventory.Equipment._E0C4(previousItem);
			if (container == null)
			{
				Player._E04B(delegate
				{
				});
			}
			else if (previousItem != null && object.ReferenceEquals(Player.HandsController, grenadeController))
			{
				Player._E053(previousItem, delegate
				{
				});
			}
			else
			{
				Debug.LogErrorFormat(_E914._E000(59920));
				Player._E04B(delegate
				{
				});
			}
		});
	}

	protected virtual void SetHandsController(_E4A2 knifeController)
	{
		_E4B6 obj = new _E4B6(knifeController);
		this.m__E003 = obj;
		_previousItem = knifeController.Item;
	}

	protected virtual void SetHandsController(_E49E controller)
	{
		_E4B7 obj = new _E4B7(controller);
		this.m__E003 = obj;
		_previousItem = controller.Item;
	}

	protected virtual void SetHandsController(_E4A1 controller)
	{
		_E4B8 obj = new _E4B8(controller);
		this.m__E003 = obj;
		Item previousItem = _previousItem;
		controller._E182(EBodyPart.Common, delegate
		{
			if (previousItem != null && object.ReferenceEquals(Player.HandsController, controller))
			{
				Player._E053(previousItem, delegate
				{
				});
			}
		});
	}

	protected virtual void SetHandsController(_E4A3 controller)
	{
		_E4B9 obj = new _E4B9(controller);
		this.m__E003 = obj;
		Item previousItem = _previousItem;
		controller._E182(delegate
		{
			if (previousItem != null && object.ReferenceEquals(Player.HandsController, controller))
			{
				Player._E053(previousItem, delegate
				{
				});
			}
		});
	}

	protected virtual void SetHandsController(_E4A5 grenadeQuickUseController)
	{
		this.m__E003 = null;
		Item previousItem = _previousItem;
		grenadeQuickUseController._E18F(delegate
		{
			IContainer container = Player._E003.Inventory.Equipment._E0C4(previousItem);
			if (container == null)
			{
				Player._E04B(delegate
				{
				});
			}
			else if (previousItem != null && object.ReferenceEquals(Player.HandsController, grenadeQuickUseController))
			{
				Player._E053(previousItem, delegate
				{
				});
			}
			else
			{
				Debug.LogErrorFormat(_E914._E000(59920));
				Player._E04B(delegate
				{
				});
			}
		});
	}

	protected virtual void SetHandsController(_E4A6 quickKnifeKickController)
	{
		this.m__E003 = null;
		Item previousItem = _previousItem;
		quickKnifeKickController._E18F(delegate
		{
			IContainer container = Player._E003.Inventory.Equipment._E0C4(previousItem);
			if (container == null)
			{
				Player._E04B(delegate
				{
				});
			}
			else if (previousItem != null && object.ReferenceEquals(Player.HandsController, quickKnifeKickController))
			{
				Player._E053(previousItem, delegate
				{
				});
			}
			else
			{
				Debug.LogErrorFormat(_E914._E000(59920));
				Player._E04B(delegate
				{
				});
			}
		});
	}

	protected virtual void ResetHands()
	{
		this.m__E003 = null;
	}

	private void _E003()
	{
		Player._E069();
	}

	protected virtual void OnStopOpening()
	{
		Player._E069();
	}

	protected virtual void OnStopClosing()
	{
		Player._E069();
	}

	protected virtual void LootItemInteracting(LootItem loot)
	{
	}

	protected virtual void EndInteracting()
	{
	}

	private bool _E004(ECommand _E000)
	{
		_E494 healthController = Player.HealthController;
		if (Input.GetKey(KeyCode.DownArrow))
		{
			Array values = Enum.GetValues(typeof(EBodyPart));
			EBodyPart eBodyPart = (EBodyPart)(byte)values.GetValue(new System.Random().Next(values.Length));
			healthController._E1B6(eBodyPart, 10f);
		}
		return false;
	}

	private static IEnumerator _E005(float _E000, Action _E001)
	{
		yield return new WaitForSeconds(_E000);
		_E001();
	}

	public bool _E006(WorldInteractiveObject _E000)
	{
		return Player._E003.Inventory._E004().Any((Item item) => item.TemplateId == _E000.KeyId);
	}

	public bool _E007(WorldInteractiveObject _E000)
	{
		return Player._E003.Inventory._E004().Any((Item item) => item is _E2DB);
	}

	protected virtual void Update()
	{
		if (this.m__E005.Size >= 5999)
		{
			this.m__E005._E001();
		}
		this.m__E005._E000(base.transform.position);
		if (Input.GetKey(KeyCode.F3))
		{
			this.m__E006++;
		}
		if (Input.GetKeyUp(KeyCode.F3))
		{
			this.m__E006 = Math.Min(this.m__E005.Size, Math.Min(5999, this.m__E006));
			Vector3 position = this.m__E005[this.m__E006];
			base.transform.position = position;
			this.m__E006 = 0;
		}
	}

	[CompilerGenerated]
	private static void _E008(Result<_E49D> _E000)
	{
	}

	[CompilerGenerated]
	private static bool _E009(Item _E000)
	{
		return _E000 is _E2DB;
	}
}
