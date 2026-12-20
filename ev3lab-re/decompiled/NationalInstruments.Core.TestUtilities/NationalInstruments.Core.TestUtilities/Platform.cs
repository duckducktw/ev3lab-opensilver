using System;

namespace NationalInstruments.Core.TestUtilities;

[Flags]
public enum Platform
{
	None = 0,
	WPF = 1,
	Silverlight = 2,
	SilverlightOutOfBrowser = 4,
	All = WPF | Silverlight | SilverlightOutOfBrowser
}
