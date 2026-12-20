using System.Collections.Generic;
using System.Windows;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Designer;

public interface IWiringAdornerProvider
{
	IEnumerable<ControlAdorner> CreateWireAdorners(FrameworkElement child, WireableTerminal terminal);
}
