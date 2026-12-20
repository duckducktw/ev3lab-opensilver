using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Divelements.SandRibbon;
using NationalInstruments.ShellControls;
using NationalInstruments.ShellControls.Ribbon;

namespace NationalInstruments.SourceModel.Shell;

public class PlatformApplicationMenuItem : Divelements.SandRibbon.MenuItem
{
	private ICommand _command;

	private EventHandler _canExecuteEventHandler;

	public new ICommand Command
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
					Text = ribbonCommand.LabelTitle;
				}
				else if (string.IsNullOrEmpty(Text))
				{
					Text = "xxx";
				}
				if (ribbonCommand.LargeImageSource != null)
				{
					Image = ribbonCommand.LargeImageSource;
				}
				else if (ribbonCommand.SmallImageSource != null)
				{
					Image = ribbonCommand.SmallImageSource;
				}
				else if (Image == null)
				{
					Image = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(this, "Shell/Images/placeholder_32x32.png");
				}
			}
		}
	}

	public PlatformApplicationMenuItem()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		Activate += PlatformApplicationMenuItem_Activate;
		((FrameworkElement)this).Loaded += PlatformApplicationMenuItem_Loaded;
	}

	private void PlatformApplicationMenuItem_Loaded(object sender, RoutedEventArgs e)
	{
		if (Command == null && ((FrameworkElement)this).DataContext is ICommandProvider commandProvider)
		{
			Command = commandProvider.Command;
		}
	}

	private void PlatformApplicationMenuItem_Activate(object sender, ActivateEventArgs e)
	{
		if (Command != null)
		{
			Command.Execute(this);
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
