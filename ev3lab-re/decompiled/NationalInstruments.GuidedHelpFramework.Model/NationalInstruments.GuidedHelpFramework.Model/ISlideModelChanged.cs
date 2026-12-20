using System;

namespace NationalInstruments.GuidedHelpFramework.Model;

public interface ISlideModelChanged
{
	event EventHandler<SlideModelChangedEventArgs> SlideModelChanged;
}
