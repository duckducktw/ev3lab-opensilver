using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

public partial class Adorner : UserControl
{
	private Thumb _draggedThumb;

	private AdornerParent _adornerParent;

	private bool _lastMousePosInitialized;

	private Point _lastMousePos;





	public void SetAdornerParent(AdornerParent adornerParent)
	{
		if (!(adornerParent.AdornedElement is Image) && !(adornerParent.AdornedElement is Button))
		{
			throw new ArgumentException("AdornedElement should be an IMAGE or BUTTON");
		}
		_adornerParent = adornerParent;
	}

	public Adorner()
	{
		InitializeComponent();
		((FrameworkElement)_resizeBottomRightThumb).Cursor = Cursors.SizeNWSE;
	}

	public void Show()
	{
		double actualWidth = _adornerParent.AdornedElement.ActualWidth;
		double actualHeight = _adornerParent.AdornedElement.ActualHeight;
		((FrameworkElement)this).Width = actualWidth;
		((FrameworkElement)this).Height = actualHeight;
		((FrameworkElement)_border).Width = actualWidth;
		((FrameworkElement)_border).Height = actualHeight;
		((FrameworkElement)_gridControl).Width = actualWidth;
		((FrameworkElement)_gridControl).Height = actualHeight;
		((FrameworkElement)_gridControl).HorizontalAlignment = (HorizontalAlignment)3;
		((FrameworkElement)_gridControl).VerticalAlignment = (VerticalAlignment)3;
		((UIElement)_adornerParent.AdornedElement).IsHitTestVisible = false;
		((UIElement)this).Visibility = (Visibility)0;
	}

	public void Hide()
	{
		((UIElement)_adornerParent.AdornedElement).IsHitTestVisible = true;
		((UIElement)this).Visibility = (Visibility)1;
	}

	private void _thumb_MouseMove(object sender, MouseEventArgs e)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Expected Obj, but got Unknown
		Point position = e.GetPosition((UIElement)(object)this);
		if (!_lastMousePosInitialized)
		{
			_lastMousePos.X = position.X;
			_lastMousePos.Y = position.Y;
			_lastMousePosInitialized = true;
			return;
		}
		Point val = default;
		val.X = position.X - _lastMousePos.X;
		val.Y = position.Y - _lastMousePos.Y;
		if (_draggedThumb != null)
		{
			double num = val.X;
			double num2 = val.Y;
			if (((FrameworkElement)this).Width + num < 0.0)
			{
				num = 0.0 - ((FrameworkElement)this).Width;
			}
			if (((FrameworkElement)this).Height + num2 < 0.0)
			{
				num2 = 0.0 - ((FrameworkElement)this).Height;
			}
			((FrameworkElement)this).Width = ((FrameworkElement)this).Width + num;
			((FrameworkElement)this).Height = ((FrameworkElement)this).Height + num2;
			if (_adornerParent.AdornedElement != null)
			{
				_adornerParent.AdornedElement.Width = ((FrameworkElement)this).Width;
				_adornerParent.AdornedElement.Height = ((FrameworkElement)this).Height;
				if (_adornerParent.AdornedElement is Button && ((ContentControl)(Button)_adornerParent.AdornedElement).Content is ScrollOverControl)
				{
					ScrollOverControl scrollOverControl = (ScrollOverControl)((ContentControl)(Button)_adornerParent.AdornedElement).Content;
					Image val2 = (Image)scrollOverControl.MainUIElement;
					((FrameworkElement)val2).Width = Math.Max(0.0, ((FrameworkElement)this).Width - 6.0);
					((FrameworkElement)val2).Height = Math.Max(0.0, ((FrameworkElement)this).Height - 6.0);
					FrameworkElement scrollOverUIElement = scrollOverControl.ScrollOverUIElement;
					Image val3 = (Image)(object)((scrollOverUIElement is Image) ? scrollOverUIElement : null);
					if (val3 != null)
					{
						((FrameworkElement)val3).Width = Math.Max(0.0, ((FrameworkElement)this).Width - 6.0);
						((FrameworkElement)val3).Height = Math.Max(0.0, ((FrameworkElement)this).Height - 6.0);
					}
				}
				((FrameworkElement)_border).Width = ((FrameworkElement)this).Width;
				((FrameworkElement)_border).Height = ((FrameworkElement)this).Height;
				((FrameworkElement)_gridControl).Width = ((FrameworkElement)this).Width;
				((FrameworkElement)_gridControl).Height = ((FrameworkElement)this).Height;
				((FrameworkElement)_adornerParent).Width = ((FrameworkElement)this).Width;
				((FrameworkElement)_adornerParent).Height = ((FrameworkElement)this).Height;
			}
		}
		_lastMousePos.X = position.X;
		_lastMousePos.Y = position.Y;
	}

	private void _thumb_DragStarted(object sender, DragStartedEventArgs e)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected Obj, but got Unknown
		_draggedThumb = (Thumb)sender;
	}

	private void _thumb_DragCompleted(object sender, DragCompletedEventArgs e)
	{
		_draggedThumb = null;
		_lastMousePosInitialized = false;
		double actualWidth = _adornerParent.AdornedElement.ActualWidth;
		double actualHeight = _adornerParent.AdornedElement.ActualHeight;
		((FrameworkElement)this).Width = actualWidth;
		((FrameworkElement)this).Height = actualHeight;
		((FrameworkElement)_border).Width = actualWidth;
		((FrameworkElement)_border).Height = actualHeight;
		((FrameworkElement)_gridControl).Width = actualWidth;
		((FrameworkElement)_gridControl).Height = actualHeight;
		((FrameworkElement)_gridControl).HorizontalAlignment = (HorizontalAlignment)3;
		((FrameworkElement)_gridControl).VerticalAlignment = (VerticalAlignment)3;
		((FrameworkElement)_adornerParent).Width = actualWidth;
		((FrameworkElement)_adornerParent).Height = actualHeight;
	}

}
