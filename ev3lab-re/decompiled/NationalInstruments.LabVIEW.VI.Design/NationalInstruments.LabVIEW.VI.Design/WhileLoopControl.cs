using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Documents;
using NationalInstruments.Core;
using NationalInstruments.LabVIEW.VI.Designer;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.ViewModel;
using NationalInstruments.SourceModel.Design;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.Design;

public class WhileLoopControl : DiagramControl
{
	public WhileLoopEditor Editor => (WhileLoopEditor)ViewModel;

	public WhileLoopControl()
	{
		ViewSizeMode = ViewSizeMode.ModelControlsSize;
	}

	protected override IElementViewModel CreateViewModel(DesignerEditControl editControl, Element element)
	{
		return new WhileLoopEditor((WhileLoop)element);
	}

	public override Collection<Adorner> GetHardSelectAdorners()
	{
		FloatingToolBar floatingToolBar = new FloatingToolBar();
		WhileLoopAdorner toolBar = new WhileLoopAdorner(this, Editor);
		floatingToolBar.ToolBar = (UIElement)(object)toolBar;
		ControlAdorner item = new ControlAdorner((UIElement)(object)this, (FrameworkElement)(object)floatingToolBar, Placement.NearMouse);
		Collection<Adorner> collection = new Collection<Adorner>();
		collection.Add(item);
		return collection;
	}

	public override Collection<Adorner> GetSoftSelectAdorners()
	{
		ResizeAdorner item = new ResizeAdorner((UIElement)(object)this, softSelect: true, ResizeDirection.All);
		Collection<Adorner> collection = new Collection<Adorner>();
		collection.Add(item);
		return collection;
	}
}
