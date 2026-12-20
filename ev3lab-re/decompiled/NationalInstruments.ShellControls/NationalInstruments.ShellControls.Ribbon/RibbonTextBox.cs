using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;

namespace NationalInstruments.ShellControls.Ribbon;

public class RibbonTextBox : TextBox
{
	private ICommand _command;

	private EventHandler _canExecuteEventHandler;

	private string _cacheText;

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
			if (_command != null)
			{
				_canExecuteEventHandler = CanExecuteChanged;
				_command.CanExecuteChanged += _canExecuteEventHandler;
			}
		}
	}

	public RibbonTextBox()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		base.DefaultStyleKey = typeof(RibbonTextBox);
		((Control)this).FontSize = 11.0;
		((Control)this).FontFamily = new FontFamily("Portable User Interface");
		((FrameworkElement)this).Margin = new Thickness(0.0, 2.0, 8.0, 2.0);
	}

	private void CanExecuteChanged(object sender, EventArgs e)
	{
		UpdateCanExecute();
	}

	private void UpdateCanExecute()
	{
		((Control)this).IsEnabled = Command.CanExecute(this);
	}

	protected override void OnGotFocus(RoutedEventArgs e)
	{
		_cacheText = ((TextBox)this).Text;
		base.OnGotFocus(e);
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Invalid comparison between Unknown and I4
		if ((int)e.Key == 3)
		{
			BindingExpression bindingExpression = ((FrameworkElement)this).GetBindingExpression(TextBox.TextProperty);
			if (bindingExpression != null)
			{
				bindingExpression.UpdateSource();
			}
			_cacheText = ((TextBox)this).Text;
			e.Handled = true;
		}
		else if ((int)e.Key == 8)
		{
			((TextBox)this).Text = _cacheText;
			e.Handled = true;
		}
		else
		{
			base.OnKeyDown(e);
		}
	}
}
