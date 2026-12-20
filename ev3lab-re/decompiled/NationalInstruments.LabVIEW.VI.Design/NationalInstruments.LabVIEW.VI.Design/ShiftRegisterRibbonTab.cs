using System.Windows;
using System.Windows.Controls;
using NationalInstruments.ShellControls.Ribbon;

namespace NationalInstruments.LabVIEW.VI.Design;

public class ShiftRegisterRibbonTab : RibbonTab
{
	public ShiftRegisterRibbonTab()
	{
		Header = "Configuration";
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Add((object)new CreateFromTerminalRibbonGroup());
		RibbonGroup ribbonGroup = new RibbonGroup
		{
			Header = "Replace"
		};
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)ribbonGroup).Items).Add((object)RibbonButton.Create(RibbonItemSize.Large, VIDiagramNodeCommands.ShiftRegisterConvertToTunnelsCommand));
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)this).Items).Add((object)ribbonGroup);
	}
}
