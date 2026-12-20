using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

[ExportXamlElement("System.Windows.Controls.Grid")]
public class GridModelElement : PanelModelElement
{
	private static readonly PropertyIdentifier _marginIdentifier = new PropertyIdentifier("Margin");

	private static readonly PropertyIdentifier _gridRowIdentifier = new PropertyIdentifier("Row", typeof(Grid));

	private static readonly PropertyIdentifier _gridColumnIdentifier = new PropertyIdentifier("Column", typeof(Grid));

	private static readonly PropertyIdentifier _gridRowSpanIdentifier = new PropertyIdentifier("RowSpan", typeof(Grid));

	private static readonly PropertyIdentifier _gridColumnSpanIdentifier = new PropertyIdentifier("ColumnSpan", typeof(Grid));

	private static readonly PropertyIdentifier _columnDefinitionsIdentifier = new PropertyIdentifier("ColumnDefinitions");

	private static readonly PropertyIdentifier _rowDefinitionsIdentifier = new PropertyIdentifier("RowDefinitions");

	private static readonly PropertyIdentifier _horizontalAlignmentIdentifier = new PropertyIdentifier("HorizontalAlignment");

	private static readonly PropertyIdentifier _verticalAlignmentIdentifier = new PropertyIdentifier("VerticalAlignment");

	private static readonly PropertyIdentifier _rowDefinitionHeightIdentifier = new PropertyIdentifier("Height");

	private static readonly PropertyIdentifier _rowDefinitionMinHeightIdentifier = new PropertyIdentifier("MinHeight");

	private static readonly PropertyIdentifier _rowDefinitionMaxHeightIdentifier = new PropertyIdentifier("MaxHeight");

	private static readonly PropertyIdentifier _columnDefinitionWidthIdentifier = new PropertyIdentifier("Width");

	private static readonly PropertyIdentifier _columnDefinitionMinWidthIdentifier = new PropertyIdentifier("MinWidth");

	private static readonly PropertyIdentifier _columnDefinitionMaxWidthIdentifier = new PropertyIdentifier("MaxWidth");

	private SelectedItemHelper _selectedColumn;

	private SelectedItemHelper _selectedRow;

	public override IEnumerable<PropertyEntry> Properties
	{
		get
		{
			IEnumerable<PropertyEntry> baseProperties = GetBaseProperties();
			foreach (PropertyEntry property in baseProperties)
			{
				if (property.PropertyName == "RowDefinitions")
				{
					IEnumerable<RowDefinition> rowDefs = new RowDefinition[0];
					yield return new CollectionPropertyEntry(rowDefs, "RowDefinitions", "RowDefinitions", property.CategoryName, new RowDefinitionsPropertyEditor());
				}
				if (property.PropertyName == "ColumnDefinitions")
				{
					IEnumerable<ColumnDefinition> columnDefs = new ColumnDefinition[0];
					yield return new CollectionPropertyEntry(columnDefs, "ColumnDefinitions", "ColumnDefinitions", property.CategoryName, new ColumnDefinitionsPropertyEditor());
				}
				else
				{
					yield return property;
				}
			}
		}
	}

	public XamlElement SelectedColumnDefinition
	{
		get
		{
			if (_selectedColumn == null)
			{
				_selectedColumn = new SelectedItemHelper((ListModelElement)GetReferenceProperty(_columnDefinitionsIdentifier));
				_selectedColumn.SelectedItemChanged += OnSelectedColumnChanged;
			}
			return _selectedColumn.SelectedItem;
		}
		set
		{
			if (_selectedColumn == null)
			{
				_selectedColumn = new SelectedItemHelper((ListModelElement)GetReferenceProperty(_columnDefinitionsIdentifier));
				_selectedColumn.SelectedItemChanged += OnSelectedColumnChanged;
			}
			_selectedColumn.SelectedItem = value;
		}
	}

