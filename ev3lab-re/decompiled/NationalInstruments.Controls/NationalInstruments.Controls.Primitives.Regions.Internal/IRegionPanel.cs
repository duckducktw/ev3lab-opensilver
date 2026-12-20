using System.Collections.Generic;
using System.Windows;

namespace NationalInstruments.Controls.Primitives.Regions.Internal;

internal interface IRegionPanel
{
	object DataContext { get; }

	IRegionPanel Parent { get; }

	RegionPanel Panel { get; }

	Size DefaultSize { get; }

	RegionLayout Layout { get; }

	bool IsMeasureValid { get; }

	IRegionLayoutSettingsProvider LayoutSettings { get; }

	IEnumerable<RegionChildLayoutInfo> ChildrenLayoutInfo { get; }

	IEnumerable<RegionLayoutDefinition> LayoutDefinitions { get; }

	void InvalidateMeasure();

	Size MeasureElement(UIElement element);

	void ArrangeElement(UIElement element, RegionGeometry bounds);

	void AddDefinition(RegionLayoutDefinition definition);

	void RemoveDefinition(RegionLayoutDefinition definition);

	void AddChild(int index, RegionChildLayoutInfo info);

	void RemoveChild(int index, RegionChildLayoutInfo info);
}
