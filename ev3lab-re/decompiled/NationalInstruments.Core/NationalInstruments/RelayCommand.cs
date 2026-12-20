using System;
using System.Windows;
using System.Windows.Input;

namespace NationalInstruments;

public class RelayCommand : ICommand
{
	private Predicate<object> _canExecute;

	private Action<object> _execute;

	public event EventHandler CanExecuteChanged
	{
		add
		{
			if (_canExecute != null)
			{
				System.Windows.Input.CommandManager.RequerySuggested += value;
			}
		}
		remove
		{
			if (_canExecute != null)
			{
				System.Windows.Input.CommandManager.RequerySuggested -= value;
			}
		}
	}

	public RelayCommand(Action<object> execute, Predicate<object> canExecute)
	{
		_execute = execute;
		_canExecute = canExecute;
	}

	public RelayCommand(Action<object> execute)
		: this(execute, null)
	{
	}

	public bool CanExecute(object parameter)
	{
		if (_canExecute == null)
		{
			return true;
		}
		return _canExecute(parameter);
	}

	public void Execute(object parameter)
	{
		_execute(parameter);
	}
}
