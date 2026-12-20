using System;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using NationalInstruments.Core;
using NationalInstruments.ShellControls.Ribbon;

namespace NationalInstruments.ShellControls;

public class DropDownButtonItem : Button, IInputElement
{
	public static readonly DependencyProperty CommandProperty = DependencyProperty.Register("Command", typeof(ICommand), typeof(DropDownButtonItem), new PropertyMetadata((object)null, (PropertyChangedCallback)OnCommandPropertyChanged));

	public static readonly DependencyProperty CommandParameterProperty = DependencyProperty.Register("CommandParameter", typeof(object), typeof(DropDownButtonItem), new PropertyMetadata((object)null, (PropertyChangedCallback)OnCommandParameterPropertyChanged));

	public static readonly DependencyProperty IsCheckedProperty = DependencyProperty.Register("IsChecked", typeof(bool), typeof(DropDownButtonItem), new PropertyMetadata((object)false, (PropertyChangedCallback)OnIsCheckedChanged));

	public static readonly DependencyProperty TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(DropDownButtonItem), new PropertyMetadata((object)string.Empty));

	public static readonly DependencyProperty SmallImageProperty = DependencyProperty.Register("SmallImage", typeof(ImageSource), typeof(DropDownButtonItem), new PropertyMetadata((object)null));

	private ItemClickCheckBehavior _checkClickBehavior;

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

	public bool IsChecked
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsCheckedProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsCheckedProperty, (object)value);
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

	public ItemClickCheckBehavior CheckClickBehavior
	{
		get
		{
			return _checkClickBehavior;
		}
		set
		{
			_checkClickBehavior = value;
		}
	}

	public DropDownButtonItem()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		base.DefaultStyleKey = typeof(DropDownButtonItem);
		((FrameworkElement)this).Loaded += HandleLoaded;
		((FrameworkElement)this).Unloaded += HandleUnloaded;
		((FrameworkElement)this).LayoutUpdated += HandleLayoutUpdated;
		((ButtonBase)this).Click += HandleClick;
	}

	private static void OnIsCheckedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		DropDownButtonItem dropDownButtonItem = d as DropDownButtonItem;
		dropDownButtonItem.UpdateCheckedState(withTransitions: true);
	}

	private static void OnCommandPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		DropDownButtonItem dropDownButtonItem = d as DropDownButtonItem;
		dropDownButtonItem.UpdateFromCommand(e);
	}

	private static void OnCommandParameterPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		DropDownButtonItem dropDownButtonItem = d as DropDownButtonItem;
		dropDownButtonItem.UpdateFromCommand(e);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "withTransitions", Justification = "TODO")]
	protected void UpdateCheckedState(bool withTransitions)
	{
		if (IsChecked)
		{
			VisualStateManager.GoToState((Control)(object)this, "Checked", true);
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "Unchecked", true);
		}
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
		if (Command != null)
		{
			Command.Execute(CommandParameter, this);
		}
		switch (CheckClickBehavior)
		{
		case ItemClickCheckBehavior.Toggle:
			IsChecked = !IsChecked;
			break;
		case ItemClickCheckBehavior.OnOnly:
			IsChecked = true;
			break;
		}
		UIHelpers.GetParentOfType<PopupMenuFrame>((DependencyObject)(object)this, null)?.ClosePopup();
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
		UpdateCheckedState(withTransitions: false);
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

	static DropDownButtonItem()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected Obj, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected Obj, but got Unknown
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected Obj, but got Unknown
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Expected Obj, but got Unknown
	}
}
