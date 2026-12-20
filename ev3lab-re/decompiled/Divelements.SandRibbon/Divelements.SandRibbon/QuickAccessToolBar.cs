using System.Windows;
using System.Windows.Controls;

namespace Divelements.SandRibbon;

[TemplateVisualState(GroupName = "HostingState", Name = "HostedBelowRibbon")]
[TemplateVisualState(GroupName = "HostingState", Name = "NotHosted")]
[TemplateVisualState(GroupName = "HostingState", Name = "HostedAboveRibbon")]
public class QuickAccessToolBar : ToolBar
{
	private x099d1809deb6baa2 x9f2080dc51677cea;

	internal x099d1809deb6baa2 x7cd007bb61746e99
	{
		get
		{
			return x9f2080dc51677cea;
		}
		set
		{
			x9f2080dc51677cea = value;
			x7b249435db43f520();
		}
	}

	public QuickAccessToolBar()
	{
		base.DefaultStyleKey = typeof(QuickAccessToolBar);
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		x7b249435db43f520();
	}

	private void x7b249435db43f520()
	{
		if (x9f2080dc51677cea == x099d1809deb6baa2.x9808a65cafb7d5bc)
		{
			VisualStateManager.GoToState((Control)(object)this, "HostedAboveRibbon", false);
		}
		else if (x9f2080dc51677cea == x099d1809deb6baa2.xa02bed3177fe4bf5)
		{
			VisualStateManager.GoToState((Control)(object)this, "HostedBelowRibbon", false);
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "NotHosted", false);
		}
	}
}
