using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Controls;

namespace NationalInstruments.Controls;

[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "LED", Justification = "LED is correct case")]
[DefaultProperty("Value")]
public class RoundLED : BooleanContentButton
{
	public RoundLED()
	{
		base.DefaultStyleKey = typeof(RoundLED);
	}
}
