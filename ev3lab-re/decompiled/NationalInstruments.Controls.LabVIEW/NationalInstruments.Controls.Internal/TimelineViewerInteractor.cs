using System.Collections;
using System.Collections.Specialized;
using System.Windows;
using System.Windows.Input;
using NationalInstruments.Controls.Data;

namespace NationalInstruments.Controls.Internal;

internal class TimelineViewerInteractor
{
	private TimelineViewer _target;

	public TimelineViewerInteractor(TimelineViewer target)
	{
		_target = target;
	}

	public void HandleScrollViewerSizeChanged()
	{
		if (((FrameworkElement)_target.ScrollViewer).ActualWidth > ((FrameworkElement)_target.Root).ActualWidth)
		{
			IDataMapper<double> dataMapper = _target.Axis.GetDataMapper();
			double value = 0.0;
			double relativeValue = ((FrameworkElement)_target.ScrollViewer).ActualWidth / ((FrameworkElement)_target.Root).ActualWidth;
			if (dataMapper.TryInverseMap(relativeValue, out value))
			{
				_target.UpdateAxisRange(value * 1000.0);
			}
		}
	}

	public void HandleItemsChanged(NotifyCollectionChangedAction action, IList oldItems, int oldStartingIndex, IList newItems, int newStartingIndex)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Expected Obj, but got Unknown
		switch (action)
		{
		case NotifyCollectionChangedAction.Add:
		{
			if (newItems == null || _target.ItemsPanel == null)
			{
				break;
			}
			int num = 0;
			{
				foreach (object newItem in newItems)
				{
					FrameworkElement val2 = _target.CreateTimelineFromTemplate(newItem);
					val2.Width = ((FrameworkElement)_target.Root).Width;
					((PresentationFrameworkCollection<UIElement>)(object)_target.ItemsPanel.Children).Insert(newStartingIndex + num, (UIElement)(object)val2);
					num++;
				}
				break;
			}
		}
		case NotifyCollectionChangedAction.Remove:
			if (oldItems != null && _target.ItemsPanel != null)
			{
				for (int num2 = oldItems.Count - 1; num2 >= 0; num2--)
				{
					((PresentationFrameworkCollection<UIElement>)(object)_target.ItemsPanel.Children).RemoveAt(oldStartingIndex + num2);
				}
			}
			break;
		case NotifyCollectionChangedAction.Replace:
			if (newItems != null && _target.ItemsPanel != null)
			{
				for (int i = 0; i < newItems.Count; i++)
				{
					FrameworkElement val = (FrameworkElement)((PresentationFrameworkCollection<UIElement>)(object)_target.ItemsPanel.Children)[newStartingIndex + i];
					val.DataContext = null;
					val.DataContext = newItems[i];
				}
			}
			break;
		}
	}

	public void HandleItemRangeChanging(TimelineViewerItem item, TimelineData oldRange, TimelineData newRange)
	{
		int num = ((PresentationFrameworkCollection<UIElement>)(object)_target.ItemsPanel.Children).IndexOf((UIElement)(object)item);
		if (num >= 0)
		{
			double num2 = 0.0;
			int time = newRange.KeyFrames[newRange.KeyFrames.Count - 1].Time;
			num2 = ((newRange.KeyFrames[0].Time == oldRange.KeyFrames[0].Time) ? item.TimeToPos(time) : item.TimeToPos(newRange.KeyFrames[0].Time));
			_target.UpdateScrollViewer(num2);
			_target.UpdateAxisRange(time);
		}
	}

	public void HandleItemRangeChanged(TimelineViewerItem item, TimelineData oldRange, TimelineData newRange)
	{
		int num = 0;
		foreach (TimelineViewerItem item2 in (PresentationFrameworkCollection<UIElement>)(object)_target.ItemsPanel.Children)
		{
			if (item2 != item)
			{
				num++;
				continue;
			}
			break;
		}
		int num2 = 0;
		IEnumerator enumerator2 = _target.TimelineSource.GetEnumerator();
		while (enumerator2.MoveNext())
		{
			if (num2 == num)
			{
				_ = (TimelineData)enumerator2.Current;
				break;
			}
			num2++;
		}
		TimelineRangeChangedEventArgs e = new TimelineRangeChangedEventArgs();
		e.OldRange = oldRange;
		e.NewRange = newRange;
		e.TimelineIndex = num;
		_target.RaiseTimelineDataChanged(e);
	}

	public void HandleThumbClick(TimelineViewerItem item, UIElement thumb, int keyFrameIndex, MouseButtonEventArgs originalEventArgs)
	{
		int num = 0;
		foreach (TimelineViewerItem item2 in (PresentationFrameworkCollection<UIElement>)(object)_target.ItemsPanel.Children)
		{
			if (item2 != item)
			{
				num++;
				continue;
			}
			break;
		}
		TimelineData timelineData = null;
		int num2 = 0;
		IEnumerator enumerator2 = _target.TimelineSource.GetEnumerator();
		while (enumerator2.MoveNext())
		{
			if (num2 == num)
			{
				timelineData = (TimelineData)enumerator2.Current;
				break;
			}
			num2++;
		}
		TimelineDataSelectedEventArgs e = new TimelineDataSelectedEventArgs();
		e.Thumb = thumb;
		e.TimelineIndex = num;
		e.TimelineData = timelineData;
		e.KeyFrameIndex = keyFrameIndex;
		e.OriginalEventArgs = originalEventArgs;
		_target.RaiseTimelineDataSelectedEvent(e);
	}
}
