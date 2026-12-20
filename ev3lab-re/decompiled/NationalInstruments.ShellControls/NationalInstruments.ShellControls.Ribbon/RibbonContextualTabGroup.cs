using System.Windows;
using System.Windows.Media;
using Divelements.SandRibbon;

namespace NationalInstruments.ShellControls.Ribbon;

public class RibbonContextualTabGroup : EditingContext
{
	public RibbonContextualTabGroup(string name, string title, Color color)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		((FrameworkElement)this).Style = ThemeHelpers.GetThemeStyle(typeof(EditingContext));
		Reference = name;
		Color = color;
		Text = title;
	}
}
