namespace NationalInstruments.SourceModel.Naming;

public interface IQualifiedObject
{
	QualifiedName Name { get; set; }

	IQualifiedScope ParentScope { get; }
}
