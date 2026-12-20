using System.Windows.Controls;
using System.Windows.Markup;

namespace NationalInstruments.ShellControls.Ribbon;

[ContentProperty("Items")]
public class RibbonDropDownButton : RibbonButton
{
	public ItemCollection Items => ((ItemsControl)Popup).Items;

	public RibbonDropDownButton()
	{
		Popup = new RibbonPopup();
	}
}
