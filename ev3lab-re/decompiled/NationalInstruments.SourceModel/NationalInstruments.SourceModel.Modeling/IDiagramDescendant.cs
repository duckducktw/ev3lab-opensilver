namespace NationalInstruments.SourceModel.Modeling;

public interface IDiagramDescendant
{
	string Identifier { get; set; }

	string IdentifierFormat { get; }

	Diagram AncestorDiagram { get; }
}
