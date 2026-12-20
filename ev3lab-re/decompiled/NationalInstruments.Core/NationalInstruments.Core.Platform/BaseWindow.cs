using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Core.Localization.Restricted;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.Core.Platform;

public class BaseWindow : UserControl
{
	private const string DefaultLocalizedWindowTitleKey = "Title";

	public static readonly DependencyProperty DisplaysPopupWindowProperty = DependencyProperty.RegisterAttached("DisplaysPopupWindow", typeof(IDisplayPopupWindow), typeof(BaseWindow), (PropertyMetadata)(object)new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits));

	public static bool ShowModalTestMode;

	private IDisplayPopupWindow _popupOwner;

	private Popup _popup;

	private DialogCloseHandler _closeHandler;

	private object _userState;

	private bool _isActive;

	private Grid _rootGrid;

	private Grid _windowGrid;

	private string _title;

	public static Panel TestPanelToAddSelfTo;

	public static readonly DependencyProperty InitialWidthProperty = DependencyProperty.Register("InitialWidth", typeof(double), typeof(BaseWindow), new PropertyMetadata((object)double.NaN));

	public static readonly DependencyProperty InitialHeightProperty = DependencyProperty.Register("InitialHeight", typeof(double), typeof(BaseWindow), new PropertyMetadata((object)double.NaN));

	public string Title
	{
		get
		{
			if (_title == null)
			{
				_title = GetLocalizedTitle(((object)this).GetType(), null, null, returnNullIfNotFound: true);
			}
			return _title;
		}
		set
		{
			if (_title == null)
			{
				_title = GetLocalizedTitle(((object)this).GetType(), null, value, returnNullIfNotFound: true);
			}
			else
			{
				_title = value;
			}
		}
	}

	public double InitialWidth
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(InitialWidthProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(InitialWidthProperty, (object)value);
		}
	}

	public double InitialHeight
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(InitialHeightProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(InitialHeightProperty, (object)value);
		}
	}

	public event EventHandler<CancelEventArgs> Closing;

	public static void SetDisplaysPopupWindow(DependencyObject d, IDisplayPopupWindow displaysPopup)
	{
		d.SetValue(DisplaysPopupWindowProperty, (object)displaysPopup);
	}

	public static IDisplayPopupWindow GetDisplaysPopupWindow(DependencyObject d)
	{
		return d.GetValue(DisplaysPopupWindowProperty) as IDisplayPopupWindow;
	}

	public static string GetLocalizedTitle(Type typeToLocateResources, string resourceKey, string fallbackName, bool returnNullIfNotFound)
	{
		string resourceKey2 = (string.IsNullOrWhiteSpace(resourceKey) ? "Title" : resourceKey);
		return LocalizationHelpers.GetLocalizedString(typeToLocateResources, resourceKey2, fallbackName, appendTypeNameToFallback: false, returnNullIfNotFound, null);
	}

	public void ShowModal(DependencyObject reference, DialogCloseHandler closeHandler, object userState)
	{
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Expected Obj, but got Unknown
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Expected Obj, but got Unknown
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Expected Obj, but got Unknown
		if (ShowModalTestMode)
		{
			if (TestPanelToAddSelfTo != null)
			{
				try
				{
					((PresentationFrameworkCollection<UIElement>)(object)TestPanelToAddSelfTo.Children).Add((UIElement)(object)this);
				}
				catch (ArgumentException)
				{
				}
			}
			closeHandler?.Invoke(this, userState);
			return;
		}
		if (Application.Current.RootVisual is IDebugAssertLog)
		{
			IDebugAssertLog debugAssertLog = (IDebugAssertLog)Application.Current.RootVisual;
			debugAssertLog.DebugLogAssert(assertion: false, "ShowModal Dialog Invoked (unexpected)");
		}
		if (Application.Current.RootVisual is IShowX3Dialog)
		{
			IShowX3Dialog showX3Dialog = (IShowX3Dialog)Application.Current.RootVisual;
			showX3Dialog.ShowErrorDialog(ErrorType.GenericError);
			closeHandler?.Invoke(this, userState);
			return;
		}
		((Control)this).TabNavigation = (KeyboardNavigationMode)1;
		_closeHandler = closeHandler;
		_userState = userState;
		_popupOwner = GetPopupOwner(reference);
		if (_popupOwner != null)
		{
			_popupOwner.ShowModalWindow(this);
			return;
		}
		if (!_isActive)
		{
			_isActive = true;
			UIElement rootVisual = Application.Current.RootVisual;
			_rootGrid = (Grid)(object)((rootVisual is Grid) ? rootVisual : null);
			if (_rootGrid == null)
			{
				UIElement rootVisual2 = Application.Current.RootVisual;
				UserControl val = (UserControl)(object)((rootVisual2 is UserControl) ? rootVisual2 : null);
				if (val != null)
				{
					UIElement content = val.Content;
					_rootGrid = (Grid)(object)((content is Grid) ? content : null);
				}
				else
				{
					UIElement rootVisual3 = Application.Current.RootVisual;
					ContentControl val2 = (ContentControl)(object)((rootVisual3 is ContentControl) ? rootVisual3 : null);
					if (val2 != null)
					{
						object content2 = val2.Content;
						_rootGrid = (Grid)((content2 is Grid) ? content2 : null);
					}
				}
			}
			if (_rootGrid == null)
			{
				_popup = new Popup();
				_popup.Closed += PopupClosed;
				Application.Current.Host.Content.Resized += OnHostResize;
			}
			_windowGrid = new Grid();
			Rectangle val3 = new Rectangle();
			((Shape)val3).Fill = (Brush)(object)Brushes.Black;
			((UIElement)val3).Opacity = 0.2;
			ModalDialog modalDialog = new ModalDialog(this);
			((FrameworkElement)modalDialog).HorizontalAlignment = (HorizontalAlignment)1;
			((FrameworkElement)modalDialog).VerticalAlignment = (VerticalAlignment)1;
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_windowGrid).Children).Add((UIElement)(object)val3);
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_windowGrid).Children).Add((UIElement)(object)modalDialog);
			if (_popup != null)
			{
				ResizePopupPanel();
				_popup.Child = (UIElement)(object)_windowGrid;
				_popup.IsOpen = true;
				return;
			}
			if (((PresentationFrameworkCollection<ColumnDefinition>)(object)_rootGrid.ColumnDefinitions).Count > 0)
			{
				((DependencyObject)_windowGrid).SetValue(Grid.ColumnSpanProperty, (object)((PresentationFrameworkCollection<ColumnDefinition>)(object)_rootGrid.ColumnDefinitions).Count);
			}
			if (((PresentationFrameworkCollection<RowDefinition>)(object)_rootGrid.RowDefinitions).Count > 0)
			{
				((DependencyObject)_windowGrid).SetValue(Grid.RowSpanProperty, (object)((PresentationFrameworkCollection<RowDefinition>)(object)_rootGrid.RowDefinitions).Count);
			}
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_rootGrid).Children).Add((UIElement)(object)_windowGrid);
			return;
		}
		throw new InvalidOperationException("This modal dialog is already being shown.");
	}

	private void OnHostResize(object sender, EventArgs e)
	{
		if (_popup != null && _popup.IsOpen)
		{
			ResizePopupPanel();
		}
	}

	private void ResizePopupPanel()
	{
		((FrameworkElement)_windowGrid).Width = Application.Current.Host.Content.ActualWidth;
		((FrameworkElement)_windowGrid).Height = Application.Current.Host.Content.ActualHeight;
		if (Application.Current.Host.Settings.EnableAutoZoom)
		{
			double zoomFactor = Application.Current.Host.Content.ZoomFactor;
			if (zoomFactor != 0.0 && zoomFactor != 1.0)
			{
				Grid windowGrid = _windowGrid;
				((FrameworkElement)windowGrid).Height = ((FrameworkElement)windowGrid).Height / zoomFactor;
				Grid windowGrid2 = _windowGrid;
				((FrameworkElement)windowGrid2).Width = ((FrameworkElement)windowGrid2).Width / zoomFactor;
			}
		}
	}

	private static IDisplayPopupWindow GetPopupOwner(DependencyObject reference)
	{
		return reference.GetPseudoInheritedValue(DisplaysPopupWindowProperty) as IDisplayPopupWindow;
	}

	private void PopupClosed(object sender, EventArgs e)
	{
		Closed();
	}

	public void Close()
	{
		if (_popupOwner != null)
		{
			_popupOwner.CloseModalWindow(this);
			return;
		}
		_isActive = false;
		if (_popup != null)
		{
			_popup.IsOpen = false;
			Application.Current.Host.Content.Resized -= OnHostResize;
			_popup = null;
		}
		else if (_rootGrid != null)
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_rootGrid).Children).Remove((UIElement)(object)_windowGrid);
			_rootGrid = null;
			Closed();
		}
		_windowGrid = null;
	}

	public void WindowClosing(CancelEventArgs e)
	{
		if (Closing != null)
		{
			Closing(this, e);
		}
	}

	public void Closed()
	{
		if (_closeHandler != null)
		{
			_closeHandler(this, _userState);
		}
	}

	public void SetContent(FrameworkElement content)
	{
		((UserControl)this).Content = (UIElement)(object)content;
	}

	static BaseWindow()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected Obj, but got Unknown
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected Obj, but got Unknown
	}
}
