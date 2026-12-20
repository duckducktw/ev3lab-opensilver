using System.Windows;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public static class CanvasChildPositionImplementation
{
	private static readonly PropertyIdentifier _marginIdentifier = new PropertyIdentifier("Margin");

	public static void SetChildTopPosition(Element child, double topPosition)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		UIElementModel uIElementModel = child as UIElementModel;
		uIElementModel.VerifyValueIsNotNull("proxy");
		topPosition.Verify(!double.IsNaN(topPosition) && !double.IsInfinity(topPosition), ExceptionGenerator.Argument, "leftPosition");
		if (!uIElementModel.TryGetValueProperty<Thickness>(_marginIdentifier, out var value))
		{
			value = default;
		}
		double top = (value.Bottom = 0.0);
		value.Top = top;
		uIElementModel.SetValueProperty(_marginIdentifier, value);
		uIElementModel.SetValueProperty(PropertyIdentifier.CanvasTop, topPosition);
	}

	public static void SetChildLeftPosition(Element child, double leftPosition)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		UIElementModel uIElementModel = child as UIElementModel;
		uIElementModel.VerifyValueIsNotNull("proxy");
		leftPosition.Verify(!double.IsNaN(leftPosition) && !double.IsInfinity(leftPosition), ExceptionGenerator.Argument, "leftPosition");
		if (!uIElementModel.TryGetValueProperty<Thickness>(_marginIdentifier, out var value))
		{
			value = default;
		}
		double left = (value.Right = 0.0);
		value.Left = left;
		uIElementModel.SetValueProperty(_marginIdentifier, value);
		uIElementModel.SetValueProperty(PropertyIdentifier.CanvasLeft, leftPosition);
	}

	public static Point GetChildPosition(Element child)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		UIElementModel uIElementModel = child as UIElementModel;
		uIElementModel.VerifyValueIsNotNull("proxy");
		if (!uIElementModel.TryGetValueProperty<double>(PropertyIdentifier.CanvasLeft, out var value))
		{
			value = 0.0;
		}
		if (double.IsNaN(value))
		{
			value = 0.0;
		}
		if (!uIElementModel.TryGetValueProperty<double>(PropertyIdentifier.CanvasTop, out var value2))
		{
			value2 = 0.0;
		}
		if (double.IsNaN(value2))
		{
			value2 = 0.0;
		}
		if (uIElementModel.TryGetValueProperty<Thickness>(_marginIdentifier, out var value3))
		{
			value += value3.Left;
			value2 += value3.Top;
		}
		return new Point(value, value2);
	}

	public static void SetChildWidth(Element child, double width)
	{
		UIElementModel uIElementModel = (UIElementModel)child;
		uIElementModel.SetValueProperty(PropertyIdentifier.Width, width);
	}

	public static void SetChildHeight(Element child, double height)
	{
		UIElementModel uIElementModel = (UIElementModel)child;
		uIElementModel.SetValueProperty(PropertyIdentifier.Height, height);
	}
}
