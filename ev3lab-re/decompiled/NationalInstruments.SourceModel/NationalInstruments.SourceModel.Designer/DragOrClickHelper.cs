using System;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Input;
using NationalInstruments.Core.Platform.Restricted;

namespace NationalInstruments.SourceModel.Designer;

public class DragOrClickHelper
{
	private FrameworkElement _element;

	private bool _mouseDown;

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Peform", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event EventHandler PeformClick;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Peform", Justification = "TODO")]
	public event EventHandler PeformDrag;

	public DragOrClickHelper(FrameworkElement element)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected Obj, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
		_element = element;
		((UIElement)_element).MouseLeftButtonDown += HandleMouseLeftButtonDown;
		((UIElement)_element).MouseLeftButtonUp += HandleMouseLeftButtonUp;
		((UIElement)_element).MouseMove += HandleMouseMove;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Peform", Justification = "TODO")]
	public void NotifyPeformClick()
	{
		((UIElement)(object)_element).PlatformReleaseMouseCapture();
		if (PeformClick != null)
		{
			PeformClick(this, new EventArgs());
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Peform", Justification = "TODO")]
	public void NotifyPeformDrag()
	{
		((UIElement)(object)_element).PlatformReleaseMouseCapture();
		if (PeformDrag != null)
		{
			PeformDrag(this, new EventArgs());
		}
	}

	private void HandleMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		_mouseDown = true;
		((UIElement)(object)_element).PlatformCaptureMouse();
	}

	private void HandleMouseMove(object sender, MouseEventArgs e)
	{
		_element.PlatformRecordMouseEvent(e);
		if (PlatformSupport.UserStartedDrag(e) && _mouseDown)
		{
			_mouseDown = false;
			NotifyPeformDrag();
		}
	}

	private void HandleMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		if (_mouseDown)
		{
			_mouseDown = false;
			NotifyPeformClick();
		}
	}
}
