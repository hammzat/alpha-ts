using System;

namespace EFT;

internal sealed class ClientQuickGrenadeThrowController : NetworkPlayer.NetworkQuickGrenadeThrowController
{
	internal new static ClientQuickGrenadeThrowController _E000(ClientPlayer _E000, _E31D _E001)
	{
		return Player.QuickGrenadeThrowController._E000<ClientQuickGrenadeThrowController>(_E000, _E001);
	}

	internal static ClientQuickGrenadeThrowController _E001(ClientPlayer _E000, string _E001)
	{
		_E31D obj = ((!string.IsNullOrEmpty(_E001)) ? (((Player)_E000)._E003.Inventory._E001(_E001) as _E31D) : null);
		if (obj != null)
		{
			return ClientQuickGrenadeThrowController._E000(_E000, obj);
		}
		throw new Exception(_E914._E000(42063));
	}
}
