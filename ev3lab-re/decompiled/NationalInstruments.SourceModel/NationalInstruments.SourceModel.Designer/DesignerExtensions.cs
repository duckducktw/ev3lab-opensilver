using System.Windows;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.SourceModel.Designer;

public static class DesignerExtensions
{
	public static ICompositionHost GetHost(this DependencyObject obj)
	{
		if (obj != null)
		{
			DesignerEditControl designer = DesignerEditControl.GetDesigner(obj);
			if (designer != null && designer.Host != null)
			{
				return designer.Host;
			}
			if (DocumentEditSite.DoNotUseMe(obj))
			{
				return null;
			}
			DocumentEditSite editSite = DocumentEditSite.GetEditSite(obj);
			if (editSite != null)
			{
				return editSite.Host;
			}
		}
		return null;
	}

	public static IUserInterface GetUserInterface(this DependencyObject obj)
	{
		return obj.GetHost()?.CompositionContainer.GetExportedValue<IUserInterface>();
	}

	public static IDocumentManager GetDocumentManager(this DependencyObject obj)
	{
		return obj.GetHost()?.CompositionContainer.GetExportedValue<IDocumentManager>();
	}
}
