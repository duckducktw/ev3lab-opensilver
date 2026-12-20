using System.Windows;

namespace NationalInstruments.Controls.Internal;

internal class TimelineViewerRangeSelectorThumbInteractor
{
	private TimelineViewerRangeSelectorThumb _target;

	private bool _dragging;

	private Point _startPosition;

	public TimelineViewerRangeSelectorThumbInteractor(TimelineViewerRangeSelectorThumb target)
	{
		_target = target;
	}

	public void HandleRangeSelectorThumbMouseMove(Point currentPos)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		if (!_dragging)
		{
			return;
		}
		double num = currentPos.X - _startPosition.X;
		double num2 = currentPos.Y - _startPosition.Y;
		if (!(currentPos.X < 0.0) && !(currentPos.Y < 0.0) && !(currentPos.X > ((FrameworkElement)((FrameworkElement)_target).Parent).ActualWidth) && !(currentPos.Y > ((FrameworkElement)((FrameworkElement)_target).Parent).ActualHeight))
		{
			if (num != 0.0 || num2 != 0.0)
			{
				_target.RaiseDragDelta(num, num2);
			}
			_startPosition = currentPos;
		}
	}

	public void HandleRangeSelectorThumbLostCapture()
	{
		_dragging = false;
		_target.RaiseDragCompleted(0.0, 0.0, canceled: false);
	}

	public void HandleRangeSelectorThumbMouseLeftButtonUp(object sender)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		_dragging = false;
		((UIElement)sender).ReleaseMouseCapture();
		_target.RaiseDragCompleted(0.0, 0.0, canceled: false);
	}

	public void HandleRangeSelectorThumbMouseLeftButtonDown(object sender, Point pos)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		((UIElement)sender).CaptureMouse();
		_dragging = true;
		_target.RaiseDragStarted(0.0, 0.0);
		_startPosition = pos;
	}
}
