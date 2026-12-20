using System.Windows;
using System.Windows.Controls;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Designer;

namespace NationalInstruments.LabVIEW.VI.Design;

public class WireRibbonTab : RibbonTab
{
	public WireRibbonTab()
	{
		Header = "Configuration";
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Add((object)new CreateFromTerminalRibbonGroup());
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Add((object)new WireContextualRibbonGroup());
	}
}
