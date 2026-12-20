using System;
using System.Windows;
using System.Windows.Input;

namespace NationalInstruments.Controls;

public class TimelineThumbClickEventArgs : EventArgs
{
	public UIElement Thumb { get; set; }

	public int KeyFrameIndex { get; set; }

	public double CurrentTime { get; set; }

	public MouseButtonEventArgs OriginalEventArgs { get; set; }
}
