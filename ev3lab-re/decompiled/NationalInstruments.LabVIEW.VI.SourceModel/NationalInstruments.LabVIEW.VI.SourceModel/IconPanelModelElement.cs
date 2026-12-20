using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

[ExportXamlElement("NationalInstruments.LabVIEW.VI.Design.IconPanel")]
public class IconPanelModelElement : PanelModelElement
{
	private static readonly PropertyIdentifier _marginIdentifier = new PropertyIdentifier("Margin");

	private static readonly PropertyIdentifier _horizontalAlignmentIdentifier = new PropertyIdentifier("HorizontalAlignment");

	private static readonly PropertyIdentifier _verticalAlignmentIdentifier = new PropertyIdentifier("VerticalAlignment");

	public override IEnumerable<PropertyEntry> Properties => new List<PropertyEntry>();

	public override bool Selectable => false;

	public override bool FavorChildSelection => true;

	public override void InitializeFromXamlElement(XamlElement source)
	{
		source.ClearValueProperty(new PropertyIdentifier("ColumnDefinitions"));
		source.ClearValueProperty(new PropertyIdentifier("RowDefinitions"));
		base.InitializeFromXamlElement(source);
	}

	public override void SetChildTopPosition(Element child, double topPosition)
	{
		UIElementModel model = child as UIElementModel;
		HandleVerticalPlacement(model, topPosition, double.NaN);
	}

	public override void SetChildLeftPosition(Element child, double leftPosition)
	{
		UIElementModel model = child as UIElementModel;
		HandleHorizontalPlacement(model, leftPosition, double.NaN);
	}

	public override Point GetChildPosition(Element child)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected I4, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Expected I4, but got Unknown
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		UIElementModel uIElementModel = child as UIElementModel;
		if (!uIElementModel.TryGetValueProperty<Thickness>(_marginIdentifier, out var value))
		{
			value = default;
		}
		double num = 0.0;
		double num2 = 0.0;
		if (!uIElementModel.TryGetValueProperty<HorizontalAlignment>(_horizontalAlignmentIdentifier, out var value2))
		{
			value2 = (HorizontalAlignment)3;
		}
		if (!uIElementModel.TryGetValueProperty<VerticalAlignment>(_verticalAlignmentIdentifier, out var value3))
		{
			value3 = (VerticalAlignment)3;
		}
		HorizontalAlignment val = value2;
		switch ((int)val)
		{
		case 0:
			num = value.Left;
			break;
		case 2:
			num = Width - value.Right - uIElementModel.Width;
			break;
		case 1:
		case 3:
			num = (Width - uIElementModel.Width + value.Left - value.Right) / 2.0;
			break;
		}
		VerticalAlignment val2 = value3;
		switch ((int)val2)
		{
		case 0:
			num2 = value.Top;
			break;
		case 2:
			num2 = Height - value.Bottom - uIElementModel.Height;
			break;
		case 1:
		case 3:
			num2 = (Height - uIElementModel.Height + value.Top - value.Bottom) / 2.0;
			break;
		}
		return new Point(num, num2);
	}

	public override void SetChildHeight(Element child, double height)
	{
		UIElementModel uIElementModel = child as UIElementModel;
		HandleVerticalPlacement(uIElementModel, uIElementModel.Top, height);
	}

	public override void SetChildWidth(Element child, double width)
	{
		UIElementModel uIElementModel = child as UIElementModel;
		HandleHorizontalPlacement(uIElementModel, uIElementModel.Left, width);
	}

	private void HandleVerticalPlacement(UIElementModel model, double top, double height)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Invalid comparison between Unknown and I4
		double childCurrentHeight = GetChildCurrentHeight(model);
		if (double.IsNaN(height))
		{
			height = childCurrentHeight;
		}
		if (!model.TryGetValueProperty<VerticalAlignment>(_verticalAlignmentIdentifier, out var value))
		{
			value = (VerticalAlignment)3;
		}
		HandleVerticalPlacement(value, top, height, out var topMargin, out var bottomMargin);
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

	private void HandleHorizontalPlacement(UIElementModel model, double left, double width)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Invalid comparison between Unknown and I4
		double childCurrentWidth = GetChildCurrentWidth(model);
		if (double.IsNaN(width))
		{
			width = childCurrentWidth;
		}
		if (!model.TryGetValueProperty<HorizontalAlignment>(_horizontalAlignmentIdentifier, out var value))
		{
			value = (HorizontalAlignment)3;
		}
		HandleHorizontalPlacement(value, left, width, out var leftMargin, out var rightMargin);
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

	private void HandleVerticalPlacement(VerticalAlignment alignment, double top, double height, out double topMargin, out double bottomMargin)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected I4, but got Unknown
		switch ((int)alignment)
		{
		case 0:
			topMargin = top;
			bottomMargin = 0.0;
			break;
		case 2:
			bottomMargin = Height - height - top;
			topMargin = 0.0;
			break;
		case 3:
			topMargin = top;
			bottomMargin = Height - (top + height);
			break;
		case 1:
			topMargin = top - (Height - height) / 2.0;
			bottomMargin = 0.0 - topMargin;
			break;
		default:
			throw new InvalidOperationException("unknown alignment");
		}
	}

	private void HandleHorizontalPlacement(HorizontalAlignment alignment, double left, double width, out double leftMargin, out double rightMargin)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected I4, but got Unknown
		switch ((int)alignment)
		{
		case 0:
			leftMargin = left;
			rightMargin = 0.0;
			break;
		case 2:
			rightMargin = Width - width - left;
			leftMargin = 0.0;
			break;
		case 3:
			leftMargin = left;
			rightMargin = Width - (left + width);
			break;
		case 1:
			leftMargin = left - (Width - width) / 2.0;
			rightMargin = 0.0 - leftMargin;
			break;
		default:
			throw new InvalidOperationException("unknown alignment");
		}
	}

	private double GetChildCurrentHeight(UIElementModel model)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		double height = model.Height;
		if (!model.IsValuePropertySet(PropertyIdentifier.Height) || double.IsNaN((double)model.GetValueProperty(PropertyIdentifier.Height)))
		{
			object proxiedObject = model.ProxiedObject;
			Size val = ForceChildSizeUpdate((UIElement)((proxiedObject is UIElement) ? proxiedObject : null));
			height = val.Height;
		}
		return height;
	}

	private double GetChildCurrentWidth(UIElementModel model)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		double width = model.Width;
		if (!model.IsValuePropertySet(PropertyIdentifier.Width) || double.IsNaN((double)model.GetValueProperty(PropertyIdentifier.Width)))
		{
			object proxiedObject = model.ProxiedObject;
			Size val = ForceChildSizeUpdate((UIElement)((proxiedObject is UIElement) ? proxiedObject : null));
			width = val.Width;
		}
		return width;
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

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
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

	public override bool CanAddChildren(IEnumerable<ReparentingInformation> infos)
	{
		return true;
	}
}
