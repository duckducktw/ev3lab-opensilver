using System.Windows;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Designer;

public static class SelectableExtensions
{
	public static bool IsISelectableChild(this FrameworkElement fe)
	{
		return fe.GetISelectableParentModel() != null;
	}

	public static Element GetISelectableParentModel(this FrameworkElement fe)
	{
		if (!(fe is ISelectableChildItem selectableChildItem))
		{
			return null;
		}
		return selectableChildItem.SelectableParentElement;
	}

	public static FrameworkElement GetISelectableParentVisual(this FrameworkElement fe)
	{
		Element iSelectableParentModel = fe.GetISelectableParentModel();
		if (iSelectableParentModel != null)
		{
			return DesignerEditControl.GetActiveDesigner((DependencyObject)(object)fe)?.TryGetVisualForModel(iSelectableParentModel);
		}
		return null;
	}
}
