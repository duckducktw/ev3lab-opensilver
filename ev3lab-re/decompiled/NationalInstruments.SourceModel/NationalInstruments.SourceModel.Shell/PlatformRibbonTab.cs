using System.Diagnostics.CodeAnalysis;
using Divelements.SandRibbon;
using NationalInstruments.ShellControls.Ribbon;

namespace NationalInstruments.SourceModel.Shell;

public static class PlatformRibbonTab
{
	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "TODO - I don't know why this has to be this way")]
	public static void SwitchToContext(this RibbonContextualTabGroup context, NationalInstruments.ShellControls.Ribbon.RibbonTab tab)
	{
		context.Activate(EditingContextActivateMode.ShowTabsAndSelect);
		if (!context.Ribbon.IsMinimized)
		{
			context.Ribbon.SelectedTab = tab;
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "Common class for WPF / SL")]
	public static void ActivateContext(this RibbonContextualTabGroup context, bool activate, bool switchTo)
	{
		if (activate)
		{
			if (switchTo)
			{
				context.Activate(EditingContextActivateMode.ShowTabsAndSelect);
			}
			else
			{
				context.Activate(EditingContextActivateMode.ShowTabs);
			}
		}
		else
		{
			context.Deactivate();
		}
	}
}
