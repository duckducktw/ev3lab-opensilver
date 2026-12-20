using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public static class GroupingHelpers
{
	public static PropertyIdentifier GrouperLeft { get; set; }

	public static PropertyIdentifier GrouperTop { get; set; }

	public static PropertyIdentifier GrouperRelativeWidth { get; set; }

	public static PropertyIdentifier GrouperRelativeHeight { get; set; }

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	public static void AddElementToGroup(XamlElement modelGrouper, XamlElement modelElement)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		Visibility val = (Visibility)modelElement.GetValueProperty(new PropertyIdentifier("Visibility"));
		if (((FrontPanelModelElement)modelElement).GetOwnerElement() == null && (int)val != 0)
		{
			return;
		}
		if (((FrontPanelModelElement)modelElement).GetOwnerElement() != null && (int)val != 0)
		{
			modelElement.SetValueProperty(GrouperLeft, 0.0);
			modelElement.SetValueProperty(GrouperTop, 0.0);
			modelElement.SetValueProperty(GrouperRelativeWidth, 0.01);
			modelElement.SetValueProperty(GrouperRelativeHeight, 0.01);
			modelGrouper.Children.Add(modelElement);
			return;
		}
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		IChildPositioner childPositioner = modelGrouper.Parent as IChildPositioner;
		Point childPosition = childPositioner.GetChildPosition(modelGrouper);
		double num5 = childPosition.X;
		double num6 = childPosition.Y;
		double num7 = num5 + (double)modelGrouper.GetValueProperty(PropertyIdentifier.Width);
		double num8 = num6 + (double)modelGrouper.GetValueProperty(PropertyIdentifier.Height);
		if (double.IsNaN(num7))
		{
			num5 = double.MaxValue;
			num6 = double.MaxValue;
			num7 = double.MinValue;
			num8 = double.MinValue;
		}
		childPosition = childPositioner.GetChildPosition(modelElement);
		childPositioner.SetChildLeftPosition(modelElement, 0.0);
		childPositioner.SetChildTopPosition(modelElement, 0.0);
		double num9 = childPosition.X;
		double num10 = childPosition.Y;
		object proxiedObject = modelElement.ProxiedObject;
		Shape val2 = (Shape)((proxiedObject is Shape) ? proxiedObject : null);
		double num11;
		double num12;
		if (val2 != null)
		{
			val2.Stretch = (Stretch)1;
			Rect val3 = Rect.Empty;
			if (val2 is Path)
			{
				val3 = GetPathBounds((Path)(object)((val2 is Path) ? val2 : null));
			}
			if (val3.IsEmpty)
			{
				((UIElement)val2).Measure(new Size(double.MaxValue, double.MaxValue));
				Size desiredSize = ((UIElement)val2).DesiredSize;
				double width = desiredSize.Width;
				Size desiredSize2 = ((UIElement)val2).DesiredSize;
				val3 = new Rect(0.0, 0.0, width, desiredSize2.Height);
			}
			num9 += val3.X;
			num10 += val3.Y;
			num11 = ((val3.Width == 0.0) ? val2.StrokeThickness : val3.Width);
			num12 = ((val3.Height == 0.0) ? val2.StrokeThickness : val3.Height);
		}
		else
		{
			num11 = (double)modelElement.GetValueProperty(PropertyIdentifier.Width);
			num12 = (double)modelElement.GetValueProperty(PropertyIdentifier.Height);
			if (double.IsNaN(num11))
			{
				num11 = (double)modelElement.GetValueProperty(PropertyIdentifier.ActualWidth);
			}
			if (double.IsNaN(num12))
			{
				num12 = (double)modelElement.GetValueProperty(PropertyIdentifier.ActualHeight);
			}
		}
		if (num9 < num5)
		{
			if (num5 != double.MaxValue)
			{
				num = num5 - num9;
			}
			num5 = num9;
		}
		if (num10 < num6)
		{
			if (num6 != double.MaxValue)
			{
				num2 = num6 - num10;
			}
			num6 = num10;
		}
		if (num7 < num9 + num11)
		{
			if (num7 != double.MinValue)
			{
				num3 = num9 + num11 - num7;
			}
			num7 = num9 + num11;
		}
		if (num8 < num10 + num12)
		{
			if (num8 != double.MinValue)
			{
				num4 = num10 + num12 - num8;
			}
			num8 = num10 + num12;
		}
		Rect[] array = new Rect[modelGrouper.Children.Count];
		int num13 = 0;
		foreach (XamlElement child in modelGrouper.Children)
		{
			array[num13].X = (double)child.GetValueProperty(GrouperLeft);
			array[num13].Y = (double)child.GetValueProperty(GrouperTop);
			array[num13].Width = (double)child.GetValueProperty(GrouperRelativeWidth);
			array[num13].Height = (double)child.GetValueProperty(GrouperRelativeHeight);
			num13++;
		}
		childPositioner.SetChildWidth(modelGrouper, num7 - num5);
		childPositioner.SetChildHeight(modelGrouper, num8 - num6);
		childPositioner.SetChildLeftPosition(modelGrouper, num5);
		childPositioner.SetChildTopPosition(modelGrouper, num6);
		modelGrouper.SetValueProperty(PropertyIdentifier.Width, num7 - num5);
		modelGrouper.SetValueProperty(PropertyIdentifier.Height, num8 - num6);
		num13 = 0;
		foreach (XamlElement child2 in modelGrouper.Children)
		{
			if (num != 0.0 || num3 != 0.0)
			{
				double num14 = num7 - num5;
				double num15 = num7 - num5 - num - num3;
				double num16 = array[num13].X * num15;
				double num17 = (num16 + num) / num14;
				child2.SetValueProperty(GrouperLeft, num17);
				double num18 = array[num13].Width * num15;
				double num19 = num18 / num14;
				child2.SetValueProperty(GrouperRelativeWidth, num19);
			}
			if (num2 != 0.0 || num4 != 0.0)
			{
				double num20 = num8 - num6;
				double num21 = num8 - num6 - num2 - num4;
				double num22 = array[num13].Y * num21;
				double num23 = (num22 + num2) / num20;
				child2.SetValueProperty(GrouperTop, num23);
				double num24 = array[num13].Height * num21;
				double num25 = num24 / num20;
				child2.SetValueProperty(GrouperRelativeHeight, num25);
			}
			num13++;
		}
		double num26 = num7 - num5;
		double num27 = num8 - num6;
		modelElement.SetValueProperty(GrouperLeft, (num9 - num5) / num26);
		modelElement.SetValueProperty(GrouperTop, (num10 - num6) / num27);
		modelElement.SetValueProperty(GrouperRelativeWidth, num11 / num26);
		modelElement.SetValueProperty(GrouperRelativeHeight, num12 / num27);
		modelGrouper.Children.Add(modelElement);
	}

	private static Rect GetPathBounds(Path path)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		if ((int)((Shape)path).Stretch != 0 && !double.IsNaN(((FrameworkElement)path).ActualHeight) && !double.IsNaN(((FrameworkElement)path).ActualHeight) && ((FrameworkElement)path).ActualWidth != 0.0 && ((FrameworkElement)path).ActualHeight != 0.0)
		{
			Rect result = new Rect(0.0, 0.0, ((FrameworkElement)path).ActualWidth, ((FrameworkElement)path).ActualHeight);
			result.Width += ((Shape)path).StrokeThickness;
			result.Height += ((Shape)path).StrokeThickness;
			return result;
		}
		Geometry data = path.Data;
		PathGeometry val = (PathGeometry)(object)((data is PathGeometry) ? data : null);
		if (val != null)
		{
			return ((Geometry)val).Bounds;
		}
		return new Rect(0.0, 0.0, 0.0, 0.0);
	}
}
