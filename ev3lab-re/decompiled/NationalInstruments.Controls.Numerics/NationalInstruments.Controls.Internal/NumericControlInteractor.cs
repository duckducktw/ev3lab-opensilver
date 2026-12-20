using System.Windows.Input;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

internal sealed class NumericControlInteractor
{
	private readonly INumericControlInteractorTarget _target;

	public bool EnableKeyboard { get; set; }

	public bool EnableScrollWheel { get; set; }

	public bool IsReadOnly => _target.IsReadOnly;

	public bool IsKeyboardInteractionEnabled
	{
		get
		{
			if (EnableKeyboard)
			{
				return !IsReadOnly;
			}
			return false;
		}
	}

	public bool IsScrollWheelInteractionEnabled
	{
		get
		{
			if (EnableScrollWheel)
			{
				return !IsReadOnly;
			}
			return false;
		}
	}

	public NumericControlInteractor(INumericControlInteractorTarget target)
	{
		_target = target;
		EnableKeyboard = true;
		EnableScrollWheel = true;
	}

	public static void CanExecuteCommand(object sender, CanExecuteRoutedEventArgs e)
	{
		string comparand = e.Parameter as string;
		if ("Keyboard".OrdinalEqual(comparand))
		{
			INumericControlInteractorTarget numericControlInteractorTarget = sender.AssertType<INumericControlInteractorTarget>(new string[0]);
			e.CanExecute = numericControlInteractorTarget.Interactor.IsKeyboardInteractionEnabled;
		}
		else
		{
			e.CanExecute = true;
		}
		e.Handled = true;
	}

	public static void ExecuteCommand(object sender, ExecutedRoutedEventArgs e)
	{
		INumericControlInteractorTarget numericControlInteractorTarget = sender.AssertType<INumericControlInteractorTarget>(new string[0]);
		RoutedCommand routedCommand = e.Command.AssertType<RoutedCommand>(new string[0]);
		if (routedCommand == NumericControlCommands.CommitValueCommand)
		{
			numericControlInteractorTarget.CommitValueChange();
		}
		else if (routedCommand == NumericControlCommands.CancelValueCommand)
		{
			numericControlInteractorTarget.CancelValueChange();
		}
		else if (routedCommand == NumericControlCommands.IncrementCommand)
		{
			numericControlInteractorTarget.DoMultipleIncrement(1);
		}
		else if (routedCommand == NumericControlCommands.DecrementCommand)
		{
			numericControlInteractorTarget.DoMultipleIncrement(-1);
		}
	}

	public void ExecuteScrollWheelInteraction(object sender, MouseWheelEventArgs e)
	{
		if (IsScrollWheelInteractionEnabled)
		{
			int multiple = e.Delta / 120;
			_target.DoMultipleIncrement(multiple);
			e.Handled = true;
		}
		else if (IsReadOnly)
		{
			e.Handled = true;
		}
	}
}
