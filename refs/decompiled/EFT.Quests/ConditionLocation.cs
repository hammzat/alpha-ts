namespace EFT.Quests;

public class ConditionLocation : Condition
{
	[_E066]
	public string target { get; private set; }

	public override bool Test(object testValue)
	{
		string text = (string)testValue;
		return target == text;
	}
}
