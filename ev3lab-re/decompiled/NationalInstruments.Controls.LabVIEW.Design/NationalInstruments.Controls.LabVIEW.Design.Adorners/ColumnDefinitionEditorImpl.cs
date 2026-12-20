using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

internal class ColumnDefinitionEditorImpl : IGridDefinitionEditorImpl
{
	private const string ColumnThumbStyleName = "ColumnThumbStyle";

	private const string TempColumnThumbStyleName = "TempColumnThumbStyle";

	private GridDefinitionCollectionEditor _editor;

	private static readonly PropertyIdentifier _columnDefinitionsIdentifier = new PropertyIdentifier("ColumnDefinitions");

	private static readonly PropertyIdentifier _columnWidthIdentifier = new PropertyIdentifier("Width");

	private static readonly PropertyIdentifier _minWidthIdentifier = new PropertyIdentifier("MinWidth");

	private static readonly PropertyIdentifier _maxWidthIdentifier = new PropertyIdentifier("MaxWidth");

	private Grid AdornedGrid => _editor.AdornedGrid;

	public ColumnDefinitionEditorImpl(GridDefinitionCollectionEditor editor)
	{
		_editor = editor;
	}

	public double GetUIElementExtent(FrameworkElement element)
	{
		return element.ActualWidth;
	}

	public void SetSplitterPosition(UIElement splitter, double position)
	{
		CenteringCanvas.SetHorizontal((DependencyObject)(object)splitter, position);
	}

	public double GetSplitterPosition(UIElement splitter)
	{
		return CenteringCanvas.GetHorizontal((DependencyObject)(object)splitter);
	}

	public double PointToOffset(Point pt)
	{
		return pt.X;
	}

	public double GetDragCompletedOffset(DragCompletedEventArgs e)
	{
		return e.HorizontalChange;
	}

	public double GetDragDeltaOffset(DragDeltaEventArgs e)
	{
		return e.HorizontalChange;
	}

	public Style GetThumbStyle()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		return (Style)((FrameworkElement)_editor).Resources[(object)"ColumnThumbStyle"];
	}

	public Style GetTempThumbStyle()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		return (Style)((FrameworkElement)_editor).Resources[(object)"TempColumnThumbStyle"];
	}

	public void InitSpecsFromSource(List<DefinitionSpec> specs)
	{
		specs.AddRange(((IEnumerable<ColumnDefinition>)AdornedGrid.ColumnDefinitions).Select((ColumnDefinition cd) => new DefinitionSpec(cd)));
	}

	public void InitExtentCache(List<double> extents)
	{
		double num = 0.0;
		for (int i = 0; i < ((PresentationFrameworkCollection<ColumnDefinition>)(object)AdornedGrid.ColumnDefinitions).Count - 1; i++)
		{
			ColumnDefinition val = ((PresentationFrameworkCollection<ColumnDefinition>)(object)AdornedGrid.ColumnDefinitions)[i];
			extents.Add(val.ActualWidth);
			num += val.ActualWidth;
		}
		extents.Add(((FrameworkElement)AdornedGrid).ActualWidth - num);
	}

	public void InitOffsetCache(List<double> offsets)
	{
		double num = 0.0;
		foreach (ColumnDefinition item in (PresentationFrameworkCollection<ColumnDefinition>)(object)_editor.AdornedGrid.ColumnDefinitions)
		{
			offsets.Add(num);
			num += item.ActualWidth;
		}
	}

	public Type GetDefinitionType()
	{
		return typeof(ColumnDefinition);
	}

	public PropertyIdentifier GetExtentIdentifier()
	{
		return _columnWidthIdentifier;
	}

	public PropertyIdentifier GetMinExtentIdentifier()
	{
		return _minWidthIdentifier;
	}

	public PropertyIdentifier GetMaxExtentIdentifier()
	{
		return _maxWidthIdentifier;
	}

	public PropertyIdentifier GetDefinitionIdentifier()
	{
		return _columnDefinitionsIdentifier;
	}
}
