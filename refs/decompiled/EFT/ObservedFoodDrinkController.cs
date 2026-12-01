using System;

namespace EFT;

internal sealed class ObservedFoodDrinkController : Player.FoodDrinkController
{
	internal new static ObservedFoodDrinkController _E000(ObservedPlayer _E000, _E28D _E001)
	{
		return Player.FoodDrinkController._E000<ObservedFoodDrinkController>(_E000, _E001);
	}

	internal new static ObservedFoodDrinkController _E001(ObservedPlayer _E000, string _E001)
	{
		_E28D obj = ((!string.IsNullOrEmpty(_E001)) ? (((Player)_E000)._E003.Inventory._E001(_E001) as _E28D) : null);
		if (obj != null)
		{
			return ObservedFoodDrinkController._E000(_E000, obj);
		}
		throw new Exception(_E914._E000(42063));
	}
}
