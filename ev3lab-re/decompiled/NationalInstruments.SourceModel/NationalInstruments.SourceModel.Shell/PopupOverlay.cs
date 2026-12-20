using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using NationalInstruments.Core;
using NationalInstruments.SourceModel.Designer;

namespace NationalInstruments.SourceModel.Shell;

public partial class PopupOverlay : Canvas
{
	private UIElement _popupElement;

	private Placement _placement;

	private FrameworkElement _relativeTo;

	public static readonly DependencyProperty CustomTopProperty = DependencyProperty.Register("CustomTop", typeof(double), typeof(PopupOverlay), new PropertyMetadata((PropertyChangedCallback)OnCustomTopChanged));

	public static readonly DependencyProperty CustomLeftProperty = DependencyProperty.Register("CustomLeft", typeof(double), typeof(PopupOverlay), new PropertyMetadata((PropertyChangedCallback)OnCustomTopChanged));

	private bool _mouseDown;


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

	private bool IsOpen => ((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Count != 0;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event EventHandler PopupClosed;

	private static void OnCustomTopChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		PopupOverlay popupOverlay = d as PopupOverlay;
		popupOverlay.LayoutPopup();
	}

	public PopupOverlay()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		InitializeComponent();
		((UIElement)this).MouseLeftButtonDown += PopupOverlay_MouseLeftButtonDown;
		((UIElement)this).MouseLeftButtonUp += PopupOverlay_MouseLeftButtonUp;
		((Panel)this).Background = (Brush)new SolidColorBrush(Colors.Transparent);
		UIHelpers.SetHitTestOverlay((DependencyObject)(object)this, hitTestOverlay: true);
		((UIElement)this).IsHitTestVisible = false;
	}

	public void ShowPopup(UIElement popup, UIElement relativeTo, Placement preferredPlacement)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected Obj, but got Unknown
		((UIElement)this).IsHitTestVisible = true;
		_placement = preferredPlacement;
		_relativeTo = (FrameworkElement)(object)((relativeTo is FrameworkElement) ? relativeTo : null);
		_popupElement = popup;
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Add(popup);
		if (popup is AdornerPopupPanel adornerPopupPanel)
		{
			adornerPopupPanel.CloseButtonClicked += AdornerPopup_CloseButtonClicked;
		}
		LayoutPopup();
	}

	private void AdornerPopup_CloseButtonClicked(object sender, RoutedEventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		if (sender is AdornerPopupPanel adornerPopupPanel)
		{
			adornerPopupPanel.CloseButtonClicked -= AdornerPopup_CloseButtonClicked;
		}
		ClosePopup();
	}

	public void ClosePopup()
	{
		if (IsOpen)
		{
			_popupElement = null;
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Clear();
			((UIElement)this).IsHitTestVisible = false;
			if (PopupClosed != null)
			{
				PopupClosed(this, EventArgs.Empty);
			}
		}
	}

	private void LayoutPopup()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		Point val = UIHelpers.GetPreferredRelativePosition((FrameworkElement)_popupElement, (FrameworkElement)(object)this, _relativeTo, _placement);
		if (_placement == Placement.Custom)
		{
			Rect visualBoundingRect = UIHelpers.GetVisualBoundingRect(_relativeTo, (FrameworkElement)(object)this);
			val = new Point(visualBoundingRect.Left + CustomLeft, visualBoundingRect.Top + CustomTop);
		}
		((DependencyObject)_popupElement).SetValue(Canvas.LeftProperty, (object)val.X);
		((DependencyObject)_popupElement).SetValue(Canvas.TopProperty, (object)val.Y);
	}

	private void PopupOverlay_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		_mouseDown = true;
	}

	private void PopupOverlay_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		if (_mouseDown)
		{
			_mouseDown = false;
			ClosePopup();
		}
	}

	[DebuggerNonUserCode]
	static PopupOverlay()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
	}
}
