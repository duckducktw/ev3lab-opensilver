using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.Controls.Internal;

internal class TimelineViewerItemInteractor
{
	private TimelineViewerItem _target;

	public TimelineViewerItemInteractor(TimelineViewerItem target)
	{
		_target = target;
	}

	public void HandleCanvasSizeChanged(double newWidth)
	{
		if (_target.StartThumb != null && _target.EndThumb != null && _target.RangeLine != null && _target.Track != null)
		{
			double thumbHeight = _target.StartThumb.ThumbHeight;
			_target.Track.X2 = newWidth;
			_target.Track.Y1 = 5.0 + thumbHeight / 2.0;
			_target.Track.Y2 = 5.0 + thumbHeight / 2.0;
			Canvas.SetTop((UIElement)(object)_target.StartThumb, 5.0);
			Canvas.SetTop((UIElement)(object)_target.EndThumb, 5.0);
			Canvas.SetTop((UIElement)(object)_target.RangeLine, 5.0);
		}
		if (_target.KeyframeThumbs == null)
		{
			return;
		}
		foreach (TimelineViewerRangeSelectorThumb keyframeThumb in _target.KeyframeThumbs)
		{
			Canvas.SetTop((UIElement)(object)keyframeThumb, 5.0);
		}
	}

	public void HandleStartThumbDragStarted()
	{
		_target.ClearStartTip();
		_target.StartMovingThumb(_target.StartThumb, 0);
	}

	public void HandleStartThumbDragDelta(double horizontalChange)
	{
		if (_target.DraggingThumb != _target.StartThumb)
		{
			return;
		}
		_target.Moved = true;
		double left = Canvas.GetLeft((UIElement)(object)_target.StartThumb);
		left += horizontalChange;
		if (left > 0.0 - _target.StartThumb.ThumbWidth / 2.0)
		{
			TimelineViewerRangeSelectorThumb timelineViewerRangeSelectorThumb = _target.NextThumb(_target.StartThumb);
			if (left - _target.StartThumb.ThumbWidth / 2.0 < Canvas.GetLeft((UIElement)(object)timelineViewerRangeSelectorThumb) - timelineViewerRangeSelectorThumb.ThumbWidth / 2.0)
			{
				_target.MoveThumb(_target.StartThumb, left, 0);
			}
		}
	}

	public void HandleStartThumbDragCompleted()
	{
		_target.UpdateStartTip();
		_target.UpdateEndTip();
		_target.CompleteThumb();
	}

	public void HandleEndThumbDragStarted()
	{
		_target.ClearEndTip();
		_target.StartMovingThumb(_target.EndThumb, _target.InternalKeyFrames.Count - 1);
	}

	public void HandleEndThumbDragDelta(double horizontalChange)
	{
		if (_target.DraggingThumb == _target.EndThumb)
		{
			_target.Moved = true;
			double left = Canvas.GetLeft((UIElement)(object)_target.EndThumb);
			left += horizontalChange;
			TimelineViewerRangeSelectorThumb timelineViewerRangeSelectorThumb = _target.PreviousThumb(_target.DraggingThumb);
			if (left - _target.DraggingThumb.ThumbWidth / 2.0 > Canvas.GetLeft((UIElement)(object)timelineViewerRangeSelectorThumb) - timelineViewerRangeSelectorThumb.ThumbWidth / 2.0)
			{
				_target.MoveThumb(_target.EndThumb, left, _target.InternalKeyFrames.Count - 1);
			}
		}
	}

	public void HandleEndThumbDragCompleted()
	{
		_target.UpdateEndTip();
		_target.CompleteThumb();
	}

	public void HandleKeyframeThumbDragStarted(object sender)
	{
		TimelineViewerRangeSelectorThumb timelineViewerRangeSelectorThumb = (TimelineViewerRangeSelectorThumb)sender;
		_target.ClearKeyframeTips();
		_target.StartMovingThumb(timelineViewerRangeSelectorThumb, _target.KeyframeThumbs.IndexOf(timelineViewerRangeSelectorThumb) + 1);
	}

	public void HandleKeyframeThumbDragDelta(double horizontalChange)
	{
		if (!_target.KeyframeThumbs.Contains(_target.DraggingThumb))
		{
			return;
		}
		_target.Moved = true;
		double left = Canvas.GetLeft((UIElement)(object)_target.DraggingThumb);
		left += horizontalChange;
		if (left > 0.0 - _target.DraggingThumb.ThumbWidth / 2.0)
		{
			TimelineViewerRangeSelectorThumb timelineViewerRangeSelectorThumb = _target.NextThumb(_target.DraggingThumb);
			TimelineViewerRangeSelectorThumb timelineViewerRangeSelectorThumb2 = _target.PreviousThumb(_target.DraggingThumb);
			if (left - _target.DraggingThumb.ThumbWidth / 2.0 < Canvas.GetLeft((UIElement)(object)timelineViewerRangeSelectorThumb) - timelineViewerRangeSelectorThumb.ThumbWidth / 2.0 && left - _target.DraggingThumb.ThumbWidth / 2.0 > Canvas.GetLeft((UIElement)(object)timelineViewerRangeSelectorThumb2) - timelineViewerRangeSelectorThumb2.ThumbWidth / 2.0)
			{
				_target.MoveThumb(_target.DraggingThumb, left, _target.KeyframeThumbs.IndexOf(_target.DraggingThumb) + 1);
			}
		}
	}

	public void HandleKeyframeThumbDragCompleted()
	{
		_target.UpdateKeyframeTips();
		_target.CompleteThumb();
	}

	public void HandleKeyFrameSelectorClick(double range)
	{
		_target.UpdateOldRange();
		double num = range + _target.StartThumb.ThumbWidth / 2.0;
		int num2 = (int)_target.PosToTime(num) + _target.KeyFrames[0].Time;
		int count = _target.InternalKeyFrames.Count;
		int i;
		for (i = 0; i < count - 1 && _target.InternalKeyFrames[i].Time <= num2; i++)
		{
		}
		TimelineKeyFrameData item = new TimelineKeyFrameData(num2, null);
		_target.InternalKeyFrames.Insert(i, item);
		_target.SetKeyFramesProperty();
		_target.MakeKeyframeThumb(num, i);
		_target.RaiseRangeChanged();
	}
}
