using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class LoopBuiltIn : StructureBuiltIn
{
	public Loop Loop => (Loop)Parent.Parent;
}
