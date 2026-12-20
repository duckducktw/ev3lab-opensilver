using System.Windows;
using NationalInstruments.ShellControls.Ribbon;

namespace NationalInstruments.LabVIEW.VI.Design;

public class ApplyTemplateCommand : RibbonCommand
{
	public FrameworkElement Template { get; set; }
}
