using System;

namespace NationalInstruments.GuidedHelpFramework.Model;

public class SlidePropertiesDataChangedEventArgs : EventArgs
{
	public SlideProperties SlideProperties { get; set; }

	public SlidePropertiesDataChangedEventArgs(SlideProperties slidePropertiesData)
	{
		SlideProperties = slidePropertiesData;
	}
}
