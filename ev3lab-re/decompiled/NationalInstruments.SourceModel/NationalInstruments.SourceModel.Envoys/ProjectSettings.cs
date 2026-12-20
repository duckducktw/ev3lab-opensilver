using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel.Envoys;

public class ProjectSettings : Envoy
{
	public override Definition Definition => null;

	public ProjectSettings()
	{
		DocumentTypeIdentifier = "ProjectSettings";
		Name = new QualifiedName("ZProjectSettings");
	}
}
