using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.ViewModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class LoopConditionControl : UserControl, ISelectableItem
{


	public LoopCondition Model => ((FrameworkElement)this).DataContext as LoopCondition;

	public bool ShowStandardSelectionAdorner => true;

	public LoopConditionControl()
	{
		InitializeComponent();
	}

	public void Deselect()
	{
	}

	public void Select(bool hardSelect, FrameworkElement source, ElementSelection elementSelection)
	{
	}

	public FrameworkElement GetSelectionVisual()
	{
		return null;
	}

	public Collection<Adorner> GetHardSelectAdorners()
	{
		Collection<Adorner> collection = new Collection<Adorner>();
		FloatingToolBar floatingToolBar = new FloatingToolBar();
		LoopEditor editor = new LoopEditor(Model.Loop);
		LoopConditionAdorner toolBar = new LoopConditionAdorner(editor);
		floatingToolBar.ToolBar = (UIElement)(object)toolBar;
		ControlAdorner item = new ControlAdorner((UIElement)(object)this, (FrameworkElement)(object)floatingToolBar);
		collection.Add(item);
		return collection;
	}

	public Collection<Adorner> GetSoftSelectAdorners()
	{
		return null;
	}

}
