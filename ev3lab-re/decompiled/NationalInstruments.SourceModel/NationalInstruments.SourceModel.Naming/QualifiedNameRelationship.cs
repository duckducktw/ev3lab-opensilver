namespace NationalInstruments.SourceModel.Naming;

public class QualifiedNameRelationship
{
	public QualifiedName Source { get; private set; }

	public QualifiedName Target { get; private set; }

	public QualifiedNameRelationship(QualifiedName source, QualifiedName target)
	{
		Source = source;
		Target = target;
	}
}
