using System;

namespace NationalInstruments.Controls;

public class TimelineRangeChangedEventArgs : EventArgs
{
	public int TimelineIndex { get; set; }

	public TimelineData OldRange { get; set; }

	public TimelineData NewRange { get; set; }
}
