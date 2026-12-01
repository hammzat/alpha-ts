using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT;

internal sealed class ObservedFirearmController : Player.FirearmController, ObservedPlayer._E727
{
	private struct _E71A
	{
		public Vector3 FireportPosition;

		public Vector3 ShotDirection;

		public Weapon.EMalfunctionState MalfunctionState;
	}

	private class _E71B : _E3A3
	{
		private new _E71A _E000;

		private new readonly ObservedFirearmController _E001;

		public _E71B(Player.FirearmController _E000)
			: base(_E000)
		{
			_E001 = _E000 as ObservedFirearmController;
		}

		protected override void _E181()
		{
			_E000 = _E001.m__E000.Dequeue();
			_E17F();
			((_E38A)this)._E000._E00A.Jam(jam: false);
			((_E38A)this)._E000._E00A.Misfire(misfire: false);
			switch (_E000.MalfunctionState)
			{
			case Weapon.EMalfunctionState.Misfire:
				((_E38A)this)._E000._E00A.Misfire(misfire: true);
				base._E000.MalfunctionState = Weapon.EMalfunctionState.Misfire;
				((_E38A)this)._E000.Malfunction = true;
				_E002();
				break;
			case Weapon.EMalfunctionState.Jam:
				((_E38A)this)._E000._E00A.Jam(jam: true);
				base._E000.MalfunctionState = Weapon.EMalfunctionState.Jam;
				((_E38A)this)._E000.Malfunction = true;
				break;
			}
		}

		public override void _E15C()
		{
			Queue<_E4D3> queue = _E001.m__E001;
			if (queue.Count > 0)
			{
				_E4D2 firedShotInfo = queue.Peek().FiredShotInfo;
				((_E38A)this)._E000._E003 = firedShotInfo.WasShot && firedShotInfo.EShotType != EShotType.DryFire;
			}
			else
			{
				((_E38A)this)._E000._E003 = false;
			}
			if (!((_E38A)this)._E000._E003)
			{
				_E000();
				return;
			}
			_E4D2 firedShotInfo2 = _E001.m__E001.Dequeue().FiredShotInfo;
			Vector3 position = ((_E38A)this)._E000.Fireport.position;
			Vector3 vector = -((_E38A)this)._E000.Fireport.up;
			EShotType eShotType = firedShotInfo2.EShotType;
			_E001._E000(position, vector, eShotType._E001());
			_E181();
		}
	}

	private class _E71C : _E38D
	{
		private new readonly ObservedFirearmController _E000;

		public _E71C(Player.FirearmController _E000)
			: base(_E000)
		{
			this._E000 = _E000 as ObservedFirearmController;
		}

		public override void Update(float deltaTime)
		{
			base.Update(deltaTime);
			Queue<_E4D3> queue = _E000.m__E001;
			if (queue.Count == 0)
			{
				return;
			}
			_E4D3 obj = queue.Dequeue();
			if (obj.ChangeFireMode)
			{
				((_E38A)this)._E000._E141();
			}
			if (obj.ChangeAimingMode)
			{
				((_E38A)this)._E000._E140();
			}
			if (obj.ToggleAim)
			{
				((_E38A)this)._E000._E13D();
			}
			if (obj.ExamineWeapon)
			{
				((_E38A)this)._E000._E133();
			}
			if (obj.CheckAmmo)
			{
				((_E38A)this)._E000._E142();
			}
			if (obj.CheckChamber)
			{
				((_E38A)this)._E000._E143();
			}
			if (obj.NextLight)
			{
				((_E38A)this)._E000._E149();
			}
			if (obj.ToggleTacticalCombo)
			{
				((_E38A)this)._E000._E14A();
			}
			if (obj.ToggleLauncher)
			{
				((_E38A)this)._E000._E13B();
			}
			if (obj.WatchTime)
			{
				((_E38A)this)._E000._E13A();
			}
			if (obj.FiredShotInfo.WasShot)
			{
				Vector3 position = ((_E38A)this)._E000.Fireport.position;
				Vector3 vector = -((_E38A)this)._E000.Fireport.up;
				EShotType eShotType = obj.FiredShotInfo.EShotType;
				if (eShotType == EShotType.DryFire)
				{
					_E000._E003();
				}
				else
				{
					_E000._E000(position, vector, eShotType._E001());
				}
				_E15D(_E000: true);
			}
			if (obj.EnableInventoryPacket.EnableInventory)
			{
				_E15E(obj.EnableInventoryPacket.InventoryStatus);
			}
			if (obj.ReloadMagPacket.Reload)
			{
				_E000._E004(obj.ReloadMagPacket.MagId, obj.ReloadMagPacket.LocationDescription, null);
			}
			if (obj.QuickReloadMagPacket.Reload)
			{
				_E000._E005(obj.QuickReloadMagPacket.MagId, obj.QuickReloadMagPacket.LocationDescription, null);
			}
			if (obj.ReloadWithAmmoPacket.Reload)
			{
				_E000._E006(obj.ReloadWithAmmoPacket.AmmoIds, null);
			}
			if (obj.AbortReloadInternalMag)
			{
				Debug.LogErrorFormat(_E914._E000(42370));
			}
		}
	}

