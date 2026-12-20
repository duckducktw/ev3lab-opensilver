using System.Diagnostics.CodeAnalysis;
using System.Windows.Controls;

namespace NationalInstruments.Controls;

[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "LED", Justification = "LED is correct case")]
public class SquareLED : BooleanContentButton
{
	public SquareLED()
	{
		base.DefaultStyleKey = typeof(SquareLED);
	}
}
