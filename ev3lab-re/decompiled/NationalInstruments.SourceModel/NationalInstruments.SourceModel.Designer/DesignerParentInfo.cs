using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Designer;

public class DesignerParentInfo
{
	public IDesignerParent Interface { get; internal set; }

	public FrameworkElement Visual { get; internal set; }

	public Element Model { get; internal set; }

	public DesignerParentInfo(FrameworkElement visual)
	{
		Visual = visual;
		Model = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)visual);
		Interface = DesignerNodeHelpers.GetNonInheritedDesignerParent((DependencyObject)(object)visual);
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public DesignerParentInfo(IDesignerParent parent, DesignerEditControl editControl)
	{
		if (parent is Element)
		{
			Model = parent as Element;
			Visual = editControl.TryGetVisualForModel(Model);
		}
		else if (parent is FrameworkElement)
		{
			Visual = (FrameworkElement)((parent is FrameworkElement) ? parent : null);
			Model = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)Visual);
		}
		Interface = parent;
	}
}
