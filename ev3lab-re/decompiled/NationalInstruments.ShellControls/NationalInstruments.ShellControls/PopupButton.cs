using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using NationalInstruments.ShellControls.Ribbon;

namespace NationalInstruments.ShellControls;

public class PopupButton : Button, IInputElement
{
	public static readonly DependencyProperty CommandProperty = DependencyProperty.Register("Command", typeof(ICommand), typeof(PopupButton), new PropertyMetadata((object)null, (PropertyChangedCallback)OnCommandPropertyChanged));

	public static readonly DependencyProperty CommandParameterProperty = DependencyProperty.Register("CommandParameter", typeof(object), typeof(PopupButton), new PropertyMetadata((object)null, (PropertyChangedCallback)OnCommandParameterPropertyChanged));

	private Image _defaultContent;

	private bool _loaded;

	private EventHandler _canExecuteEventHandler;

	public RoutedCommand Command
	{
		get
		{
			return ((DependencyObject)this).GetValue(CommandProperty) as RoutedCommand;
		}
		set
		{
			((DependencyObject)this).SetValue(CommandProperty, (object)value);
		}
	}

	public object CommandParameter
	{
		get
		{
			return ((DependencyObject)this).GetValue(CommandParameterProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CommandParameterProperty, value);
		}
	}

	public PopupButton()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected Obj, but got Unknown
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected Obj, but got Unknown
		base.DefaultStyleKey = typeof(PopupButton);
		((FrameworkElement)this).Loaded += HandleLoaded;
		((FrameworkElement)this).Unloaded += HandleUnloaded;
		((FrameworkElement)this).LayoutUpdated += HandleLayoutUpdated;
		((ButtonBase)this).Click += HandleClick;
		_defaultContent = new Image();
		_defaultContent.Stretch = (Stretch)0;
		((FrameworkElement)_defaultContent).SetBinding(Image.SourceProperty, new Binding("SmallImageSource"));
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		if (((ContentControl)this).Content == null)
		{
			((ContentControl)this).Content = _defaultContent;
		}
		((Control)this).IsTabStop = false;
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		try
		{
			base.OnMouseMove(e);
		}
		catch (ArgumentException)
		{
		}
	}

	private static void OnCommandPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		PopupButton popupButton = d as PopupButton;
		popupButton.UpdateFromCommand(e);
	}

	private static void OnCommandParameterPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		PopupButton popupButton = d as PopupButton;
		popupButton.UpdateFromCommand(e);
	}

	protected virtual void UpdateFromCommand(DependencyPropertyChangedEventArgs e)
	{
		RoutedCommand routedCommand = e.OldValue as RoutedCommand;
		RoutedCommand routedCommand2 = e.NewValue as RoutedCommand;
		if (routedCommand != null)
		{
			routedCommand.CanExecuteChanged -= _canExecuteEventHandler;
			_canExecuteEventHandler = null;
		}
		if (routedCommand2 != null)
		{
			_canExecuteEventHandler = CanExecuteChanged;
			routedCommand2.CanExecuteChanged += _canExecuteEventHandler;
		}
		if (Command is RibbonCommand ribbonCommand)
		{
			((FrameworkElement)_defaultContent).DataContext = ribbonCommand;
			ToolTipService.SetToolTip((DependencyObject)(object)this, (object)ribbonCommand.LabelTitle);
		}
	}

	private void HandleClick(object sender, RoutedEventArgs e)
	{
		if (Command != null)
		{
			Command.Execute(CommandParameter, sender as IInputElement);
		}
	}

	private void HandleLayoutUpdated(object sender, EventArgs e)
	{
		InitializeCommand();
	}

	private void HandleLoaded(object sender, RoutedEventArgs e)
	{
		_loaded = true;
		InitializeCommand();
		UpdateCanExecute();
	}

	private void HandleUnloaded(object sender, RoutedEventArgs e)
	{
		_loaded = false;
	}

	private void InitializeCommand()
	{
		if (Command == null)
		{
			if (((FrameworkElement)this).DataContext is RibbonCommand command)
			{
				Command = command;
			}
			else if (((FrameworkElement)this).DataContext is ICommandProvider commandProvider)
			{
				Command = commandProvider.Command;
			}
		}
		if (Command != null)
		{
			((FrameworkElement)this).LayoutUpdated -= HandleLayoutUpdated;
		}
	}

	private void CanExecuteChanged(object sender, EventArgs e)
	{
		UpdateCanExecute();
	}

	private void UpdateCanExecute()
	{
		if (_loaded && Command != null)
		{
			((Control)this).IsEnabled = Command.CanExecute(CommandParameter, this);
		}
	}

	static PopupButton()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
	}
}
