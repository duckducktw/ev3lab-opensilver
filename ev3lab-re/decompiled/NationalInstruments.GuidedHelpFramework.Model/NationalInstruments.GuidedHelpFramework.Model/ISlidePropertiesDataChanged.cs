using System;

namespace NationalInstruments.GuidedHelpFramework.Model;

public interface ISlidePropertiesDataChanged
{
	event EventHandler<SlidePropertiesDataChangedEventArgs> SlidePropertiesDataChanged;
}
