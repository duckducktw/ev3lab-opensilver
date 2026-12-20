using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

internal class RowDefinitionEditorImpl : IGridDefinitionEditorImpl
{
	private const string RowThumbStyleName = "RowThumbStyle";

	private const string TempRowThumbStyleName = "TempRowThumbStyle";

	private const string ColumnThumbStyleName = "ColumnThumbStyle";

	private const string TempColumnThumbStyleName = "TempColumnThumbStyle";

	private GridDefinitionCollectionEditor _editor;

	private static readonly PropertyIdentifier _rowDefinitionsIdentifier = new PropertyIdentifier("RowDefinitions");

	private static readonly PropertyIdentifier _rowHeightIdentifier = new PropertyIdentifier("Height");

	private static readonly PropertyIdentifier _minHeightIdentifier = new PropertyIdentifier("MinHeight");

	private static readonly PropertyIdentifier _maxHeightIdentifier = new PropertyIdentifier("MaxHeight");

	private Grid AdornedGrid => _editor.AdornedGrid;

	public RowDefinitionEditorImpl(GridDefinitionCollectionEditor editor)
	{
		_editor = editor;
	}

	public double GetUIElementExtent(FrameworkElement element)
	{
		return element.ActualHeight;
	}

	public void SetSplitterPosition(UIElement splitter, double position)
	{
		CenteringCanvas.SetVertical((DependencyObject)(object)splitter, position);
	}

	public double GetSplitterPosition(UIElement splitter)
	{
		return CenteringCanvas.GetVertical((DependencyObject)(object)splitter);
	}

	public double PointToOffset(Point pt)
	{
		return pt.Y;
	}

	public double GetDragCompletedOffset(DragCompletedEventArgs e)
	{
		return e.VerticalChange;
	}

	public double GetDragDeltaOffset(DragDeltaEventArgs e)
	{
		return e.VerticalChange;
	}

	public Style GetThumbStyle()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		return (Style)((FrameworkElement)_editor).Resources[(object)"RowThumbStyle"];
	}

	public Style GetTempThumbStyle()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		return (Style)((FrameworkElement)_editor).Resources[(object)"TempRowThumbStyle"];
	}

	public void InitSpecsFromSource(List<DefinitionSpec> specs)
	{
		specs.AddRange(((IEnumerable<RowDefinition>)AdornedGrid.RowDefinitions).Select((RowDefinition rd) => new DefinitionSpec(rd)));
	}

	public void InitExtentCache(List<double> extents)
	{
		double num = 0.0;
		for (int i = 0; i < ((PresentationFrameworkCollection<RowDefinition>)(object)AdornedGrid.RowDefinitions).Count - 1; i++)
		{
			RowDefinition val = ((PresentationFrameworkCollection<RowDefinition>)(object)AdornedGrid.RowDefinitions)[i];
			extents.Add(val.ActualHeight);
			num += val.ActualHeight;
		}
		extents.Add(((FrameworkElement)AdornedGrid).ActualHeight - num);
	}

	public void InitOffsetCache(List<double> offsets)
	{
		double num = 0.0;
		foreach (RowDefinition item in (PresentationFrameworkCollection<RowDefinition>)(object)_editor.AdornedGrid.RowDefinitions)
		{
			offsets.Add(num);
			num += item.ActualHeight;
		}
	}

	public Type GetDefinitionType()
	{
		return typeof(RowDefinition);
	}

	public PropertyIdentifier GetExtentIdentifier()
	{
		return _rowHeightIdentifier;
	}

	public PropertyIdentifier GetMinExtentIdentifier()
	{
		return _minHeightIdentifier;
	}

	public PropertyIdentifier GetMaxExtentIdentifier()
	{
		return _maxHeightIdentifier;
	}

	public PropertyIdentifier GetDefinitionIdentifier()
	{
		return _rowDefinitionsIdentifier;
	}
}
