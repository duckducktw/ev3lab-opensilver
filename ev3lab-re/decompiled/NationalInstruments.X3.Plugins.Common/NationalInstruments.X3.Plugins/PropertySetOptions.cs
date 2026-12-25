using System;

namespace NationalInstruments.X3.Plugins;

[Flags]
public enum PropertySetOptions
{
	None = 0,
	Observe = 1,
	AlwaysNotifyOnSet = 2,
	UpdatesCanExecute = 4
}
