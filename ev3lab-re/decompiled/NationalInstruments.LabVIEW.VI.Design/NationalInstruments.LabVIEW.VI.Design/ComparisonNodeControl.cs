using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using NationalInstruments.Core;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class ComparisonNodeControl : Control, ISelectableItem
{

	public ComparisonNode Model => ((FrameworkElement)this).DataContext as ComparisonNode;

	public bool ShowStandardSelectionAdorner => true;

	public ComparisonNodeControl()
	{
		InitializeComponent();
		((FrameworkElement)this).Width = 28.0;
		((FrameworkElement)this).Height = 28.0;
	}

	public void Deselect()
	{
	}

	public Collection<Adorner> GetHardSelectAdorners()
	{
		ComparisonModeAdorner toolBar = new ComparisonModeAdorner(Model);
		FloatingToolBar floatingToolBar = new FloatingToolBar();
		floatingToolBar.ToolBar = (UIElement)(object)toolBar;
		ControlAdorner item = new ControlAdorner((UIElement)(object)this, (FrameworkElement)(object)floatingToolBar, Placement.BelowCenter);
		Collection<Adorner> collection = new Collection<Adorner>();
		collection.Add(item);
		return collection;
	}

	public Collection<Adorner> GetSoftSelectAdorners()
	{
		return null;
	}

	public FrameworkElement GetSelectionVisual()
	{
		return null;
	}

	public void Select(bool hardSelect, FrameworkElement source, ElementSelection elementSelection)
	{
	}

}
