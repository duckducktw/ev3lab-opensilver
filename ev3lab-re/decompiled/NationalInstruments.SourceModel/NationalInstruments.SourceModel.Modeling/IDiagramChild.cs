namespace NationalInstruments.SourceModel.Modeling;

public interface IDiagramChild : IDiagramDescendant
{
	Diagram Diagram { get; }
}
