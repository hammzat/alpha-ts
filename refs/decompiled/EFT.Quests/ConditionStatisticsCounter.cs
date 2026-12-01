namespace EFT.Quests;

public class ConditionStatisticsCounter : ConditionOneTarget
{
	private _E535._E536 _counter;

	[_E064]
	public _E535._E536 counter
	{
		get
		{
			if (_counter == null)
			{
				_counter = _E534._E000(base.target);
			}
			return _counter;
		}
	}
}
