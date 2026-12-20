using System.Linq;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.ProjectExplorer;

public static class ProjectItemExtensionHelpers
{
	public static string GetFileExtensionForItem(this Envoy item)
	{
		IDocumentManager exportedValue = item.Host.CompositionContainer.GetExportedValue<IDocumentManager>();
		IDocumentTypeInfo documentTypeInfo = exportedValue.GetDocumentTypeInfo(item.DocumentTypeIdentifier);
		if (documentTypeInfo != null)
		{
			if (!documentTypeInfo.DynamicFileTypeSupport)
			{
				return documentTypeInfo.FileExtension;
			}
			IProjectItemInfo projectItemInfo = item.QueryService<IProjectItemInfo>().FirstOrDefault();
			if (projectItemInfo != null)
			{
				return projectItemInfo.FullPath.GetFilenameExtension();
			}
		}
		return string.Empty;
	}
}
