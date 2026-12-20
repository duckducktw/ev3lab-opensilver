using System;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using Divelements.SandRibbon;

namespace NationalInstruments.ShellControls.Ribbon;

public class RibbonButton : Divelements.SandRibbon.Button, IProvideRibbonLayout, IInputElement
{
	private bool _loaded;

	private ICommand _command;

	private EventHandler _canExecuteEventHandler;

	public static readonly RoutedEvent ClickEvent = EventManager.RegisterRoutedEvent("RibbonButtonClick", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(RibbonButton));

	public RibbonItemSize DefaultSizeDefinition => Size;

	public new RibbonItemSize Size
	{
		get
		{
			return (RibbonItemSize)((DependencyObject)this).GetValue(Divelements.SandRibbon.Button.SizeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(Divelements.SandRibbon.Button.SizeProperty, (object)(ButtonSize)value);
		}
	}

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
			_command = value as RoutedCommand;
			if (_command == null)
			{
				return;
			}
			_canExecuteEventHandler = CanExecuteChanged;
			_command.CanExecuteChanged += _canExecuteEventHandler;
			if (!(_command is RibbonCommand ribbonCommand))
			{
				return;
			}
			if (ribbonCommand.LabelTitle != null)
			{
				Text = ribbonCommand.LabelTitle;
				if (Size == RibbonItemSize.Small)
				{
					((DependencyObject)this).SetValue(ToolTipService.ToolTipProperty, (object)Text);
				}
			}
			else if (string.IsNullOrEmpty(Text))
			{
				Text = "xxx";
			}
			if (!string.IsNullOrEmpty(ribbonCommand.ToolTipDescription) && Size != RibbonItemSize.Small)
			{
				((DependencyObject)this).SetValue(ToolTipService.ToolTipProperty, (object)ribbonCommand.ToolTipDescription);
			}
			if (ribbonCommand.LargeImageSource != null)
			{
				LargeImage = ribbonCommand.LargeImageSource;
			}
			else if (LargeImage == null)
			{
				LargeImage = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(this, "Shell/Images/placeholder_32x32.png");
			}
			if (ribbonCommand.SmallImageSource != null)
			{
				SmallImage = ribbonCommand.SmallImageSource;
			}
			else if (SmallImage == null)
			{
				SmallImage = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(this, "Shell/Images/placeholder_16x16.png");
			}
		}
	}

	[Obsolete("This needs to go away post EAR for consistency between wpf & silverlight. Instead should use RibbonToggleButton.")]
	public ICheckableCommandParameter CheckableCommandParameter
	{
		get
		{
			return CommandParameter as ICheckableCommandParameter;
		}
		set
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected Obj, but got Unknown
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Expected Obj, but got Unknown
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Expected Obj, but got Unknown
			CommandParameter = value;
			Binding val = new Binding("IsChecked");
			val.Source = CommandParameter;
			val.Mode = (BindingMode)3;
			((FrameworkElement)this).SetBinding(Divelements.SandRibbon.Button.IsCheckedProperty, val);
			val = new Binding("LargeImage");
			val.Source = CommandParameter;
			val.Mode = (BindingMode)3;
			((FrameworkElement)this).SetBinding(Divelements.SandRibbon.Button.LargeImageProperty, val);
			val = new Binding("SmallImage");
			val.Source = CommandParameter;
			val.Mode = (BindingMode)3;
			((FrameworkElement)this).SetBinding(Divelements.SandRibbon.Button.SmallImageProperty, val);
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event RoutedEventHandler Click
	{
		add
		{
			((UIElement)(object)this).AddHandler(ClickEvent, value);
		}
		remove
		{
			((UIElement)(object)this).RemoveHandler(ClickEvent, value);
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "Want people using ribboncommand")]
	public static RibbonButton Create(RibbonItemSize size, RibbonCommand command)
	{
		return Create(size, command, null);
	}

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "Want people using ribboncommand")]
	public static RibbonButton Create(RibbonItemSize size, RibbonCommand command, object parameter)
	{
		RibbonButton ribbonButton = new RibbonButton();
		ribbonButton.Command = command;
		ribbonButton.Size = size;
		ribbonButton.CommandParameter = parameter;
		return ribbonButton;
	}

	public RibbonButton()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected Obj, but got Unknown
		((FrameworkElement)this).Style = ThemeHelpers.GetThemeStyle(typeof(Divelements.SandRibbon.Button));
		((FrameworkElement)this).Loaded += HandleLoaded;
		((FrameworkElement)this).Unloaded += HandleUnloaded;
		((FrameworkElement)this).LayoutUpdated += HandleLayoutUpdated;
		Activate += HandleActivate;
		CheckableCommandParameter = new CheckableCommandParameter();
		CollapseToMedium = CollapseThreshold.WhenGroupIsMedium;
		CollapseToSmall = CollapseThreshold.WhenGroupIsSmall;
	}

	private void HandleActivate(object sender, ActivateEventArgs e)
	{
		((UIElement)this).RaiseEvent(new RoutedEventArgs(ClickEvent, (DependencyObject)(object)this));
		if (Command is RoutedCommand routedCommand)
		{
			routedCommand.Execute(CommandParameter, sender as IInputElement);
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

	private void CanExecuteChanged(object sender, EventArgs e)
	{
		UpdateCanExecute();
	}

	private void UpdateCanExecute()
	{
		RoutedCommand routedCommand = Command as RoutedCommand;
		if (_loaded && routedCommand != null)
		{
			((Control)this).IsEnabled = routedCommand.CanExecute(CommandParameter, this);
		}
	}
}