	private class _E71D : _E396
	{
		private new readonly ObservedFirearmController _E000;

		public _E71D(Player.FirearmController _E000)
			: base(_E000)
		{
			this._E000 = _E000 as ObservedFirearmController;
		}

		public override void Update(float deltaTime)
		{
			Queue<_E4D3> queue = _E000.m__E001;
			if (queue.Count > 0 && queue.Dequeue().AbortReloadInternalMag)
			{
				_E003 = true;
			}
			base.Update(deltaTime);
		}
	}

	[CompilerGenerated]
	private sealed class _E71E
	{
		internal string _E000;

		internal bool _E000(Item _E000)
		{
			return _E000.Id == this._E000;
		}
	}

	[CompilerGenerated]
	private sealed class _E71F
	{
		internal string _E000;

		internal bool _E000(Item _E000)
		{
			return _E000.Id == this._E000;
		}
	}

	[CompilerGenerated]
	private sealed class _E720
	{
		private sealed class _E721
		{
			internal Item _E000;

			internal _E720 _E001;

			internal bool _E000(string _E000)
			{
				return _E000 == this._E000.Id;
			}
		}

		internal string[] _E000;

		internal bool _E000(Item _E000)
		{
			return this._E000.Any((string text) => text == _E000.Id);
		}
	}

	private new readonly Queue<_E71A> m__E000 = new Queue<_E71A>(20);

	private new readonly Queue<_E4D3> m__E001 = new Queue<_E4D3>(100);

	[CompilerGenerated]
	private new static _E8D5 m__E002;

	[CompilerGenerated]
	private new static _E8D5 m__E003;

	[CompilerGenerated]
	private new static _E8D5 m__E004;

	private new void _E000(Vector3 _E000, Vector3 _E001, Weapon.EMalfunctionState _E002)
	{
		this.m__E000.Enqueue(new _E71A
		{
			FireportPosition = _E000,
			ShotDirection = _E001,
			MalfunctionState = _E002
		});
	}

	protected override Dictionary<Type, OperationFactoryDelegate> GetOperationFactoryDelegates()
	{
		Dictionary<Type, OperationFactoryDelegate> operationFactoryDelegates = base.GetOperationFactoryDelegates();
		operationFactoryDelegates[typeof(_E3A3)] = () => (Item.ReloadMode != Weapon.EReloadMode.OnlyBarrel) ? ((_E3A3)new _E71B(this)) : ((_E3A3)new _E3A7(this));
		operationFactoryDelegates[typeof(_E38D)] = () => new _E71C(this);
		operationFactoryDelegates[typeof(_E396)] = () => new _E71D(this);
		return operationFactoryDelegates;
	}

	internal new static ObservedFirearmController _E001(ObservedPlayer _E000, Weapon _E001)
	{
		return Player.FirearmController._E000<ObservedFirearmController>(_E000, _E001);
	}

	internal new static ObservedFirearmController _E002(ObservedPlayer _E000, string _E001)
	{
		Weapon weapon = ((!string.IsNullOrEmpty(_E001)) ? (((Player)_E000)._E003.Inventory._E001(_E001) as Weapon) : null);
		if (weapon != null)
		{
			return ObservedFirearmController._E001(_E000, weapon);
		}
		throw new Exception(_E914._E000(42063));
	}

