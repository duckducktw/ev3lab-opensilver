using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.Envoys;

namespace NationalInstruments.ExternalFileSupport;

[BindsToModelDefinitionType("NationalInstruments.ExternalFileSupport.Modeling.ExternalFileType")]
[ExportProjectServiceFactory("NationalInstruments.ProjectExplorer.IProjectItemInfo")]
public class ExternalFileProjectServiceInitialization : ProjectServiceInitialization<ExternalFileProjectService>
{
	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	protected override bool VerifyBinding(Envoy projectItem)
	{
		return base.VerifyBinding(projectItem);
	}
}
