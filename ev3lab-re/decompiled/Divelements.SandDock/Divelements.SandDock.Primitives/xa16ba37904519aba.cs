using System.Windows;
using System.Windows.Controls;

namespace Divelements.SandDock.Primitives;

internal class xa16ba37904519aba : StackPanel
{
	private DockSide xc67c8a7775a13b36;

	public DockSide x0c6349882676bcd6 => xc67c8a7775a13b36;

	internal xa16ba37904519aba(DockSide dock)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		xc67c8a7775a13b36 = dock;
		switch (dock)
		{
		case DockSide.Right:
			((FrameworkElement)this).Margin = new Thickness(2.0, 5.0, 0.0, 5.0);
			break;
		case DockSide.Left:
			((FrameworkElement)this).Margin = new Thickness(0.0, 5.0, 2.0, 5.0);
			break;
		case DockSide.Top:
			((StackPanel)this).Orientation = (Orientation)1;
			((FrameworkElement)this).Margin = new Thickness(5.0, 0.0, 5.0, 2.0);
			break;
		case DockSide.Bottom:
			((StackPanel)this).Orientation = (Orientation)1;
			((FrameworkElement)this).Margin = new Thickness(5.0, 2.0, 5.0, 0.0);
			break;
		}
	}
}