	public XamlElement SelectedRowDefinition
	{
		get
		{
			if (_selectedRow == null)
			{
				_selectedRow = new SelectedItemHelper((ListModelElement)GetReferenceProperty(_rowDefinitionsIdentifier));
				_selectedRow.SelectedItemChanged += OnSelectedRowChanged;
			}
			return _selectedRow.SelectedItem;
		}
		set
		{
			if (_selectedRow == null)
			{
				_selectedRow = new SelectedItemHelper((ListModelElement)GetReferenceProperty(_rowDefinitionsIdentifier));
				_selectedRow.SelectedItemChanged += OnSelectedRowChanged;
			}
			_selectedRow.SelectedItem = value;
		}
	}

	private IEnumerable<PropertyEntry> GetBaseProperties()
	{
		return base.Properties;
	}

	public override PropertyValue GetPropertyValue(PropertyEntry prop)
	{
		if (prop.PropertyName == "RowDefinitions")
		{
			ListModelElement sourceList = (ListModelElement)GetReferenceProperty(_rowDefinitionsIdentifier);
			return new ReadOnlyListModelPropertyValue(this, prop, sourceList, PropertyValueSource.LocalValue);
		}
		if (prop.PropertyName == "ColumnDefinitions")
		{
			ListModelElement sourceList2 = (ListModelElement)GetReferenceProperty(_columnDefinitionsIdentifier);
			return new ReadOnlyListModelPropertyValue(this, prop, sourceList2, PropertyValueSource.LocalValue);
		}
		return base.GetPropertyValue(prop);
	}

