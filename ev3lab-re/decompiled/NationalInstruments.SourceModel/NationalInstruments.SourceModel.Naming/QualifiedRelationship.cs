namespace NationalInstruments.SourceModel.Naming;

public class QualifiedRelationship
{
	public IQualifiedDependency Source { get; private set; }

	public IQualifiedObject Target { get; private set; }

	public QualifiedRelationship(IQualifiedDependency source, IQualifiedObject target)
	{
		Source = source;
		Target = target;
	}
}
