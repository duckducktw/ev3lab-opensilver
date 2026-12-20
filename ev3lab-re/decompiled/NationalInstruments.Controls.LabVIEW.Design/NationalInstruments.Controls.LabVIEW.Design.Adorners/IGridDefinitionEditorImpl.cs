using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls.Primitives;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

internal interface IGridDefinitionEditorImpl
{
	double GetUIElementExtent(FrameworkElement element);

	void SetSplitterPosition(UIElement splitter, double position);

	double GetSplitterPosition(UIElement splitter);

	double PointToOffset(Point pt);

	double GetDragCompletedOffset(DragCompletedEventArgs e);

	double GetDragDeltaOffset(DragDeltaEventArgs e);

	Style GetThumbStyle();

	Style GetTempThumbStyle();

	void InitSpecsFromSource(List<DefinitionSpec> specs);

	void InitExtentCache(List<double> extents);

	void InitOffsetCache(List<double> offsets);

	PropertyIdentifier GetExtentIdentifier();

	PropertyIdentifier GetMinExtentIdentifier();

	PropertyIdentifier GetMaxExtentIdentifier();

	PropertyIdentifier GetDefinitionIdentifier();

	Type GetDefinitionType();
}
