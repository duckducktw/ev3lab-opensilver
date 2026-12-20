using System;

namespace NationalInstruments.GuidedHelpFramework.Interfaces;

public class SimpleDataChangedEventArgs : EventArgs
{
	public AbstractSimpleData SimpleData { get; set; }

	public SimpleDataChangedEventArgs(AbstractSimpleData simpleData)
	{
		SimpleData = simpleData;
	}
}
