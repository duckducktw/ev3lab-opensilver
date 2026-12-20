using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.Web.NiDotComServices;
using NationalInstruments.Web.StorageServices;

namespace NationalInstruments.Web.Projects;

[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Ni", Justification = "TODO")]
public class NiWebStorageManager : StorageServiceStorageManager
{
	public const string ZipName = "Project.zip";

	[Import(AllowDefault = true)]
	public ServiceState SessionState { get; set; }

	protected override int MaxPathLength => 255;

	public override string SingleFileZipFilename => "Project.zip";

	public override ProjectServicesClient CreateProjectServicesClient()
	{
		return ProjectServicesClient.Create(ClientArgs.CreateWeb(SessionState));
	}

	protected override string GetProjectFilename(ProjectMetadata project)
	{
		return SingleFileZipFilename;
	}
}
