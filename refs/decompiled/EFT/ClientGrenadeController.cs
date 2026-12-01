using System;

namespace EFT;

internal sealed class ClientGrenadeController : NetworkPlayer.NetworkGrenadeController
{
	public _E4D8 GrenadePacket;

	internal new static ClientGrenadeController _E000(ClientPlayer _E000, _E31D _E001)
	{
		return Player.GrenadeController._E000<ClientGrenadeController>(_E000, _E001);
	}

	internal static ClientGrenadeController _E001(ClientPlayer _E000, string _E001)
	{
		_E31D obj = ((!string.IsNullOrEmpty(_E001)) ? (((Player)_E000)._E003.Inventory._E001(_E001) as _E31D) : null);
		if (obj != null)
		{
			return ClientGrenadeController._E000(_E000, obj);
		}
		throw new Exception(_E914._E000(42063));
	}

	public override void _E133()
	{
		GrenadePacket.ExamineWeapon = true;
		base._E133();
	}

	public override void _E18B()
	{
		GrenadePacket.PullRingForHighThrow = true;
		base._E18B();
	}

	public override void _E18C()
	{
		GrenadePacket.HighThrow = true;
		base._E18C();
	}

	public override void _E18D()
	{
		GrenadePacket.PullRingForLowThrow = true;
		base._E18D();
	}

	public override void _E18E()
	{
		GrenadePacket.LowThrow = true;
		base._E18E();
	}
}
