using System;

namespace NationalInstruments.Controls.Internal;

internal sealed class ScopedFlag : ScopedVariable<bool>
{
	public ScopedFlag(string name)
		: base(name, false)
	{
	}

	public IDisposable SetFlag()
	{
		return SetValue(newValue: true);
	}
}
