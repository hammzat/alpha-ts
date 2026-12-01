using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT;

internal sealed class ClientFirearmController : Player.FirearmController
{
	public class _E753 : _E396
	{
		private new readonly ClientFirearmController _E000;

		public _E753(Player.FirearmController _E000)
			: base(_E000)
		{
			this._E000 = _E000 as ClientFirearmController;
		}

		public override void _E15D(bool _E000)
		{
			if (!_E003)
			{
				this._E000._E004();
			}
			base._E15D(_E000);
		}
	}

	public _E4D3 FirearmPacket;

	private new Item m__E000;

	private new _E23A m__E001;

	private new byte m__E002;

	private new EShotType m__E003;

	private new readonly List<_E4DD> m__E004 = new List<_E4DD>(20);

	private new readonly List<_E4DD> m__E005 = new List<_E4DD>(20);

	private readonly List<_E4DD> _E006 = new List<_E4DD>(20);

	protected override Dictionary<Type, OperationFactoryDelegate> GetOperationFactoryDelegates()
	{
		Dictionary<Type, OperationFactoryDelegate> operationFactoryDelegates = base.GetOperationFactoryDelegates();
		operationFactoryDelegates[typeof(_E396)] = () => new _E753(this);
		return operationFactoryDelegates;
	}

	internal new static ClientFirearmController _E000(ClientPlayer _E000, Weapon _E001)
	{
		return Player.FirearmController._E000<ClientFirearmController>(_E000, _E001);
	}

	internal new static ClientFirearmController _E001(ClientPlayer _E000, string _E001)
	{
		Weapon weapon = ((!string.IsNullOrEmpty(_E001)) ? (((Player)_E000)._E003.Inventory._E001(_E001) as Weapon) : null);
		if (weapon != null)
		{
			return ClientFirearmController._E000(_E000, weapon);
		}
		throw new Exception(_E914._E000(42063));
	}

	internal new static ClientFirearmController _E002(ClientPlayer _E000, string _E001, _E1C5 _E002, _E1C5 _E003)
	{
		ClientFirearmController clientFirearmController = ClientFirearmController._E001(_E000, _E001);
		clientFirearmController._E005(_E003, _E002);
		return clientFirearmController;
	}

	public override void _E141()
	{
		FirearmPacket.ChangeFireMode = true;
		base._E141();
	}

	public override void _E140()
	{
		FirearmPacket.ChangeAimingMode = true;
		base._E140();
	}

	public override void _E13F(bool _E000)
	{
		FirearmPacket.EnableInventoryPacket = new _E4D4
		{
			EnableInventory = true,
			InventoryStatus = _E000
		};
		base._E13F(_E000);
	}

	public override void _E13D()
	{
		FirearmPacket.ToggleAim = true;
		base._E13D();
	}

	public override void _E144(_E2B6 _E000, _E362 _E001, _E8D5 _E002)
	{
		if (!base._E000._E16A())
		{
			return;
		}
		base._E000._E167(_E000, _E001, _E002);
		_E368 obj = ((_E001 != null) ? _E3FD._E003(_E001) : null);
		using (MemoryStream memoryStream = new MemoryStream())
		{
			using BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
			byte[] array = null;
			if (obj != null)
			{
				binaryWriter._E00A(obj);
				array = memoryStream.ToArray();
			}
			else
			{
				array = new byte[0];
			}
			FirearmPacket.ReloadMagPacket = new _E4D5
			{
				Reload = true,
				MagId = _E000.Id,
				LocationDescription = array
			};
		}
		this.m__E000 = _E000;
	}

	public override void _E145(_E2B6 _E000, _E362 _E001, _E8D5 _E002)
	{
		if (!base._E000._E16A())
		{
			return;
		}
		base._E145(_E000, _E001, _E002);
		_E368 obj = ((_E001 != null) ? _E3FD._E003(_E001) : null);
		using (MemoryStream memoryStream = new MemoryStream())
		{
			using BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
			byte[] array = null;
			if (obj != null)
			{
				binaryWriter._E00A(obj);
				array = memoryStream.ToArray();
			}
			else
			{
				array = new byte[0];
			}
			FirearmPacket.QuickReloadMagPacket = new _E4D6
			{
				Reload = true,
				MagId = _E000.Id,
				LocationDescription = array
			};
		}
		this.m__E000 = _E000;
	}

