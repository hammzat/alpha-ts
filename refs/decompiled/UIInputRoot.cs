public class UIInputRoot : InputNode
{
	internal void Add(InputNode node)
	{
		_children.Add(node);
	}

	internal void _E000(InputNode _E000)
	{
		_children.Remove(_E000);
	}

	protected override ECursorResult ShouldLockCursor()
	{
		return ECursorResult.Ignore;
	}

	protected override void TranslateAxes(ref float[] axes)
	{
		axes = null;
	}

	protected override ETranslateResult TranslateCommand(ECommand command)
	{
		return ETranslateResult.Ignore;
	}
}
