using System;

namespace NationalInstruments.Controls.Internal;

internal interface IFreezable
{
	bool IsFrozen { get; }

	event EventHandler SubpropertyChanged;

	void Freeze();
}
