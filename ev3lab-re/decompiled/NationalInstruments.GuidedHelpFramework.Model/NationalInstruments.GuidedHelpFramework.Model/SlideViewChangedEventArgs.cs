using System;

namespace NationalInstruments.GuidedHelpFramework.Model;

public class SlideViewChangedEventArgs : EventArgs
{
	public Slide Slide { get; set; }

	public SlideViewChangedType SlideViewChangedType { get; set; }

	public object Args { get; set; }

	public SlideViewChangedEventArgs(Slide slide, SlideViewChangedType slideViewChangedType, object args)
	{
		Slide = slide;
		SlideViewChangedType = slideViewChangedType;
		Args = args;
	}
}