	public override void ReplaceElement(PropertyEntry entry, int index, object newItem)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected Obj, but got Unknown
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected Obj, but got Unknown
		ListModelElement listModelElement = ListFromPropertyEntry(entry);
		XamlElement value;
		if (entry.PropertyName == "RowDefinitions")
		{
			value = CreateRowDefinitionProxy((RowDefinition)newItem);
		}
		else
		{
			if (!(entry.PropertyName == "ColumnDefinitions"))
			{
				throw new NotSupportedException();
			}
			value = CreateColumnDefinitionProxy((ColumnDefinition)newItem);
		}
		listModelElement[index] = value;
	}

	private ListModelElement ListFromPropertyEntry(PropertyEntry entry)
	{
		if (entry.PropertyName == "RowDefinitions")
		{
			return (ListModelElement)GetReferenceProperty(_rowDefinitionsIdentifier);
		}
		if (entry.PropertyName == "ColumnDefinitions")
		{
			return (ListModelElement)GetReferenceProperty(_columnDefinitionsIdentifier);
		}
		throw new NotSupportedException();
	}

	public override void InsertElement(PropertyEntry entry, int index, object newItem)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected Obj, but got Unknown
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected Obj, but got Unknown
		ListModelElement listModelElement = ListFromPropertyEntry(entry);
		XamlElement item;
		if (entry.PropertyName == "RowDefinitions")
		{
			item = CreateRowDefinitionProxy((RowDefinition)newItem);
		}
		else
		{
			if (!(entry.PropertyName == "ColumnDefinitions"))
			{
				throw new NotSupportedException();
			}
			item = CreateColumnDefinitionProxy((ColumnDefinition)newItem);
		}
		listModelElement.Insert(index, item);
	}

	private XamlElement CreateColumnDefinitionProxy(ColumnDefinition cd)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		XamlElementFactory exportedValue = Host.CompositionContainer.GetExportedValue<XamlElementFactory>();
		XamlElement xamlElement = exportedValue.FromType(typeof(ColumnDefinition), null);
		xamlElement.SetValueProperty(_columnDefinitionWidthIdentifier, cd.Width);
		xamlElement.SetValueProperty(_columnDefinitionMinWidthIdentifier, cd.MinWidth);
		xamlElement.SetValueProperty(_columnDefinitionMaxWidthIdentifier, cd.MaxWidth);
		return xamlElement;
	}

	private XamlElement CreateRowDefinitionProxy(RowDefinition rd)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		XamlElementFactory exportedValue = Host.CompositionContainer.GetExportedValue<XamlElementFactory>();
		XamlElement xamlElement = exportedValue.FromType(typeof(RowDefinition), null);
		xamlElement.SetValueProperty(_rowDefinitionHeightIdentifier, rd.Height);
		xamlElement.SetValueProperty(_rowDefinitionMinHeightIdentifier, rd.MinHeight);
		xamlElement.SetValueProperty(_rowDefinitionMaxHeightIdentifier, rd.MaxHeight);
		return xamlElement;
	}

	public override void RemoveElement(PropertyEntry entry, int index)
	{
		ListModelElement listModelElement = ListFromPropertyEntry(entry);
		listModelElement.RemoveAt(index);
	}

	public override void SetChildTopPosition(Element child, double topPosition)
	{
		UIElementModel uIElementModel = child as UIElementModel;
		uIElementModel.VerifyValueIsNotNull("model");
		HandleVerticalPlacement(uIElementModel, topPosition, double.NaN);
	}

	private void HandleVerticalPlacement(UIElementModel model, double topPosition, double height)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Invalid comparison between Unknown and I4
		double childCurrentHeight = GetChildCurrentHeight(model);
		if (double.IsNaN(height))
		{
			height = childCurrentHeight;
		}
		if (!model.TryGetValueProperty<VerticalAlignment>(_verticalAlignmentIdentifier, out var value))
		{
			value = (VerticalAlignment)3;
		}
		HandleVerticalPlacement(value, topPosition, height, out var row, out var rowSpan, out var topMargin, out var bottomMargin);
		model.SetValueProperty(_gridRowIdentifier, row);
		model.SetValueProperty(_gridRowSpanIdentifier, rowSpan);
		if (!model.TryGetValueProperty<Thickness>(_marginIdentifier, out var value2))
		{
			value2 = default;
		}
		value2.Top = topMargin;
		value2.Bottom = bottomMargin;
		model.SetValueProperty(_marginIdentifier, value2);
		if (!model.TryGetValueProperty<double>(PropertyIdentifier.Height, out var value3))
		{
			value3 = double.NaN;
		}
		if (height != childCurrentHeight && ((int)value != 3 || !double.IsNaN(value3)))
		{
			model.SetValueProperty(PropertyIdentifier.Height, height);
		}
	}

	public override void SetChildLeftPosition(Element child, double leftPosition)
	{
		UIElementModel uIElementModel = child as UIElementModel;
		uIElementModel.VerifyValueIsNotNull("model");
		HandleHorizontalPlacement(uIElementModel, leftPosition, double.NaN);
	}

	private Size PathCurrentSize(Path p)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (((FrameworkElement)p).ActualWidth != 0.0 && ((FrameworkElement)p).ActualHeight != 0.0 && (int)((Shape)p).Stretch != 0)
		{
			return new Size(((FrameworkElement)p).ActualWidth, ((FrameworkElement)p).ActualHeight);
		}
		Geometry data = p.Data;
		if (data != null)
		{
			Rect bounds = data.Bounds;
			double width = bounds.Width;
			Rect bounds2 = data.Bounds;
			return new Size(width, bounds2.Height);
		}
		return default;
	}

	private Size ForceChildSizeUpdate(UIElement child)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		Panel parentPanel = DesignerNodeHelpers.GetParentPanel((DependencyObject)(object)child);
		if (parentPanel != null)
		{
			((UIElement)parentPanel).UpdateLayout();
		}
		Path val = (Path)(object)((child is Path) ? child : null);
		if (val != null)
		{
			return PathCurrentSize(val);
		}
		FrameworkElement val2 = (FrameworkElement)(object)((child is FrameworkElement) ? child : null);
		if (val2 != null)
		{
			return new Size(val2.ActualWidth, val2.ActualHeight);
		}
		return child.DesiredSize;
	}

	private double GetChildCurrentHeight(UIElementModel model)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		double height = model.Height;
		double d = (double)model.GetValueProperty(PropertyIdentifier.Height);
		if (double.IsNaN(d))
		{
			object proxiedObject = model.ProxiedObject;
			Size val = ForceChildSizeUpdate((UIElement)((proxiedObject is UIElement) ? proxiedObject : null));
			height = val.Height;
		}
		return height;
	}

	private double GetChildCurrentWidth(UIElementModel model)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		double width = model.Width;
		double d = (double)model.GetValueProperty(PropertyIdentifier.Width);
		if (double.IsNaN(d))
		{
			object proxiedObject = model.ProxiedObject;
			Size val = ForceChildSizeUpdate((UIElement)((proxiedObject is UIElement) ? proxiedObject : null));
			width = val.Width;
		}
		return width;
	}

	private void HandleHorizontalPlacement(UIElementModel model, double leftPosition, double width)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Invalid comparison between Unknown and I4
		double childCurrentWidth = GetChildCurrentWidth(model);
		if (double.IsNaN(width))
		{
			width = childCurrentWidth;
		}
		if (!model.TryGetValueProperty<HorizontalAlignment>(_horizontalAlignmentIdentifier, out var value))
		{
			value = (HorizontalAlignment)3;
		}
		HandleHorizontalPlacement(value, leftPosition, width, out var column, out var columnSpan, out var leftMargin, out var rightMargin);
		model.SetValueProperty(_gridColumnIdentifier, column);
		model.SetValueProperty(_gridColumnSpanIdentifier, columnSpan);
		if (!model.TryGetValueProperty<Thickness>(_marginIdentifier, out var value2))
		{
			value2 = default;
		}
		value2.Left = leftMargin;
		value2.Right = rightMargin;
		model.SetValueProperty(_marginIdentifier, value2);
		if (!model.TryGetValueProperty<double>(PropertyIdentifier.Width, out var value3))
		{
			value3 = double.NaN;
		}
		if (width != childCurrentWidth && ((int)value != 3 || !double.IsNaN(value3)))
		{
			model.SetValueProperty(PropertyIdentifier.Width, width);
		}
	}

	public override Point GetChildPosition(Element child)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Expected I4, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Expected I4, but got Unknown
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		UIElementModel uIElementModel = child as UIElementModel;
		uIElementModel.VerifyValueIsNotNull("childProxy");
		if (!uIElementModel.TryGetValueProperty<int>(_gridRowIdentifier, out var value))
		{
			value = 0;
		}
		if (!uIElementModel.TryGetValueProperty<int>(_gridColumnIdentifier, out var value2))
		{
			value2 = 0;
		}
		if (!uIElementModel.TryGetValueProperty<int>(_gridColumnSpanIdentifier, out var value3))
		{
			value3 = 1;
		}
		if (!uIElementModel.TryGetValueProperty<int>(_gridRowSpanIdentifier, out var value4))
		{
			value4 = 1;
		}
		if (!uIElementModel.TryGetValueProperty<Thickness>(_marginIdentifier, out var value5))
		{
			value5 = default;
		}
		if (!uIElementModel.TryGetValueProperty<HorizontalAlignment>(_horizontalAlignmentIdentifier, out var value6))
		{
			value6 = (HorizontalAlignment)3;
		}
		if (!uIElementModel.TryGetValueProperty<VerticalAlignment>(_verticalAlignmentIdentifier, out var value7))
		{
			value7 = (VerticalAlignment)3;
		}
		double num = 0.0;
		double num2 = 0.0;
		double columnSpanActualWidth = GetColumnSpanActualWidth(value2, value3);
		double rowSpanActualHeight = GetRowSpanActualHeight(value, value4);
		HorizontalAlignment val = value6;
		switch ((int)val)
		{
		case 2:
			num = columnSpanActualWidth - value5.Right - uIElementModel.Width;
			break;
		case 0:
			num = value5.Left;
			break;
		case 1:
		case 3:
			num = (columnSpanActualWidth - uIElementModel.Width + value5.Left - value5.Right) / 2.0;
			break;
		}
		VerticalAlignment val2 = value7;
		switch ((int)val2)
		{
		case 0:
			num2 = value5.Top;
			break;
		case 2:
			num2 = rowSpanActualHeight - value5.Bottom - uIElementModel.Height;
			break;
		case 1:
		case 3:
			num2 = (rowSpanActualHeight - uIElementModel.Height + value5.Top - value5.Bottom) / 2.0;
			break;
		}
		return new Point(GetColumnOffset(value2) + num, GetRowOffset(value) + num2);
	}

	private void HandleHorizontalPlacement(HorizontalAlignment alignment, double leftPosition, double width, out int column, out int columnSpan, out double leftMargin, out double rightMargin)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected I4, but got Unknown
		column = GetColumnFromLeft(leftPosition);
		columnSpan = GetColumnSpan(leftPosition, width);
		switch ((int)alignment)
		{
		case 0:
			leftMargin = ComputeLeftAlignedMargin(leftPosition, column);
			rightMargin = 0.0;
			break;
		case 2:
			rightMargin = ComputeRightAlignedMargin(leftPosition, width, column, columnSpan);
			leftMargin = 0.0;
			break;
		case 3:
			ComputeHorizontalStretchMargin(leftPosition, width, column, columnSpan, out leftMargin, out rightMargin);
			break;
		case 1:
			ComputeHorizontalCenterAlignedMargin(leftPosition, width, column, columnSpan, out leftMargin, out rightMargin);
			break;
		default:
			throw new InvalidOperationException("unknown alignment");
		}
	}

	private void HandleVerticalPlacement(VerticalAlignment alignment, double topPosition, double height, out int row, out int rowSpan, out double topMargin, out double bottomMargin)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected I4, but got Unknown
		row = GetRowFromTop(topPosition);
		rowSpan = GetRowSpan(topPosition, height);
		switch ((int)alignment)
		{
		case 0:
			topMargin = ComputeTopAlignedMargin(topPosition, row);
			bottomMargin = 0.0;
			break;
		case 2:
			bottomMargin = ComputeBottomAlignedMargin(topPosition, height, row, rowSpan);
			topMargin = 0.0;
			break;
		case 3:
			ComputeVerticalStretchMargin(topPosition, height, row, rowSpan, out topMargin, out bottomMargin);
			break;
		case 1:
			ComputeVerticalCenterAlignedMargin(topPosition, height, row, rowSpan, out topMargin, out bottomMargin);
			break;
		default:
			throw new InvalidOperationException("unknown alignment");
		}
	}

	private int GetColumnSpan(double leftPosition, double width)
	{
		ListModelElement listModelElement = GetReferenceProperty(_columnDefinitionsIdentifier) as ListModelElement;
		int columnFromLeft = GetColumnFromLeft(leftPosition);
		double num = GetColumnOffset(columnFromLeft) + GetColumnActualWidth(columnFromLeft);
		double num2 = leftPosition + width;
		int i;
		for (i = columnFromLeft + 1; i < listModelElement.Count; i++)
		{
			if (num >= num2)
			{
				break;
			}
			num += GetColumnActualWidth(i);
		}
		return i - columnFromLeft;
	}

	private int GetRowSpan(double topPosition, double height)
	{
		ListModelElement listModelElement = GetReferenceProperty(_rowDefinitionsIdentifier) as ListModelElement;
		int rowFromTop = GetRowFromTop(topPosition);
		double num = GetRowOffset(rowFromTop) + GetRowActualHeight(rowFromTop);
		double num2 = topPosition + height;
		int i;
		for (i = rowFromTop + 1; i < listModelElement.Count; i++)
		{
			if (num >= num2)
			{
				break;
			}
			num += GetRowActualHeight(i);
		}
		return i - rowFromTop;
	}

	private double ComputeLeftAlignedMargin(double leftPosition, int columnIndex)
	{
		double columnOffset = GetColumnOffset(columnIndex);
		return leftPosition - columnOffset;
	}

	private double ComputeTopAlignedMargin(double topPosition, int rowIndex)
	{
		double rowOffset = GetRowOffset(rowIndex);
		return topPosition - rowOffset;
	}

	private double ComputeRightAlignedMargin(double leftPosition, double width, int columnIndex, int columnSpan)
	{
		int columnIndex2 = columnIndex + columnSpan - 1;
		double num = GetColumnOffset(columnIndex2) + GetColumnActualWidth(columnIndex2);
		double num2 = num - width;
		return num2 - leftPosition;
	}

	private double ComputeBottomAlignedMargin(double topPosition, double height, int rowIndex, int rowSpan)
	{
		int rowIndex2 = rowIndex + rowSpan - 1;
		double num = GetRowOffset(rowIndex2) + GetRowActualHeight(rowIndex2);
		double num2 = num - height;
		return num2 - topPosition;
	}

	private void ComputeHorizontalCenterAlignedMargin(double leftPosition, double width, int columnIndex, int columnSpan, out double leftMargin, out double rightMargin)
	{
		double columnOffset = GetColumnOffset(columnIndex);
		double columnSpanActualWidth = GetColumnSpanActualWidth(columnIndex, columnSpan);
		double num = leftPosition - columnOffset;
		double num2 = (columnSpanActualWidth - width) / 2.0;
		rightMargin = 0.0 - (leftMargin = num - num2);
	}

	private void ComputeHorizontalStretchMargin(double leftPosition, double width, int columnIndex, int columnSpan, out double leftMargin, out double rightMargin)
	{
		double columnOffset = GetColumnOffset(columnIndex);
		double columnSpanActualWidth = GetColumnSpanActualWidth(columnIndex, columnSpan);
		double num = leftPosition - columnOffset;
		double num2 = num + width;
		leftMargin = num;
		rightMargin = columnSpanActualWidth - num2;
	}

	private void ComputeVerticalCenterAlignedMargin(double topPosition, double height, int rowIndex, int rowSpan, out double topMargin, out double bottomMargin)
	{
		double rowOffset = GetRowOffset(rowIndex);
		double rowSpanActualHeight = GetRowSpanActualHeight(rowIndex, rowSpan);
		double num = topPosition - rowOffset;
		double num2 = (rowSpanActualHeight - height) / 2.0;
		bottomMargin = 0.0 - (topMargin = num - num2);
	}

	private void ComputeVerticalStretchMargin(double topPosition, double height, int rowIndex, int rowSpan, out double topMargin, out double bottomMargin)
	{
		double rowOffset = GetRowOffset(rowIndex);
		double rowSpanActualHeight = GetRowSpanActualHeight(rowIndex, rowSpan);
		double num = topPosition - rowOffset;
		double num2 = num + height;
		topMargin = num;
		bottomMargin = rowSpanActualHeight - num2;
	}

	private int GetColumnFromLeft(double leftPosition)
	{
		if (!(GetReferenceProperty(_columnDefinitionsIdentifier) is ListModelElement { Count: >1 } listModelElement))
		{
			return 0;
		}
		int num = 0;
		double num2 = 0.0;
		foreach (XamlElement item in listModelElement)
		{
			double num3 = (double)item.GetValueProperty(PropertyIdentifier.ActualWidth);
			num2 += num3;
			if (leftPosition < num2)
			{
				return num;
			}
			num++;
		}
		return listModelElement.Count - 1;
	}

	private int GetRowFromTop(double topPosition)
	{
		if (!(GetReferenceProperty(_rowDefinitionsIdentifier) is ListModelElement { Count: >1 } listModelElement))
		{
			return 0;
		}
		int num = 0;
		double num2 = 0.0;
		foreach (XamlElement item in listModelElement)
		{
			num2 += (double)item.GetValueProperty(PropertyIdentifier.ActualHeight);
			if (topPosition < num2)
			{
				return num;
			}
			num++;
		}
		return listModelElement.Count - 1;
	}

	internal double GetColumnOffset(int columnIndex)
	{
		int num = ((!(GetReferenceProperty(_columnDefinitionsIdentifier) is ListModelElement listModelElement)) ? 1 : listModelElement.Count);
		columnIndex = Math.Min(columnIndex, num - 1);
		double num2 = 0.0;
		for (int i = 0; i < columnIndex; i++)
		{
			num2 += GetColumnActualWidth(i);
		}
		return num2;
	}

	internal double GetRowOffset(int rowIndex)
	{
		int num = ((!(GetReferenceProperty(_rowDefinitionsIdentifier) is ListModelElement listModelElement)) ? 1 : listModelElement.Count);
		rowIndex = Math.Min(rowIndex, num - 1);
		double num2 = 0.0;
		for (int i = 0; i < rowIndex; i++)
		{
			num2 += GetRowActualHeight(i);
		}
		return num2;
	}

	internal double GetColumnSpanActualWidth(int columnIndex, int columnSpan)
	{
		int num = ((!(GetReferenceProperty(_columnDefinitionsIdentifier) is ListModelElement listModelElement)) ? 1 : listModelElement.Count);
		int val = columnIndex + columnSpan - 1;
		val = Math.Min(val, num - 1);
		if (val <= columnIndex)
		{
			return GetColumnActualWidth(columnIndex);
		}
		double columnOffset = GetColumnOffset(columnIndex);
		return GetColumnActualWidth(val) + GetColumnOffset(val) - columnOffset;
	}

	internal double GetRowSpanActualHeight(int rowIndex, int rowSpan)
	{
		int num = ((!(GetReferenceProperty(_rowDefinitionsIdentifier) is ListModelElement listModelElement)) ? 1 : listModelElement.Count);
		int val = rowIndex + rowSpan - 1;
		val = Math.Min(val, num - 1);
		if (val <= rowIndex)
		{
			return GetRowActualHeight(rowIndex);
		}
		double rowOffset = GetRowOffset(rowIndex);
		return GetRowActualHeight(val) + GetRowOffset(val) - rowOffset;
	}

	private double GetColumnActualWidth(int columnIndex)
	{
		ListModelElement listModelElement = GetReferenceProperty(_columnDefinitionsIdentifier) as ListModelElement;
		int num = listModelElement?.Count ?? 1;
		if (num == 0)
		{
			return Width;
		}
		columnIndex = Math.Min(columnIndex, num - 1);
		return (double)listModelElement[columnIndex].GetValueProperty(PropertyIdentifier.ActualWidth);
	}

	private double GetRowActualHeight(int rowIndex)
	{
		ListModelElement listModelElement = GetReferenceProperty(_rowDefinitionsIdentifier) as ListModelElement;
		int num = listModelElement?.Count ?? 1;
		if (num == 0)
		{
			return Height;
		}
		rowIndex = Math.Min(rowIndex, num - 1);
		return (double)listModelElement[rowIndex].GetValueProperty(PropertyIdentifier.ActualHeight);
	}

	public override void SetChildHeight(Element child, double height)
	{
		UIElementModel uIElementModel = child as UIElementModel;
		uIElementModel.VerifyValueIsNotNull("model");
		HandleVerticalPlacement(uIElementModel, uIElementModel.Top, height);
	}

	public override void SetChildWidth(Element child, double width)
	{
		UIElementModel uIElementModel = child as UIElementModel;
		uIElementModel.VerifyValueIsNotNull("model");
		HandleHorizontalPlacement(uIElementModel, uIElementModel.Left, width);
	}

	private void OnSelectedColumnChanged(object sender, EventArgs e)
	{
		OnPropertyChanged("SelectedColumnDefinition");
	}

	private void OnSelectedRowChanged(object sender, EventArgs e)
	{
		OnPropertyChanged("SelectedRowDefinition");
	}
}
