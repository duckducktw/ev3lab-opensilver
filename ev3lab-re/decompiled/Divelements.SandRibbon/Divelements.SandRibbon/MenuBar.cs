using System.Windows;
using System.Windows.Controls;

namespace Divelements.SandRibbon;

public class MenuBar : ToolBar
{
	internal override bool xf1462e76cf3f2e46 => false;

	public MenuBar()
	{
		base.DefaultStyleKey = typeof(MenuBar);
		ToolBarTray.SetLine(this, 0);
	}

	protected override void PrepareContainerForItemOverride(DependencyObject element, object item)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		base.PrepareContainerForItemOverride(element, item);
		if (element is Button button)
		{
			((Control)button).Padding = new Thickness(8.0, 3.0, 8.0, 2.0);
			button.ShowDropDown = false;
		}
	}
}
