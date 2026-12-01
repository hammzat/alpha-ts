public abstract class UIInputNode : InputNode, _E826
{
	protected _E82B UI = new _E82B();

	public new void _E000()
	{
		Close();
	}

	public virtual void _E2B7()
	{
		_E2D4();
	}

	public virtual void Close()
	{
		UI.Dispose();
		_E2D5();
	}

	public virtual void _E2D4(bool _E000 = false)
	{
		base.gameObject.SetActive(value: true);
	}

	public virtual void _E2D5()
	{
		base.gameObject.SetActive(value: false);
	}
}
