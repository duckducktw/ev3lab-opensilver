using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace NationalInstruments.Controls.Internal;

internal class TimelineViewerRangeSelectorLineInteractor
{
	private IWeakEventListener<DispatcherTimer> _privateBackingFieldForProperty_DispatcherTimerTickListener;

	private TimelineViewerRangeSelectorLine _target;

	private DispatcherTimer _keyframeSelectorDelay;

	private IWeakEventListener<DispatcherTimer> DispatcherTimerTickListener
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_DispatcherTimerTickListener, null))
			{
				DispatcherTimerTickListener = WeakEvent.CreateDispatcherTimerTickListener(DisplayRangeSelector);
			}
			return _privateBackingFieldForProperty_DispatcherTimerTickListener;
		}
		set
		{
			if (!EqualityComparer<IWeakEventListener<DispatcherTimer>>.Default.Equals(_privateBackingFieldForProperty_DispatcherTimerTickListener, value))
			{
				_privateBackingFieldForProperty_DispatcherTimerTickListener = value;
			}
		}
	}

	internal double KeyframeSelectorX { get; set; }

	public TimelineViewerRangeSelectorLineInteractor(TimelineViewerRangeSelectorLine target)
	{
		_target = target;
	}

	public void HandleRangeLineMouseEnter(double x)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected Obj, but got Unknown
		if (!_target.SupportsKeyFrames)
		{
			return;
		}
		bool flag = false;
		for (DependencyObject val = (DependencyObject)(object)_target.Grid; val != null; val = VisualTreeHelper.GetParent(val))
		{
			if ((object)val == Application.Current.RootVisual)
			{
				flag = true;
			}
		}
		if (flag)
		{
			KeyframeSelectorX = x;
			if (_keyframeSelectorDelay == null)
			{
				_keyframeSelectorDelay = new DispatcherTimer();
				_keyframeSelectorDelay.Interval = TimeSpan.FromMilliseconds(250.0);
				DispatcherTimerTickListener.Add(_keyframeSelectorDelay);
				_keyframeSelectorDelay.Start();
			}
		}
	}

	public void HandleRangeLineMouseMove(double x)
	{
		KeyframeSelectorX = x;
	}

	public void HandleRangeLineMouseLeave()
	{
		if (_target.SupportsKeyFrames && _keyframeSelectorDelay != null)
		{
			_keyframeSelectorDelay.Stop();
			DispatcherTimerTickListener.Remove(_keyframeSelectorDelay);
			_keyframeSelectorDelay = null;
		}
	}

	public void HandleKeyframeSelectorMouseLeave()
	{
		((UIElement)_target.KeyFrameSelector).Opacity = 0.0;
	}

	public void HandleKeyframeSelectorClick()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		TimelineViewerRangeLineClickEventArgs e = new TimelineViewerRangeLineClickEventArgs();
		Thickness margin = ((FrameworkElement)_target.KeyFrameSelector).Margin;
		e.Range = margin.Left + ((FrameworkElement)_target.KeyFrameSelector).ActualWidth / 2.0;
		_target.RaiseRangeLineClick(e);
	}

	private void DisplayRangeSelector(object sender, EventArgs e)
	{
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		if (_keyframeSelectorDelay != null)
		{
			_keyframeSelectorDelay.Stop();
			_keyframeSelectorDelay = null;
			if (_target.KeyFrameSelector != null)
			{
				((UIElement)_target.KeyFrameSelector).Opacity = 1.0;
				double keyframeSelectorX = KeyframeSelectorX;
				double actualWidth = ((FrameworkElement)_target.KeyFrameSelector).ActualWidth;
				double actualHeight = ((FrameworkElement)_target.KeyFrameSelector).ActualHeight;
				double actualHeight2 = ((FrameworkElement)_target.Grid).ActualHeight;
				((FrameworkElement)_target.KeyFrameSelector).Margin = new Thickness(keyframeSelectorX - actualWidth / 2.0, actualHeight2 / 2.0 - actualHeight / 2.0, 0.0, 0.0);
			}
		}
	}
}
