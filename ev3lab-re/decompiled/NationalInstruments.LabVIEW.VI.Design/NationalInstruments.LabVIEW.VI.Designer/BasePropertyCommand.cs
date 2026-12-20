using System;
using System.Windows.Input;

namespace NationalInstruments.LabVIEW.VI.Designer;

public abstract class BasePropertyCommand : IPropertyCommand, ICommand
{
	public event EventHandler CanExecuteChanged;

	protected void RaiseCanExecuteChanged()
	{
		CanExecuteChanged?.Invoke(this, EventArgs.Empty);
	}

	public abstract void SetTarget(PropertyCommandTarget target);

	public abstract bool CanExecute(object parameter);

	public abstract void Execute(object parameter);
}
