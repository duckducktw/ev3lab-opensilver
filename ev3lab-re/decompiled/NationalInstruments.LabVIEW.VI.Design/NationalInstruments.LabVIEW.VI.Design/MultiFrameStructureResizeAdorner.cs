using System.Windows;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.Design;

public class MultiFrameStructureResizeAdorner<T> : ResizeAdorner where T : FrameworkElement, INestedDiagramFrame
{
	public MultiFrameStructureResizeAdorner(T frame, bool softSelect)
		: base((UIElement)(object)frame, softSelect, ResizeDirection.All, new MultiFrameStructureResizeHelper<T>(frame))
	{
	}
}
