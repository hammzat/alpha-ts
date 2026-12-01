using System;
using EFT.Ballistics;
using UnityEngine;

namespace EFT;

internal sealed class ClientKnifeController : NetworkPlayer.NetworkKnifeController
{
	public _E4D9 KnifePacket;

	internal new static ClientKnifeController _E000(ClientPlayer _E000, _E2AC _E001)
	{
		return Player.KnifeController._E000<ClientKnifeController>(_E000, _E001);
	}

	internal new static ClientKnifeController _E001(ClientPlayer _E000, string _E001)
	{
		_E2AC obj = ((!string.IsNullOrEmpty(_E001)) ? (((Player)_E000)._E003.Inventory._E001(_E001) as _E2AC) : null);
		if (obj != null)
		{
			return ClientKnifeController._E000(_E000, obj);
		}
		throw new Exception(_E914._E000(42063));
	}

	public override void _E133()
	{
		KnifePacket.ExamineWeapon = true;
		base._E133();
	}

	public override void _E19A()
	{
		KnifePacket.MakeKnifeKick = true;
		base._E19A();
	}

	public override void _E19B()
	{
		KnifePacket.StopKnifeKick = true;
		base._E19B();
	}

	protected override void _E199(RaycastHit _E000, BallisticCollider _E001)
	{
		base._E199(_E000, _E001);
		KnifePacket._E003(_E000, _E001);
	}
}
