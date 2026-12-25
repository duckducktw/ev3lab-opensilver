using System;

namespace NationalInstruments.X3.Plugins;

[Flags]
public enum PropertyGetOptions
{
	None = 0,
	ThrowIfNotSet = 1
}
