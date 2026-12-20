using System.Collections.Generic;
using System.Windows;
using System.Windows.Automation.Peers;

namespace Divelements.SandDock.Automation;

internal class x872a5ef27cd5056d : FrameworkElementAutomationPeer
{
	private DockSite x7f72cb59f44fe44c;

	internal x872a5ef27cd5056d(DockSite dockSite)
		: base((FrameworkElement)(object)dockSite)
	{
		x7f72cb59f44fe44c = dockSite;
	}

	protected override string GetClassNameCore()
	{
		return "DockSite";
	}

	protected override AutomationControlType GetAutomationControlTypeCore()
	{
		return (AutomationControlType)26;
	}

	protected override List<AutomationPeer> GetChildrenCore()
	{
		List<AutomationPeer> list = new List<AutomationPeer>();
		foreach (ToolWindow allWindow in x7f72cb59f44fe44c.GetAllWindows())
		{
			AutomationPeer val = FrameworkElementAutomationPeer.FromElement((UIElement)(object)allWindow);
			if (val == null)
			{
				val = FrameworkElementAutomationPeer.CreatePeerForElement((UIElement)(object)allWindow);
			}
			list.Add(val);
		}
		return list;
	}

	protected override void SetFocusCore()
	{
		x7f72cb59f44fe44c.xe2e4b22571e0e95b();
	}
}
