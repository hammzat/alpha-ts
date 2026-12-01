using System;

namespace EFT;

internal sealed class ClientMedsController : Player.MedsController
{
	internal new static ClientMedsController _E000(ClientPlayer _E000, _E2BF _E001)
	{
		return Player.MedsController._E000<ClientMedsController>(_E000, _E001);
	}

	internal new static ClientMedsController _E001(ClientPlayer _E000, string _E001)
	{
		_E2BF obj = ((!string.IsNullOrEmpty(_E001)) ? (((Player)_E000)._E003.Inventory._E001(_E001) as _E2BF) : null);
		if (obj != null)
		{
			return ClientMedsController._E000(_E000, obj);
		}
		throw new Exception(_E914._E000(42063));
	}
}
