using System.Windows;
using NationalInstruments.LabVIEW.VI.SourceModel;

namespace NationalInstruments.LabVIEW.VI.Design;

public static class IconExtensions
{
	public static FrameworkElement GetDisplayPanel(this NationalInstruments.LabVIEW.VI.SourceModel.Icon icon)
	{
		object obj = new IconXamlToFrameworkElementConverter().Convert(icon.RuntimeXaml, null, null, null);
		return (FrameworkElement)((obj is FrameworkElement) ? obj : null);
	}
}
