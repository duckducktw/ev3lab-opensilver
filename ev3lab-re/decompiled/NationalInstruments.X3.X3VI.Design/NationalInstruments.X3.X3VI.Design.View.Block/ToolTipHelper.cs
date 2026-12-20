using System.Linq;
using System.Windows;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.DataLogExperiment.Views.Design;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public class ToolTipHelper
{
	public static void ResetToolTip(DependencyObject control)
	{
		DocumentEditSite editSite = DocumentEditSite.GetEditSite(control);
		DesignerEditControl designerEditControl = null;
		if (editSite.EditControl is X3VIDiagramControl)
		{
			designerEditControl = editSite.EditControl.Designer;
		}
		else if (editSite.EditControl is DataLogExperimentDocumentEditControl)
		{
			X3StudioWindow x3StudioWindow = (X3StudioWindow)(object)editSite.UserInterface.ActiveRootVisual;
			designerEditControl = x3StudioWindow.GraphProgrammingWindow.Designer;
		}
		if (designerEditControl != null && designerEditControl.ActiveTool is AutoTool { Tools: var tools })
		{
			((ToolTipTool)tools.Where((IDesignerTool t) => t is ToolTipTool).FirstOrDefault())?.ShowToolTipfor(null);
		}
	}
}
