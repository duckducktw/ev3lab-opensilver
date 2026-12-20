using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public interface IHaveSequenceTerminalMaster
{
	NodeTerminal MasterSequenceTerminal { get; }
}
