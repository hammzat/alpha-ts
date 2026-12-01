using System;

namespace EFT;

internal sealed class ClientFoodDrinkController : Player.FoodDrinkController
{
	internal new static ClientFoodDrinkController _E000(ClientPlayer _E000, _E28D _E001)
	{
		return Player.FoodDrinkController._E000<ClientFoodDrinkController>(_E000, _E001);
	}

	internal new static ClientFoodDrinkController _E001(ClientPlayer _E000, string _E001)
	{
		_E28D obj = ((!string.IsNullOrEmpty(_E001)) ? (((Player)_E000)._E003.Inventory._E001(_E001) as _E28D) : null);
		if (obj != null)
		{
			return ClientFoodDrinkController._E000(_E000, obj);
		}
		throw new Exception(_E914._E000(42063));
	}
}
