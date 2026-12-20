using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Runtime.PBrick;

public enum MemoryCommand
{
	Delete,
	Create8,
	Create16,
	Create32,
	CreateF,
	Resize,
	Fill,
	Copy,
	LoadImage,
	SaveImage,
	LoadPicture,
	GetPool,
	Close,
	GetProjects,
	GetProjectIcon,
	GetProjectName,
	GetProjectFileNames,
	GetProjectFileName,
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Proejct", Justification = "TODO")]
	GetProejctImage,
	GetApps,
	GetAppIcon,
	GetAppName,
	GetAppImage,
	GetTools,
	GetToolsIcon,
	GetToolName,
	GetToolImage
}
