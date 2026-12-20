using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace NationalInstruments.Core.Platform.Restricted;

public class DragDropOverlay : Panel
{
	public static readonly DependencyProperty DragDropOverlayProperty = DependencyProperty.RegisterAttached("DragDropOverlay", typeof(DragDropOverlay), typeof(DragDropOverlay), (PropertyMetadata)(object)new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.None));

	private Action<DragDropEffects> _dragComplete;

	private DispatcherTimer _moveTimer;

	private ContentAdorner _customCursorAdorner;

	private ImageSource _noDropImageSource;

	private UIPosition _lastUIPosition;

	private object _lastMoveSender;

	private bool ShowingCustomCursor => ((FrameworkElement)this).Cursor == Cursors.None;

	private bool IsRouting => _moveTimer != null;

	private Image CustomCursor { get; set; }

	public DragDropOverlay()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		CustomCursor = new Image();
		((UIElement)CustomCursor).IsHitTestVisible = false;
		((FrameworkElement)CustomCursor).Cursor = Cursors.None;
		((FrameworkElement)CustomCursor).Width = 16.0;
		((FrameworkElement)CustomCursor).Height = 16.0;
		((UIElement)CustomCursor).CacheMode = (CacheMode)new BitmapCache();
		_customCursorAdorner = new ContentAdorner(UIHelpers.RootVisual, (FrameworkElement)(object)CustomCursor);
		UIHelpers.SetHitTestOverlay((DependencyObject)(object)this, hitTestOverlay: true);
		// OpenSilver port: DragDrop_None.png resides in NationalInstruments.SourceModel
		_noDropImageSource = (ImageSource)new System.Windows.Media.Imaging.BitmapImage(new Uri("/NationalInstruments.SourceModel;component/Shell/Images/DragDrop_None.png", UriKind.Relative));
	}

	public static DragDropOverlay GetDragDropOverlay(DependencyObject visual)
	{
		return (DragDropOverlay)visual.GetPseudoInheritedValue(DragDropOverlayProperty);
	}

	internal void BeginRouting(Action<DragDropEffects> dragComplete)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected Obj, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected Obj, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected Obj, but got Unknown
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected Obj, but got Unknown
		_dragComplete = dragComplete;
		((Panel)this).Background = (Brush)new SolidColorBrush(Colors.Transparent);
		((UIElement)this).MouseEnter += DragDropCanvas_MouseEnter;
		((UIElement)this).MouseLeave += DragDropCanvas_MouseLeave;
		((UIElement)this).MouseLeftButtonDown += DragDropCanvas_MouseLeftButtonDown;
		((UIElement)this).MouseLeftButtonUp += DragDropCanvas_MouseLeftButtonUp;
		((UIElement)this).MouseMove += DragDropCanvas_MouseMove;
		UIHelpers.RootVisual.AddHandler(UIElement.KeyDownEvent, (Delegate)new KeyEventHandler(HandleKeyDown), true);
		((FrameworkElement)this).Cursor = Cursors.None;
		ShowCursor(Cursors.Arrow);
		((UIElement)this).CaptureMouse();
		_moveTimer = new DispatcherTimer();
		_moveTimer.Interval = UIHelpers.FrameRateTimerSpan;
		_moveTimer.Tick += MoveTimer_TickHandler;
		_moveTimer.Start();
	}

	private void MoveTimer_TickHandler(object sender, EventArgs e)
	{
		if (_lastUIPosition != null)
		{
			DoMoveTimerTick(_lastMoveSender, _lastUIPosition);
			_lastUIPosition = null;
			_lastMoveSender = null;
		}
	}

	internal void DoMoveTimerTick(object sender, UIPosition position)
	{
		if (_moveTimer != null)
		{
			UpdateEffect(DragDrop.TranslateMouseMove(sender, position), position);
		}
	}

	internal void EndRouting()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected Obj, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected Obj, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected Obj, but got Unknown
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected Obj, but got Unknown
		if (_dragComplete != null)
		{
			_dragComplete(DragDropEffects.None);
			_dragComplete = null;
		}
		((UIElement)this).MouseEnter -= DragDropCanvas_MouseEnter;
		((UIElement)this).MouseLeave -= DragDropCanvas_MouseLeave;
		((UIElement)this).MouseLeftButtonDown -= DragDropCanvas_MouseLeftButtonDown;
		((UIElement)this).MouseLeftButtonUp -= DragDropCanvas_MouseLeftButtonUp;
		((UIElement)this).MouseMove -= DragDropCanvas_MouseMove;
		UIHelpers.RootVisual.RemoveHandler(UIElement.KeyDownEvent, (Delegate)new KeyEventHandler(HandleKeyDown));
		((Panel)this).Background = null;
		ShowCursor(Cursors.Arrow);
		((UIElement)this).ReleaseMouseCapture();
		if (_moveTimer != null)
		{
			_moveTimer.Stop();
			_moveTimer = null;
		}
	}

	internal void OnMouseLeftButtonUp(object sender, UIPosition mousePosition)
	{
		UpdateEffect(DragDrop.TranslateMouseLeftButtonUp(sender, mousePosition), mousePosition);
	}

	internal void OnMouseLeftButtonDown(object sender, UIPosition mousePosition)
	{
		UpdateEffect(DragDrop.TranslateMouseLeftButtonDown(sender, mousePosition), mousePosition);
	}

	internal void OnMouseLeave(object sender, UIPosition mousePosition)
	{
		UpdateEffect(DragDrop.TranslateMouseLeave(sender, mousePosition), mousePosition);
		ShowCursor(Cursors.Arrow);
	}

	internal void OnMouseEnter(object sender, UIPosition mousePosition)
	{
		UpdateEffect(DragDrop.TranslateMouseEnter(sender, mousePosition), mousePosition);
		((UIElement)CustomCursor).Visibility = (Visibility)0;
	}

	private void DragDropCanvas_MouseMove(object sender, MouseEventArgs e)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (ShowingCustomCursor)
		{
			_customCursorAdorner.Position = e.GetPosition(_customCursorAdorner.AdornedElement);
		}
		_lastMoveSender = sender;
		_lastUIPosition = new UIPosition((FrameworkElement)sender, e);
	}

	private void DragDropCanvas_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		OnMouseLeftButtonUp(sender, new UIPosition((FrameworkElement)sender, (MouseEventArgs)(object)e));
		e.Handled = true;
	}

	private void DragDropCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		OnMouseLeftButtonDown(sender, new UIPosition((FrameworkElement)sender, (MouseEventArgs)(object)e));
		e.Handled = true;
	}

	private void DragDropCanvas_MouseLeave(object sender, MouseEventArgs e)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		OnMouseLeave(sender, new UIPosition((FrameworkElement)sender, e));
	}

	private void DragDropCanvas_MouseEnter(object sender, MouseEventArgs e)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		OnMouseEnter(sender, new UIPosition((FrameworkElement)sender, e));
	}

	private void HandleKeyDown(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		Key key = e.Key;
		if ((int)key == 8)
		{
			DragDrop.FinishDragDrop();
			e.Handled = true;
		}
	}

	private void UpdateEffect(DragDropEffects effect, UIPosition position)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		_customCursorAdorner.Position = position.GetPosition(_customCursorAdorner.AdornedElement);
		if (Mouse.OverrideCursor == null)
		{
			if (effect == DragDropEffects.None)
			{
				ShowCustomCursor(_noDropImageSource);
			}
			else
			{
				ShowCursor(Cursors.Arrow);
			}
		}
		else
		{
			ShowCustomCursor(null);
		}
	}

	private void ShowCursor(Cursor cursor)
	{
		if (ShowingCustomCursor)
		{
			AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer((UIElement)(object)this);
			if (adornerLayer != null)
			{
				adornerLayer.Remove(_customCursorAdorner);
			}
			else
			{
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Remove((UIElement)(object)CustomCursor);
			}
		}
		((FrameworkElement)this).Cursor = cursor;
	}

	private void ShowCustomCursor(ImageSource imageSource)
	{
		if (IsRouting && (!ShowingCustomCursor || CustomCursor.Source != imageSource))
		{
			CustomCursor.Source = imageSource;
			((FrameworkElement)this).Cursor = Cursors.None;
			AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer((UIElement)(object)this);
			if (adornerLayer != null)
			{
				Canvas.SetZIndex((UIElement)(object)_customCursorAdorner, 5);
				adornerLayer.Add(_customCursorAdorner);
			}
			else
			{
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Add((UIElement)(object)CustomCursor);
			}
		}
	}
}
