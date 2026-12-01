namespace EFT.Quests;

public class ConditionExitStatus : Condition
{
	[_E066]
	public ExitStatus status { get; private set; }

	public override bool Test(object testValue)
	{
		ExitStatus exitStatus = (ExitStatus)(int)testValue;
		return exitStatus == status;
	}
}