	public override void _E146(_E23A _E000, _E8D5 _E001)
	{
		if (base._E000._E16A())
		{
			base._E000._E169(_E000, _E001);
			this.m__E001 = _E000;
			string[] ammoIds = this.m__E001._E000();
			FirearmPacket.ReloadWithAmmoPacket = new _E4D7
			{
				Reload = true,
				AmmoIds = ammoIds
			};
		}
	}

	public override void _E133()
	{
		FirearmPacket.ExamineWeapon = true;
		base._E133();
	}

	public override void _E142()
	{
		FirearmPacket.CheckAmmo = true;
		base._E142();
	}

	public override void _E143()
	{
		FirearmPacket.CheckChamber = true;
		base._E143();
	}

	public override void _E149()
	{
		FirearmPacket.NextLight = true;
		base._E149();
	}

	public override void _E14A()
	{
		FirearmPacket.ToggleTacticalCombo = true;
		base._E14A();
	}

	public override void _E13B()
	{
		FirearmPacket.ToggleLauncher = true;
		base._E13B();
	}

	public override void _E13A()
	{
		FirearmPacket.WatchTime = true;
		base._E13A();
	}

	protected override void _E150(_E260 _E000, Vector3 _E001, Vector3 _E002)
	{
		this.m__E002++;
		if (this.m__E002 == 0)
		{
			this.m__E002++;
		}
		this.m__E003 = ((Item.MalfunctionState == Weapon.EMalfunctionState.None) ? EShotType.RegularShot : EShotType.JamedShot);
		FirearmPacket.FiredShotInfo.WasShot = true;
		FirearmPacket.FiredShotInfo.EShotType = this.m__E003;
		FirearmPacket.FiredShotInfo.AmmoAfterShot = Item._E008();
		base._E150(_E000, _E001, _E002);
	}

	protected override void _E14E(_E260 _E000)
	{
		this.m__E002++;
		if (this.m__E002 == 0)
		{
			this.m__E002++;
		}
		this.m__E003 = EShotType.Misfire;
		FirearmPacket.FiredShotInfo.WasShot = true;
		FirearmPacket.FiredShotInfo.EShotType = this.m__E003;
		FirearmPacket.FiredShotInfo.AmmoAfterShot = Item._E008();
	}

	protected override void _E14D()
	{
		this.m__E002++;
		if (this.m__E002 == 0)
		{
			this.m__E002++;
		}
		this.m__E003 = EShotType.DryFire;
		FirearmPacket.FiredShotInfo.WasShot = true;
		FirearmPacket.FiredShotInfo.EShotType = this.m__E003;
		FirearmPacket.FiredShotInfo.AmmoAfterShot = Item._E008();
	}

	public override void _E148(float _E000)
	{
		base._E148(_E000);
		_E003();
	}

	protected override void _E14F(_E4DD _E000)
	{
		this.m__E004.Add(_E000);
	}

	private new void _E003()
	{
		for (int i = 0; i < this.m__E004.Count; i++)
		{
			_E4DD obj = this.m__E004[i];
			if (!obj.AreAllFragmentsFinished)
			{
				continue;
			}
			this.m__E005.Add(obj);
			if (obj.Fragments != null)
			{
				for (int j = 0; j < obj.Fragments.Length; j++)
				{
					_E4DD item = obj.Fragments[j];
					this.m__E005.Add(item);
				}
			}
		}
		for (int k = 0; k < this.m__E005.Count; k++)
		{
			_E4DD item2 = this.m__E005[k];
			this.m__E004.Remove(item2);
		}
		if (this.m__E005.Count > 0)
		{
			_E4D0[] array = new _E4D0[this.m__E005.Count];
			for (int l = 0; l < this.m__E005.Count; l++)
			{
				_E4D0 obj2 = this.m__E005[l]._E000();
				array[l] = obj2;
			}
			FirearmPacket.ShotsForApprovement = array;
		}
		_E006.AddRange(this.m__E005);
		this.m__E005.Clear();
	}

	private new void _E004()
	{
		FirearmPacket.AbortReloadInternalMag = true;
	}

	[CompilerGenerated]
	private Player._E3C1 _E005()
	{
		return new _E753(this);
	}
}
