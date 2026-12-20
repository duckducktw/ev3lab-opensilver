using System.Collections.Generic;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.LabVIEW.Design;

public interface ICreateControls
{
	IEnumerable<PaletteElementLeaf> GetControlsForType(IDataType type, bool indicator);

	IEnumerable<PaletteElementLeaf> GetControlsForTerminal(Terminal terminal, bool indicator);

	XamlElement CreateXamlElement(PaletteElementLeaf element, IDataType type, bool indicator, Element mergeLocation);
}
