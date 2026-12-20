using System;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using NationalInstruments.Core;
using NationalInstruments.ShellControls.Ribbon;

namespace NationalInstruments.ShellControls;

public class DropDownButton : HeaderedItemsControl, IInputElement
{
	public static readonly DependencyProperty CommandProperty = DependencyProperty.Register("Command", typeof(ICommand), typeof(DropDownButton), new PropertyMetadata((object)null, (PropertyChangedCallback)OnCommandPropertyChanged));

	public static readonly DependencyProperty CommandParameterProperty = DependencyProperty.Register("CommandParameter", typeof(object), typeof(DropDownButton), new PropertyMetadata((object)null, (PropertyChangedCallback)OnCommandParameterPropertyChanged));

	public static readonly DependencyProperty TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(DropDownButton), new PropertyMetadata((object)string.Empty));

	public static readonly DependencyProperty SmallImageProperty = DependencyProperty.Register("SmallImage", typeof(ImageSource), typeof(DropDownButton), new PropertyMetadata((object)null));

	private bool _loaded;

	private EventHandler _canExecuteEventHandler;

	private PopupMenuFrame _popupFrame;

	private readonly ItemsControl _itemsControl;

	private bool _isPressed;

	private bool _isMouseOver;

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

	public string Text
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(TextProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TextProperty, (object)value);
		}
	}

	public ImageSource SmallImage
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (ImageSource)((DependencyObject)this).GetValue(SmallImageProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(SmallImageProperty, (object)value);
		}
	}

	public DropDownButton()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected Obj, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected Obj, but got Unknown
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected Obj, but got Unknown
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected Obj, but got Unknown
		base.DefaultStyleKey = typeof(DropDownButton);
		((FrameworkElement)this).Loaded += HandleLoaded;
		((FrameworkElement)this).Unloaded += HandleUnloaded;
		((FrameworkElement)this).LayoutUpdated += HandleLayoutUpdated;
		((UIElement)this).MouseLeftButtonDown += HandleClick;
		((UIElement)this).MouseEnter += HandleMouseEnter;
		((UIElement)this).MouseLeave += HandleMouseLeave;
		_popupFrame = new PopupMenuFrame();
		((UIElement)_popupFrame).Visibility = (Visibility)1;
		_itemsControl = new ItemsControl();
		((FrameworkElement)_itemsControl).HorizontalAlignment = (HorizontalAlignment)3;
		((Control)_itemsControl).Background = (Brush)(object)Brushes.White;
		Binding val = new Binding();
		val.Source = this;
		val.Path = new PropertyPath("Items", new object[0]);
		((FrameworkElement)_itemsControl).SetBinding(ItemsControl.ItemsSourceProperty, val);
		((PresentationFrameworkCollection<object>)(object)_popupFrame.Items).Add((object)_itemsControl);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "useTransitions", Justification = "TODO")]
	protected void GotoVisualState(bool useTransitions)
	{
		if (_isPressed)
		{
			VisualStateManager.GoToState((Control)(object)this, "Pressed", true);
		}
		else if (_isMouseOver)
		{
			VisualStateManager.GoToState((Control)(object)this, "MouseOver", true);
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "Normal", true);
		}
	}

	internal void HandleMouseEnter(object sender, MouseEventArgs e)
	{
		_isMouseOver = true;
		GotoVisualState(useTransitions: true);
	}

	internal void HandleMouseLeave(object sender, MouseEventArgs e)
	{
		_isMouseOver = false;
		GotoVisualState(useTransitions: true);
	}

	private static void OnCommandPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		DropDownButton dropDownButton = d as DropDownButton;
		dropDownButton.UpdateFromCommand(e);
	}

	private static void OnCommandParameterPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		DropDownButton dropDownButton = d as DropDownButton;
		dropDownButton.UpdateFromCommand(e);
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
			if (ribbonCommand.LabelTitle != null)
			{
				Text = ribbonCommand.LabelTitle;
				ToolTipService.SetToolTip((DependencyObject)(object)this, (object)Text);
			}
			if (!string.IsNullOrEmpty(ribbonCommand.ToolTipDescription))
			{
				ToolTipService.SetToolTip((DependencyObject)(object)this, (object)ribbonCommand.ToolTipDescription);
			}
			if (ribbonCommand.SmallImageSource != null)
			{
				SmallImage = ribbonCommand.SmallImageSource;
			}
		}
	}

	internal void HandleClick(object sender, RoutedEventArgs e)
	{
		_isPressed = true;
		GotoVisualState(useTransitions: true);
		((UIElement)_popupFrame).Visibility = (Visibility)0;
		((FrameworkElement)_popupFrame).DataContext = ((FrameworkElement)this).DataContext;
		_popupFrame.PopupFrameClosed += PopupFrameClosed;
		_popupFrame.OpenPopup((UIElement)(object)this, Placement.BelowBottomLeft);
		if (Command != null)
		{
			Command.Execute(CommandParameter, this);
		}
	}

	private void PopupFrameClosed(object sender, EventArgs e)
	{
		_popupFrame.PopupFrameClosed -= PopupFrameClosed;
		_isPressed = false;
		GotoVisualState(useTransitions: true);
	}

	private void HandleLayoutUpdated(object sender, EventArgs e)
	{
		InitializeCommand();
	}

	internal void HandleLoaded(object sender, RoutedEventArgs e)
	{
		_loaded = true;
		InitializeCommand();
		UpdateCanExecute();
	}

	internal void HandleUnloaded(object sender, RoutedEventArgs e)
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

	static DropDownButton()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected Obj, but got Unknown
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Expected Obj, but got Unknown
	}
}
