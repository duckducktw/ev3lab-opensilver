using System;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using Divelements.SandRibbon;
using NationalInstruments.Core.ValueConverters;

namespace NationalInstruments.ShellControls.Ribbon;

public class RibbonMenuItem : Divelements.SandRibbon.MenuItem, ICheckableCommandParameter
{
	private ICommand _command;

	private EventHandler _canExecuteEventHandler;

	private TextBlock _textContent;

	public static readonly RoutedEvent ClickEvent = EventManager.RegisterRoutedEvent("Click", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(RibbonMenuItem));

	public RibbonItemSize Size { get; set; }

	public new RibbonPopup Popup
	{
		get
		{
			if (((ContentControl)this).Content == null)
			{
				((ContentControl)this).Content = new RibbonPopup();
			}
			return ((ContentControl)this).Content as RibbonPopup;
		}
	}

	public ItemCollection Items
	{
		get
		{
			if (Popup != null)
			{
				return ((ItemsControl)Popup).Items;
			}
			return null;
		}
	}

	public string Header
	{
		get
		{
			return Text;
		}
		set
		{
			Text = value;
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
				if (ribbonCommand.LargeImageSource != null && Size == RibbonItemSize.Large)
				{
					Image = ribbonCommand.LargeImageSource;
				}
				else if (ribbonCommand.SmallImageSource != null)
				{
					Image = ribbonCommand.SmallImageSource;
				}
				else if (Image == null)
				{
					Image = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(this, "UserInterface/Images/placeholder_16x16.png");
				}
			}
		}
	}

	object ICheckableCommandParameter.Parameter
	{
		get
		{
			return CommandParameter;
		}
		set
		{
			CommandParameter = value;
		}
	}

	bool ICheckableCommandParameter.IsChecked
	{
		get
		{
			return IsChecked;
		}
		set
		{
			IsChecked = value;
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

	public static RibbonMenuItem Create(string text, string propertyPath, object value)
	{
		return Create(text, propertyPath, null, value);
	}

	public static RibbonMenuItem Create(string text, string propertyPath, ImageSource imageSource, object value)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		RibbonMenuItem ribbonMenuItem = new RibbonMenuItem();
		Binding val = new Binding(propertyPath);
		val.Converter = (IValueConverter)(object)new IsEqualConverter();
		val.ConverterParameter = value;
		val.Mode = (BindingMode)3;
		((FrameworkElement)ribbonMenuItem).SetBinding(System.Windows.Controls.MenuItem.IsCheckedProperty, val);
		ribbonMenuItem.Image = imageSource;
		ribbonMenuItem.Text = text;
		ribbonMenuItem.Activate += AutoCheck_Activate;
		return ribbonMenuItem;
	}

	public RibbonMenuItem()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected Obj, but got Unknown
		base.DefaultStyleKey = typeof(RibbonMenuItem);
		((FrameworkElement)this).Style = ThemeHelpers.GetThemeStyle(typeof(System.Windows.Controls.MenuItem));
		Size = RibbonItemSize.Medium;
		_textContent = new TextBlock();
		TextBlock textContent = _textContent;
		DependencyProperty textProperty = TextBlock.TextProperty;
		Binding val = new Binding("Text");
		val.Source = this;
		((FrameworkElement)textContent).SetBinding(textProperty, val);
		((ContentControl)this).Content = _textContent;
	}

	private static void AutoCheck_Activate(object sender, ActivateEventArgs e)
	{
		RibbonMenuItem ribbonMenuItem = sender as RibbonMenuItem;
		ribbonMenuItem.IsChecked = true;
	}

	protected override void OnActivate(ActivateEventArgs e)
	{
		base.OnActivate(e);
		((UIElement)this).RaiseEvent(new RoutedEventArgs(ClickEvent, (DependencyObject)(object)this));
		if (Command is RoutedCommand routedCommand)
		{
			routedCommand.Execute(CommandParameter, this);
		}
		else if (Command != null)
		{
			Command.Execute(CommandParameter);
		}
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		UpdateContent(((ContentControl)this).Content);
	}

	protected override void OnContentChanged(object oldContent, object newContent)
	{
		UpdateContent(newContent);
		base.OnContentChanged(oldContent, newContent);
	}

	private void UpdateContent(object newContent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		ContentPresenter val = (ContentPresenter)base.GetTemplateChild("ContentPresenter");
		if (val != null)
		{
			if (newContent is RibbonPopup)
			{
				val.Content = _textContent;
			}
			else
			{
				val.Content = newContent;
			}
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
