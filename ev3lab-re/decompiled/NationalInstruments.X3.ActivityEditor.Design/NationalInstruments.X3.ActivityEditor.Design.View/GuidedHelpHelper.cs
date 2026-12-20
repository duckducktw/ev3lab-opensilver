using System.Windows;
using NationalInstruments.GuidedHelpFramework.ViewModel;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.X3.ActivityEditor.Design.View;

public static class GuidedHelpHelper
{
	public static GuidedHelpViewModel GetGuidedHelpViewModel(IDocumentManager documentManager)
	{
		if (documentManager != null && documentManager.OpenDocuments != null)
		{
			foreach (Document openDocument in documentManager.OpenDocuments)
			{
				if (openDocument is ActivityDocument)
				{
					return GetGuidedHelpViewModel((ActivityDocument)openDocument);
				}
			}
		}
		return null;
	}

	public static GuidedHelpViewModel GetGuidedHelpViewModel(ActivityDocument activityDocument)
	{
		foreach (DocumentEditControl editor in activityDocument.Editors)
		{
			if (editor is ActivityDocumentEditControl)
			{
				return (GuidedHelpViewModel)((FrameworkElement)(ActivityDocumentEditControl)editor).DataContext;
			}
		}
		return null;
	}
}