	private new void _E003()
	{
		if (Item.ChamberAmmoCount == 0)
		{
			_E13C(_E000: true);
		}
	}

	private void _E004(string _E000, byte[] _E001, string _E002)
	{
		_E2B6 obj = _player._E003._E0DA((Item item) => item.Id == _E000).OfType<_E2B6>().FirstOrDefault();
		if (obj == null)
		{
			throw new Exception(_E914._E000(42123));
		}
		_E362 obj2 = null;
		if (_E001 != null && _E001.Length > 0)
		{
			using MemoryStream input = new MemoryStream(_E001);
			using BinaryReader binaryReader = new BinaryReader(input);
			try
			{
				if (_E001.Length > 0)
				{
					_E368 obj3 = binaryReader._E00B();
					obj2 = _player._E003._E102(obj3);
				}
			}
			catch (_E37D exception)
			{
				Debug.LogException(exception);
			}
		}
		_E144(obj, obj2, delegate(string value)
		{
			if (!string.IsNullOrEmpty(value))
			{
				Debug.LogError(_E914._E000(42248));
			}
			else
			{
				Debug.Log(_E914._E000(42469));
			}
		});
	}

	private void _E005(string _E000, byte[] _E001, string _E002)
	{
		_E2B6 obj = _player._E003._E0DA((Item item) => item.Id == _E000).OfType<_E2B6>().FirstOrDefault();
		if (obj == null)
		{
			throw new Exception(_E914._E000(42320));
		}
		_E362 obj2 = null;
		if (_E001 != null && _E001.Length > 0)
		{
			using MemoryStream input = new MemoryStream(_E001);
			using BinaryReader binaryReader = new BinaryReader(input);
			try
			{
				if (_E001.Length > 0)
				{
					_E368 obj3 = binaryReader._E00B();
					obj2 = _player._E003._E102(obj3);
				}
			}
			catch (_E37D exception)
			{
				Debug.LogException(exception);
			}
		}
		_E145(obj, obj2, delegate(string value)
		{
			if (!string.IsNullOrEmpty(value))
			{
				Debug.LogError(_E914._E000(42435));
			}
			else
			{
				Debug.Log(_E914._E000(42402));
			}
		});
	}

	private void _E006(string[] _E000, string _E001)
	{
		List<_E260> list = _player._E003._E0DA((Item item) => _E000.Any((string text) => text == item.Id)).OfType<_E260>().ToList();
		if (list.Count == 0)
		{
			Debug.Log(_E914._E000(42291));
			return;
		}
		_E146(new _E23A(list), delegate(string value)
		{
			if (!string.IsNullOrEmpty(value))
			{
				Debug.LogError(_E914._E000(42435));
			}
			else
			{
				Debug.Log(_E914._E000(42402));
			}
		});
	}

	public void _E2B1(_E519 _E000)
	{
		_E4D3 firearmPacket = _E000.FirearmPacket;
		this.m__E001.Enqueue(firearmPacket);
	}

	[CompilerGenerated]
	private new Player._E3C1 _E007()
	{
		return (Item.ReloadMode != Weapon.EReloadMode.OnlyBarrel) ? ((_E3A3)new _E71B(this)) : ((_E3A3)new _E3A7(this));
	}

	[CompilerGenerated]
	private new Player._E3C1 _E008()
	{
		return new _E71C(this);
	}

	[CompilerGenerated]
	private new Player._E3C1 _E009()
	{
		return new _E71D(this);
	}

	[CompilerGenerated]
	private new static void _E00A(string _E000)
	{
		if (!string.IsNullOrEmpty(_E000))
		{
			Debug.LogError(_E914._E000(42248));
		}
		else
		{
			Debug.Log(_E914._E000(42469));
		}
	}

	[CompilerGenerated]
	private static void _E00B(string _E000)
	{
		if (!string.IsNullOrEmpty(_E000))
		{
			Debug.LogError(_E914._E000(42435));
		}
		else
		{
			Debug.Log(_E914._E000(42402));
		}
	}

	[CompilerGenerated]
	private static void _E00C(string _E000)
	{
		if (!string.IsNullOrEmpty(_E000))
		{
			Debug.LogError(_E914._E000(42435));
		}
		else
		{
			Debug.Log(_E914._E000(42402));
		}
	}
}
