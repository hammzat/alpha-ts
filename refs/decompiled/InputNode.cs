using System.Collections.Generic;

public abstract class InputNode : InputNodeAbstract
{
	public enum ETranslateResult
	{
		Ignore,
		Block,
		BlockAll
	}

	public void _E000()
	{
		_children.Clear();
		for (int i = 0; i < base.transform.childCount; i++)
		{
			InputNode component = base.transform.GetChild(i).GetComponent<InputNode>();
			if (component != null)
			{
				_children.Add(component);
				component._E000();
			}
		}
	}

	protected override void TranslateInput(List<ECommand> commands, ref float[] axes, ref ECursorResult shouldLockCursor)
	{
		base.TranslateInput(commands, ref axes, ref shouldLockCursor);
		int num = 0;
		while (num < commands.Count)
		{
			switch (TranslateCommand(commands[num]))
			{
			case ETranslateResult.Block:
				commands.RemoveAt(num);
				continue;
			case ETranslateResult.BlockAll:
				break;
			default:
				num++;
				continue;
			}
			commands.Clear();
			break;
		}
		if (axes != null)
		{
			TranslateAxes(ref axes);
		}
		ECursorResult eCursorResult = ShouldLockCursor();
		if (shouldLockCursor == ECursorResult.Ignore)
		{
			shouldLockCursor = eCursorResult;
		}
	}

	protected abstract ETranslateResult TranslateCommand(ECommand command);

	protected abstract void TranslateAxes(ref float[] axes);

	protected abstract ECursorResult ShouldLockCursor();
}
