using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace NationalInstruments.ShellControls.Ribbon;

public sealed class RibbonRadioButton : RadioButton, ICheckableCommandParameter
{
	private ICommand _command;

	private EventHandler _canExecuteEventHandler;

	public ICommand Command
	{
		get
		{
			return _command;
		}
		set
		{
			if (_command != null)
			{
				_command.CanExecuteChanged -= _canExecuteEventHandler;
				_canExecuteEventHandler = null;
			}
			_command = value;
			if (_command == null)
			{
				return;
			}
			_canExecuteEventHandler = CanExecuteChanged;
			_command.CanExecuteChanged += _canExecuteEventHandler;
			if (_command is RibbonCommand ribbonCommand)
			{
				if (ribbonCommand.LabelTitle != null)
				{
					((ContentControl)this).Content = ribbonCommand.LabelTitle;
				}
				else if (((ContentControl)this).Content == null)
				{
					((ContentControl)this).Content = "xxx";
				}
			}
		}
	}

	object ICheckableCommandParameter.Parameter
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	bool ICheckableCommandParameter.IsChecked
	{
		get
		{
			return ((ToggleButton)this).IsChecked.Value;
		}
		set
		{
			((ToggleButton)this).IsChecked = value;
		}
	}

	public RibbonRadioButton()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected Obj, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected Obj, but got Unknown
		((Control)this).Foreground = (Brush)new SolidColorBrush(Colors.Black);
		((Control)this).FontSize = 11.0;
		((Control)this).FontFamily = new FontFamily("Portable User Interface");
		((FrameworkElement)this).Loaded += HandleLoaded;
		((FrameworkElement)this).LayoutUpdated += HandleLayoutUpdated;
		((ButtonBase)this).Click += HandleClick;
	}

	private void HandleClick(object sender, RoutedEventArgs e)
	{
		if (Command != null)
		{
			Command.Execute(sender);
		}
	}

	private void HandleLayoutUpdated(object sender, EventArgs e)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		if (Command == null && ((FrameworkElement)this).DataContext is ICommandProvider commandProvider)
		{
			Command = commandProvider.Command;
		}
		if (Command != null)
		{
			((FrameworkElement)this).Loaded -= HandleLoaded;
			((FrameworkElement)this).LayoutUpdated -= HandleLayoutUpdated;
		}
	}

	private void HandleLoaded(object sender, RoutedEventArgs e)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		if (Command == null && ((FrameworkElement)this).DataContext is ICommandProvider commandProvider)
		{
			Command = commandProvider.Command;
		}
		if (Command != null)
		{
			((FrameworkElement)this).Loaded -= HandleLoaded;
			((FrameworkElement)this).LayoutUpdated -= HandleLayoutUpdated;
		}
	}

	private void CanExecuteChanged(object sender, EventArgs e)
	{
		UpdateCanExecute();
	}

	private void UpdateCanExecute()
	{
		((Control)this).IsEnabled = Command.CanExecute(this);
	}
}
