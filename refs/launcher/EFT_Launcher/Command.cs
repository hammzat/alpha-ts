using System;
using System.Windows.Input;

namespace EFT_Launcher;

internal class Command : ICommand
{
	private Action _action;

	private bool _canExecute;

	public event EventHandler CanExecuteChanged;

	public Command(Action action, bool canExecute)
	{
		_action = action;
		_canExecute = canExecute;
	}

	public bool CanExecute(object parameter)
	{
		return _canExecute;
	}

	public void Execute(object parameter)
	{
		_action();
	}
}
public class Command<T> : ICommand
{
	private Action<T> _action;

	public event EventHandler CanExecuteChanged;

	public Command(Action<T> action)
	{
		_action = action;
	}

	public void Execute(object parameter)
	{
		_action((T)parameter);
	}

	public bool CanExecute(object parameter)
	{
		return true;
	}
}
