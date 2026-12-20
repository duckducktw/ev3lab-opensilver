using System;
using System.Windows;
using System.Windows.Input;

namespace NationalInstruments.Controls;

public class TimelineDataSelectedEventArgs : EventArgs
{
	public UIElement Thumb { get; set; }

	public int TimelineIndex { get; set; }

	public object TimelineData { get; set; }

	public int KeyFrameIndex { get; set; }

	public MouseButtonEventArgs OriginalEventArgs { get; set; }
}
