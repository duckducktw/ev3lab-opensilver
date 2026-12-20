using System.Windows.Controls;

namespace NationalInstruments.Controls;

public class PowerSwitch : BooleanContentButton
{
	public PowerSwitch()
	{
		base.DefaultStyleKey = typeof(PowerSwitch);
	}
}
