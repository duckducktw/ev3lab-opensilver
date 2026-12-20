using System;
using System.Windows;
using System.Windows.Input;

namespace NationalInstruments.Controls.LabVIEW.Design;

public class SimpleCommand : ICommand
{
	private CanExecuteProc _canExecute;

	private ExecuteProc _execute;

	public event EventHandler CanExecuteChanged;

	private static bool DefaultCanExecuteProc(object parameter)
	{
		return true;
	}

	public SimpleCommand(ExecuteProc proc)
		: this(DefaultCanExecuteProc, proc)
	{
	}

	public SimpleCommand(CanExecuteProc canExecute, ExecuteProc execute)
	{
		canExecute.VerifyArgumentIsNotNull("canExecute");
		execute.VerifyArgumentIsNotNull("execute");
		_canExecute = canExecute;
		_execute = execute;
	}

	public void InvalidateCanExecute()
	{
		CommandManager.InvalidateRequerySuggested();
		RaiseCanExecuteChanged();
	}

	public bool CanExecute(object parameter)
	{
		return _canExecute(parameter);
	}

	private void RaiseCanExecuteChanged()
	{
		CanExecuteChanged?.Invoke(this, EventArgs.Empty);
	}

	public void Execute(object parameter)
	{
		_execute(parameter);
	}
}
