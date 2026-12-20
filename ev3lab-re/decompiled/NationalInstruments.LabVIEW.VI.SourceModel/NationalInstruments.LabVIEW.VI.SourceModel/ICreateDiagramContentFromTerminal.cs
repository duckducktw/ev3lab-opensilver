using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public interface ICreateDiagramContentFromTerminal
{
	DataAccessor CreateDataAccessorFromTerminal(WireableTerminal terminal, bool input);
}
