using System.Windows;
using System.Windows.Controls;

namespace Divelements.SandRibbon;

public class StatusBar : ItemsControl
{
	public StatusBar()
	{
		base.DefaultStyleKey = typeof(StatusBar);
		((FrameworkElement)this).VerticalAlignment = (VerticalAlignment)2;
	}
}
