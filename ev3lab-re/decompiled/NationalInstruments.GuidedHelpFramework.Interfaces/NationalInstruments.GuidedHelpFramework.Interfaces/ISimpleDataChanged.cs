using System;

namespace NationalInstruments.GuidedHelpFramework.Interfaces;

public interface ISimpleDataChanged
{
	event EventHandler<SimpleDataChangedEventArgs> SimpleDataChanged;
}
