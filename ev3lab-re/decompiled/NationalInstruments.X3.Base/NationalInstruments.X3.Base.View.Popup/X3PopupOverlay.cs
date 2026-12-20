using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.Base.View.Popup;

public partial class X3PopupOverlay : Canvas
{
	private FrameworkElement _popupElement;

	private Placement _placement;

	private FrameworkElement _relativeTo;

	public static readonly DependencyProperty CustomTopProperty = DependencyProperty.Register("CustomTop", typeof(double), typeof(X3PopupOverlay), new PropertyMetadata((PropertyChangedCallback)OnCustomTopChanged));

	public static readonly DependencyProperty CustomLeftProperty = DependencyProperty.Register("CustomLeft", typeof(double), typeof(X3PopupOverlay), new PropertyMetadata((PropertyChangedCallback)OnCustomTopChanged));

	public static readonly DependencyProperty PopupPositionAroundOriginProperty = DependencyProperty.Register("PopupPositionAroundOrigin", typeof(PopupPositionAroundOrigin), typeof(X3PopupOverlay), new PropertyMetadata((PropertyChangedCallback)OnCustomTopChanged));

	private MouseButtonEventArgs _initialMouseLeftClick;


	public double CustomTop
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(CustomTopProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CustomTopProperty, (object)value);
		}
	}

	public double CustomLeft
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(CustomLeftProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CustomLeftProperty, (object)value);
		}
	}

	public PopupPositionAroundOrigin PopupPositionAroundOrigin
	{
		get
		{
			return (PopupPositionAroundOrigin)((DependencyObject)this).GetValue(PopupPositionAroundOriginProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PopupPositionAroundOriginProperty, (object)value);
		}
	}

	private bool IsOpen
	{
		get
		{
			X3Log.DebugLog.Assert(!((((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Count != 0) ^ (_popupElement != null)), "Warning: One false, one true. Not ok.");
			return ((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Count != 0;
		}
	}

	public event EventHandler<PopupClosedEventArgs> PopupClosed;

	private static void OnCustomTopChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		X3PopupOverlay x3PopupOverlay = d as X3PopupOverlay;
		x3PopupOverlay.LayoutPopup();
	}

	public X3PopupOverlay()
	{
		InitializeComponent();
		UIHelpers.SetHitTestOverlay((DependencyObject)(object)this, hitTestOverlay: true);
	}

	public void ShowPopup(FrameworkElement popup, UIElement relativeTo, Placement preferredPlacement, MouseButtonEventArgs initalMouseEventArgs)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected Obj, but got Unknown
		ClosePopup();
		_placement = preferredPlacement;
		_relativeTo = (FrameworkElement)(object)((relativeTo is FrameworkElement) ? relativeTo : null);
		_initialMouseLeftClick = initalMouseEventArgs;
		_popupElement = popup;
		_popupElement.SizeChanged += _popupElement_SizeChanged;
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Add((UIElement)(object)popup);
		AddClickOffPopupHandler();
		LayoutPopup();
	}

	private void _popupElement_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		LayoutPopup();
	}

	public void ClosePopup()
	{
		ClosePopup(cancel: false);
	}

	public void ClosePopup(bool cancel)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		if (IsOpen)
		{
			if (((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Count > 0 && ((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)[0] is IPopupControlOnClosing)
			{
				((IPopupControlOnClosing)((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)[0]).OnClosing();
			}
			_initialMouseLeftClick = null;
			_popupElement.SizeChanged -= _popupElement_SizeChanged;
			_popupElement = null;
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Clear();
			if (PopupClosed != null)
			{
				PopupClosed(this, new PopupClosedEventArgs(cancel));
			}
			RemoveClickOffPopupHandler();
		}
	}

	private void LayoutPopup()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		Point val = UIHelpers.GetPreferredRelativePosition(_popupElement, (FrameworkElement)(object)this, _relativeTo, _placement);
		if (_placement == Placement.Custom)
		{
			Rect visualBoundingRect = UIHelpers.GetVisualBoundingRect(_relativeTo, (FrameworkElement)(object)this);
			val = new Point(visualBoundingRect.Left + CustomLeft, visualBoundingRect.Top + CustomTop);
		}
		switch (PopupPositionAroundOrigin)
		{
		case PopupPositionAroundOrigin.BottomRight:
			((DependencyObject)_popupElement).SetValue(Canvas.LeftProperty, (object)val.X);
			((DependencyObject)_popupElement).SetValue(Canvas.TopProperty, (object)val.Y);
			break;
		case PopupPositionAroundOrigin.TopRight:
			((DependencyObject)_popupElement).SetValue(Canvas.LeftProperty, (object)val.X);
			((DependencyObject)_popupElement).SetValue(Canvas.TopProperty, (object)(val.Y - _popupElement.ActualHeight));
			break;
		case PopupPositionAroundOrigin.BottomLeft:
			((DependencyObject)_popupElement).SetValue(Canvas.LeftProperty, (object)(val.X - _popupElement.ActualWidth));
			((DependencyObject)_popupElement).SetValue(Canvas.TopProperty, (object)val.Y);
			break;
		case PopupPositionAroundOrigin.TopLeft:
			((DependencyObject)_popupElement).SetValue(Canvas.LeftProperty, (object)(val.X - _popupElement.ActualWidth));
			((DependencyObject)_popupElement).SetValue(Canvas.TopProperty, (object)(val.Y - _popupElement.ActualHeight));
			break;
		case PopupPositionAroundOrigin.BottomCenter:
			((DependencyObject)_popupElement).SetValue(Canvas.LeftProperty, (object)(val.X - Math.Floor(_popupElement.ActualWidth / 2.0)));
			((DependencyObject)_popupElement).SetValue(Canvas.TopProperty, (object)val.Y);
			break;
		case PopupPositionAroundOrigin.TopCenter:
			((DependencyObject)_popupElement).SetValue(Canvas.LeftProperty, (object)val.X);
			((DependencyObject)_popupElement).SetValue(Canvas.TopProperty, (object)(val.Y - Math.Floor(_popupElement.ActualHeight / 2.0)));
			break;
		default:
			((DependencyObject)_popupElement).SetValue(Canvas.LeftProperty, (object)val.X);
			((DependencyObject)_popupElement).SetValue(Canvas.TopProperty, (object)val.Y);
			break;
		}
	}

	private void AddClickOffPopupHandler()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		UIHelpers.RootVisual.AddHandler(UIElement.MouseLeftButtonDownEvent, (Delegate)new MouseButtonEventHandler(OnAnyLeftClick_ClosePopup), true);
	}

	private void RemoveClickOffPopupHandler()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		_initialMouseLeftClick = null;
		UIHelpers.RootVisual.RemoveHandler(UIElement.MouseLeftButtonDownEvent, (Delegate)new MouseButtonEventHandler(OnAnyLeftClick_ClosePopup));
	}

	private void OnAnyLeftClick_ClosePopup(object sender, MouseButtonEventArgs e)
	{
		if (_initialMouseLeftClick != null && e == _initialMouseLeftClick)
		{
			_initialMouseLeftClick = null;
			return;
		}
		object originalSource = ((RoutedEventArgs)e).OriginalSource;
		UIElement visualAboveTarget = PlatformSupport.GetVisualAboveTarget((DependencyObject)((originalSource is DependencyObject) ? originalSource : null));
		if (visualAboveTarget != null && !((DependencyObject)(object)_popupElement).IsAncestorOf((DependencyObject)(object)visualAboveTarget) && ((DependencyObject)(object)UIHelpers.RootVisual).IsAncestorOf((DependencyObject)(object)visualAboveTarget))
		{
			ClosePopup();
		}
	}

	[DebuggerNonUserCode]
	static X3PopupOverlay()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected Obj, but got Unknown
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected Obj, but got Unknown
	}
}
