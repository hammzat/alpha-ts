using System;

namespace EFT;

internal sealed class ObservedQuickKnifeKickController : NetworkPlayer.NetworkQuickKnifeKickController
{
	internal new static ObservedQuickKnifeKickController _E000(ObservedPlayer _E000, _E2AC _E001)
	{
		return Player.QuickKnifeKickController._E000<ObservedQuickKnifeKickController>(_E000, _E001);
	}

	internal new static ObservedQuickKnifeKickController _E001(ObservedPlayer _E000, string _E001)
	{
		_E2AC obj = ((!string.IsNullOrEmpty(_E001)) ? (((Player)_E000)._E003.Inventory._E001(_E001) as _E2AC) : null);
		if (obj != null)
		{
			return ObservedQuickKnifeKickController._E000(_E000, obj);
		}
		throw new Exception(_E914._E000(42063));
	}
}
