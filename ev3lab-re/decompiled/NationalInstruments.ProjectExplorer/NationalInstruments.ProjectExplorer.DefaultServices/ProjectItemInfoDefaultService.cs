using System.Windows.Media;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.ProjectExplorer.DefaultServices;

[ExportProjectService("NationalInstruments.ProjectExplorer.IProjectItemInfo")]
[BindsToKeywords("ProjectItemInfoDefaultService")]
public class ProjectItemInfoDefaultService : ProjectService, IProjectItemInfo
{
	public SourceFileReference SourceFileReference => AssociatedItem as SourceFileReference;

	public virtual string FullPath
	{
		get
		{
			if (SourceFileReference != null)
			{
				return SourceFileReference.StoragePath;
			}
			return string.Empty;
		}
	}

	public virtual ImageSource Icon
	{
		get
		{
			if (SourceFileReference != null)
			{
				IDocumentManager exportedValue = SourceFileReference.Host.GetExportedValue<IDocumentManager>();
				return exportedValue.GetIconForSourceFileReference(SourceFileReference, DocumentTypeIconKind.smallIcon);
			}
			return null;
		}
	}

	public virtual string DisplayName => AssociatedItem.Name.Leaf;

	public virtual bool CanHaveChildren => false;

	public virtual bool CanAddChildren => CanHaveChildren;

	public virtual bool Hidden => false;

	public virtual void EditDocument()
	{
		if (SourceFileReference != null)
		{
			SourceFileReference.Edit();
		}
	}

	public virtual bool CanRename()
	{
		return true;
	}

	public virtual void OnRename(string name)
	{
	}

	public virtual void OnExpanded(bool isExpanded)
	{
	}
}
