using System;

namespace NationalInstruments.GuidedHelpFramework.Model;

public class SlideModelChangedEventArgs : EventArgs
{
	public Slide Slide { get; set; }

	public SlideModelChangedType SlideModelDataChangedType { get; set; }

	public object Args { get; set; }

	public SlideModelChangedEventArgs(Slide slide, SlideModelChangedType slideModelDataChangedType, object args)
	{
		Slide = slide;
		SlideModelDataChangedType = slideModelDataChangedType;
		Args = args;
	}
}
