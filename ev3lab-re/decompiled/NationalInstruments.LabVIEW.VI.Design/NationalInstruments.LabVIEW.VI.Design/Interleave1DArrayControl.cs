using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Shapes;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class Interleave1DArrayControl : UserControl, ISelectableItem, IResizableItem
{








	public bool ShowStandardSelectionAdorner => true;

	public PlacementResizeImportance PlacementResizeImportance => PlacementResizeImportance.HighImportance;

	public PlacementPosition PlacementPosition => PlacementPosition.BottomRight;

	public ResizeDirection ResizeDirections => ResizeDirection.Vertical;

	public Interleave1DArrayControl()
	{
		InitializeComponent();
	}

	public void Deselect()
	{
	}

	public Collection<Adorner> GetHardSelectAdorners()
	{
		return null;
	}

	public FrameworkElement GetSelectionVisual()
	{
		return null;
	}

	public Collection<Adorner> GetSoftSelectAdorners()
	{
		ResizeAdorner item = new ResizeAdorner((UIElement)(object)this, softSelect: true, ResizeDirection.Vertical);
		Collection<Adorner> collection = new Collection<Adorner>();
		collection.Add(item);
		return collection;
	}

	public void Select(bool hardSelect, FrameworkElement source, ElementSelection elementSelection)
	{
	}

}
