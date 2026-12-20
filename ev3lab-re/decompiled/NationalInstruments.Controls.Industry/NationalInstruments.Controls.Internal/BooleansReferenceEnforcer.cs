using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.Controls.Internal;

internal class BooleansReferenceEnforcer
{
	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "Required for Visual Studio to include a reference to the Controls.Booleans assembly")]
	private static readonly Type _anyBooleanType = typeof(RoundLED);
}
