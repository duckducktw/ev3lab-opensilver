using System;
using System.Windows;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Design;

public class CaseTunnelControl : BorderNodeControl, ISearchablePresentation
{
	public CaseTunnel Model => DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)this) as CaseTunnel;

	public bool EditsModelElement(Element modelElement)
	{
		return Model.IsAncestorOf(modelElement);
	}

	public void FindFrameworkElementForModelElement(Element modelElement, bool select, bool clearSelectionFirst, bool highlight, Action<FrameworkElement> findComplete)
	{
		DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)this);
		if (modelElement is BorderNodeTerminal borderNodeTerminal)
		{
			Model.CaseStructure.SelectedCase = borderNodeTerminal.Diagram as CaseDiagram;
			((UIElement)this).UpdateLayout();
		}
		findComplete?.Invoke(designer.TryGetVisualForModel(modelElement));
	}

	protected override BorderNodeViewModel CreateViewModel(Element element)
	{
		return new CaseTunnelViewModel((CaseTunnel)element);
	}
}
