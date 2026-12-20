using System.Windows;
using System.Windows.Controls;

namespace Divelements.SandDock.Primitives;

[TemplateVisualState(GroupName = "TabAppearance", Name = "DockTop")]
[TemplateVisualState(GroupName = "TabAppearance", Name = "DockBottom")]
[TemplateVisualState(GroupName = "TabAppearance", Name = "DockLeft")]
[TemplateVisualState(GroupName = "TabAppearance", Name = "DockRight")]
public class ToolWindowTab : WindowTab
{
	static ToolWindowTab()
	{
	}

	public ToolWindowTab(ToolWindow window)
		: base(window)
	{
		base.DefaultStyleKey = typeof(ToolWindowTab);
	}

	protected internal override void SetLocationVisualState()
	{
		if (((FrameworkElement)this).Parent is xa16ba37904519aba)
		{
			switch (((xa16ba37904519aba)(object)((FrameworkElement)this).Parent).x0c6349882676bcd6)
			{
			case DockSide.Right:
				VisualStateManager.GoToState((Control)(object)this, "DockLeft", false);
				((FrameworkElement)this).HorizontalAlignment = (HorizontalAlignment)2;
				((FrameworkElement)this).VerticalAlignment = (VerticalAlignment)3;
				break;
			case DockSide.Left:
				VisualStateManager.GoToState((Control)(object)this, "DockRight", false);
				((FrameworkElement)this).HorizontalAlignment = (HorizontalAlignment)0;
				((FrameworkElement)this).VerticalAlignment = (VerticalAlignment)3;
				break;
			case DockSide.Top:
				VisualStateManager.GoToState((Control)(object)this, "DockBottom", false);
				((FrameworkElement)this).HorizontalAlignment = (HorizontalAlignment)3;
				((FrameworkElement)this).VerticalAlignment = (VerticalAlignment)0;
				break;
			case DockSide.Bottom:
				VisualStateManager.GoToState((Control)(object)this, "DockTop", false);
				((FrameworkElement)this).HorizontalAlignment = (HorizontalAlignment)3;
				((FrameworkElement)this).VerticalAlignment = (VerticalAlignment)2;
				break;
			}
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "DockBottom", false);
			((FrameworkElement)this).HorizontalAlignment = (HorizontalAlignment)3;
			((FrameworkElement)this).VerticalAlignment = (VerticalAlignment)0;
		}
	}
}
