using System.Collections.Generic;
using System.Windows;
using NationalInstruments.LabVIEW.Editor.Interfaces;

namespace NationalInstruments.LabVIEW.Design;

public interface IStyleRibbonGroup
{
	void UpdateFromElements(IList<FrameworkElement> elements, XamlElementStyleInfo info);
}
