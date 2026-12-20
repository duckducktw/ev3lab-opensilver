using System.ComponentModel;
using System.Windows.Controls;

namespace NationalInstruments.Controls;

[DefaultProperty("Value")]
public class SliderSwitchHorizontal : BooleanContentButton
{
	public SliderSwitchHorizontal()
	{
		base.DefaultStyleKey = typeof(SliderSwitchHorizontal);
	}
}
