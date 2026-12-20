using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Composition;
using NationalInstruments.Controls;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.LabVIEW.VI.Design;

public sealed class PanelGrouper
{
	private PanelGrouper()
	{
	}

	static PanelGrouper()
	{
		GroupingHelpers.GrouperLeft = new PropertyIdentifier("Left", typeof(Grouper));
		GroupingHelpers.GrouperTop = new PropertyIdentifier("Top", typeof(Grouper));
		GroupingHelpers.GrouperRelativeWidth = new PropertyIdentifier("RelativeWidth", typeof(Grouper));
		GroupingHelpers.GrouperRelativeHeight = new PropertyIdentifier("RelativeHeight", typeof(Grouper));
	}

	public static GrouperModelElement CreateGroup(Panel parent, FrameworkElement[] selList, int size)
	{
		if (size == 0)
		{
			throw new ArgumentException("Empty selection list should never happen");
		}
		FrameworkElement visualElement = selList[0];
		Element parent2 = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)visualElement).Parent;
		ICompositionHost host = (parent2.GetAncestors().First((Element e) => e is SourceFile) as SourceFile).Host;
		XamlElementFactory exportedValue = host.CompositionContainer.GetExportedValue<XamlElementFactory>();
		GrouperModelElement grouperModelElement = exportedValue.FromType(typeof(Grouper), createProxiedObject: true, new object[0]) as GrouperModelElement;
		using (parent2.TransactionManager.BeginAtomicAction())
		{
			using IActiveTransaction activeTransaction = parent2.TransactionManager.BeginTransaction("Create a group", TransactionPurpose.User);
			using (IActiveTransaction activeTransaction2 = parent2.TransactionManager.BeginTransaction("Create group parts", TransactionPurpose.User))
			{
				grouperModelElement.NoStretch = true;
				grouperModelElement.SetValueProperty(new PropertyIdentifier("HorizontalAlignment"), (object)(HorizontalAlignment)0);
				grouperModelElement.SetValueProperty(new PropertyIdentifier("VerticalAlignment"), (object)(VerticalAlignment)0);
				IQualifiedScope qualifiedScope = parent2 as IQualifiedScope;
				IQualifiedScope scope = qualifiedScope ?? parent2.GetParentScope();
				grouperModelElement.Name = new QualifiedName(scope.GetUniqueName("Grouper"));
				parent2.Children.Add(grouperModelElement);
				int i;
				for (i = 0; i < ((PresentationFrameworkCollection<UIElement>)(object)parent.Children).Count; i++)
				{
					FrameworkElement val = selList.FirstOrDefault((FrameworkElement f) => (object)f == ((PresentationFrameworkCollection<UIElement>)(object)parent.Children)[i]);
					if (val == null)
					{
						continue;
					}
					FrontPanelModelElement frontPanelModelElement = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)val) as FrontPanelModelElement;
					if (frontPanelModelElement.GetOwnerElement() == null)
					{
						if ((object)frontPanelModelElement.ReflectedType == typeof(Path) && parent is Canvas)
						{
							FrontPanelModelElement frontPanelModelElement2 = MakeNewPath(host, frontPanelModelElement, scalePoints: false);
							VirtualInstrument.GetVirtualInstrument(frontPanelModelElement)?.BindingManager.ClearBindings(frontPanelModelElement);
							parent2.Children.Remove(frontPanelModelElement);
							frontPanelModelElement = frontPanelModelElement2;
						}
						GroupingHelpers.AddElementToGroup(grouperModelElement, frontPanelModelElement);
					}
				}
				activeTransaction2.Commit();
			}
			using (IActiveTransaction activeTransaction3 = parent2.TransactionManager.BeginTransaction("Finalize group parts", TransactionPurpose.User))
			{
				grouperModelElement.Children.ForEach((Element e) =>
				{
					//IL_0012: Unknown result type (might be due to invalid IL or missing references)
					//IL_0018: Unknown result type (might be due to invalid IL or missing references)
					(e as FrontPanelModelElement).SetValueProperty(new PropertyIdentifier("Margin"), (object)default(Thickness));
				});
				grouperModelElement.NoStretch = false;
				((XamlElement)grouperModelElement.GetBuddyElement("Label"))?.SetValueProperty(PropertyIdentifier.CanvasTop, (double)grouperModelElement.GetValueProperty(PropertyIdentifier.CanvasTop) - 20.0);
				activeTransaction3.Commit();
			}
			activeTransaction.Commit();
			return grouperModelElement;
		}
	}

	public static void Ungroup(Panel parent, Panel group, List<XamlElement> tempList)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		XamlElement xamlElement = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)group) as XamlElement;
		Element parent2 = xamlElement.Parent;
		ICompositionHost host = (parent2.GetAncestors().First((Element e) => e is SourceFile) as SourceFile).Host;
		Point childPosition = (parent2 as IChildPositioner).GetChildPosition(xamlElement);
		double x = childPosition.X;
		double y = childPosition.Y;
		double num = (double)xamlElement.GetValueProperty(PropertyIdentifier.Width);
		double num2 = (double)xamlElement.GetValueProperty(PropertyIdentifier.Height);
		using IActiveTransaction activeTransaction = parent2.TransactionManager.BeginTransaction("Ungroup front panel elements", TransactionPurpose.User);
		UIElement[] array = ((IEnumerable<UIElement>)group.Children).ToArray();
		int num3 = parent2.Children.IndexOf(xamlElement);
		int num4 = 0;
		foreach (UIElement obj in array)
		{
			FrameworkElement val = (FrameworkElement)(object)((obj is FrameworkElement) ? obj : null);
			FrontPanelModelElement frontPanelModelElement = (FrontPanelModelElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)val);
			if (frontPanelModelElement.GetOwnerElement() is XamlElement xamlElement2 && (object)xamlElement2.ReflectedType == typeof(Path))
			{
				frontPanelModelElement.ClearValueProperty(new PropertyIdentifier("Left", typeof(Grouper)), useTransactions: true);
				frontPanelModelElement.ClearValueProperty(new PropertyIdentifier("Top", typeof(Grouper)), useTransactions: true);
				frontPanelModelElement.ClearValueProperty(new PropertyIdentifier("RelativeWidth", typeof(Grouper)), useTransactions: true);
				frontPanelModelElement.ClearValueProperty(new PropertyIdentifier("RelativeHeight", typeof(Grouper)), useTransactions: true);
				frontPanelModelElement.Remove();
				continue;
			}
			double num6 = Grouper.GetLeft((DependencyObject)(object)val) * num;
			double num7 = Grouper.GetTop((DependencyObject)(object)val) * num2;
			double width = Grouper.GetRelativeWidth((DependencyObject)(object)val) * num;
			double height = Grouper.GetRelativeHeight((DependencyObject)(object)val) * num2;
			double d = (double)frontPanelModelElement.GetValueProperty(PropertyIdentifier.Width);
			double d2 = (double)frontPanelModelElement.GetValueProperty(PropertyIdentifier.Height);
			frontPanelModelElement.ClearValueProperty(new PropertyIdentifier("Left", typeof(Grouper)), useTransactions: true);
			frontPanelModelElement.ClearValueProperty(new PropertyIdentifier("Top", typeof(Grouper)), useTransactions: true);
			frontPanelModelElement.ClearValueProperty(new PropertyIdentifier("RelativeWidth", typeof(Grouper)), useTransactions: true);
			frontPanelModelElement.ClearValueProperty(new PropertyIdentifier("RelativeHeight", typeof(Grouper)), useTransactions: true);
			if ((object)frontPanelModelElement.ReflectedType == typeof(Path))
			{
				FrontPanelModelElement frontPanelModelElement2 = MakeNewPath(host, frontPanelModelElement, scalePoints: true);
				VirtualInstrument.GetVirtualInstrument(frontPanelModelElement)?.BindingManager.ClearBindings(frontPanelModelElement);
				xamlElement.Children.Remove(frontPanelModelElement);
				frontPanelModelElement = frontPanelModelElement2;
			}
			parent2.Children.Insert(num3 + num4, frontPanelModelElement);
			(parent2 as IChildPositioner).SetChildLeftPosition(frontPanelModelElement, num6 + x);
			(parent2 as IChildPositioner).SetChildTopPosition(frontPanelModelElement, num7 + y);
			if (!double.IsNaN(d))
			{
				(parent2 as IChildPositioner).SetChildWidth(frontPanelModelElement, width);
			}
			if (!double.IsNaN(d2))
			{
				(parent2 as IChildPositioner).SetChildHeight(frontPanelModelElement, height);
			}
			tempList.Add(frontPanelModelElement);
			num4++;
		}
		xamlElement.Delete();
		activeTransaction.Commit();
	}

	private static FrontPanelModelElement MakeNewPath(ICompositionHost host, FrontPanelModelElement old, bool scalePoints)
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected Obj, but got Unknown
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		XamlElementFactory exportedValue = host.CompositionContainer.GetExportedValue<XamlElementFactory>();
		FrontPanelModelElement frontPanelModelElement = (FrontPanelModelElement)exportedValue.FromXamlElement(old, old.ReflectedType, new object[0]);
		if (scalePoints)
		{
			frontPanelModelElement.ClearValueProperty(new PropertyIdentifier("Width"), useTransactions: true);
			frontPanelModelElement.ClearValueProperty(new PropertyIdentifier("Height"), useTransactions: true);
		}
		frontPanelModelElement.AddProxiedObject();
		if (scalePoints)
		{
			double newWidth = (double)old.GetValueProperty(new PropertyIdentifier("Width"));
			double newHeight = (double)old.GetValueProperty(new PropertyIdentifier("Height"));
			double num = (double)old.GetValueProperty(new PropertyIdentifier("StrokeThickness"));
			PathGeometry val = (PathGeometry)frontPanelModelElement.GetValueProperty(new PropertyIdentifier("Data"));
			if (val != null)
			{
				Rect bounds = ((Geometry)val).Bounds;
				bounds.X -= num / 2.0;
				bounds.Width += num;
				bounds.Y -= num / 2.0;
				bounds.Height += num;
				ScaleVertices(val, bounds.Width, newWidth, bounds.Height, newHeight);
			}
		}
		if (old.GetBuddyElement("Label") is FrontPanelModelElement frontPanelModelElement2)
		{
			old.RemoveBuddy("Label");
			frontPanelModelElement.AddBuddyElement(frontPanelModelElement2, "Label");
			frontPanelModelElement2.SetOwnerElement(frontPanelModelElement);
		}
		return frontPanelModelElement;
	}

	private static void ScaleVertices(PathGeometry pg, double oldWidth, double newWidth, double oldHeight, double newHeight)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		if (((PresentationFrameworkCollection<PathFigure>)(object)pg.Figures).Count == 0)
		{
			return;
		}
		double num = newWidth / oldWidth;
		double num2 = newHeight / oldHeight;
		PathFigure val = ((PresentationFrameworkCollection<PathFigure>)(object)pg.Figures)[0];
		Point startPoint = val.StartPoint;
		double num3 = startPoint.X * num;
		Point startPoint2 = val.StartPoint;
		Point startPoint3 = new Point(num3, startPoint2.Y * num2);
		val.StartPoint = startPoint3;
		if (((PresentationFrameworkCollection<PathSegment>)(object)val.Segments).Count == 0)
		{
			return;
		}
		foreach (PathSegment item2 in (PresentationFrameworkCollection<PathSegment>)(object)val.Segments)
		{
			if (item2 is PolyLineSegment)
			{
				PolyLineSegment val2 = (PolyLineSegment)(object)((item2 is PolyLineSegment) ? item2 : null);
				List<Point> list = new List<Point>();
				foreach (Point item3 in (PresentationFrameworkCollection<Point>)(object)val2.Points)
				{
					Point item = item3;
					item.X *= num;
					item.Y *= num2;
					list.Add(item);
				}
				((PresentationFrameworkCollection<Point>)(object)val2.Points).Clear();
				foreach (Point item4 in list)
				{
					((PresentationFrameworkCollection<Point>)(object)val2.Points).Add(item4);
				}
			}
			else if (item2 is QuadraticBezierSegment)
			{
				Point val3 = ((QuadraticBezierSegment)item2).Point1;
				val3.X *= num;
				val3.Y *= num2;
				((QuadraticBezierSegment)item2).Point1 = val3;
				val3 = ((QuadraticBezierSegment)item2).Point2;
				val3.X *= num;
				val3.Y *= num2;
				((QuadraticBezierSegment)item2).Point2 = val3;
			}
			else if (item2 is BezierSegment)
			{
				Point val4 = ((BezierSegment)item2).Point1;
				val4.X *= num;
				val4.Y *= num2;
				((BezierSegment)item2).Point1 = val4;
				val4 = ((BezierSegment)item2).Point2;
				val4.X *= num;
				val4.Y *= num2;
				((BezierSegment)item2).Point2 = val4;
				val4 = ((BezierSegment)item2).Point3;
				val4.X *= num;
				val4.Y *= num2;
				((BezierSegment)item2).Point3 = val4;
			}
			else if (item2 is LineSegment)
			{
				Point point = ((LineSegment)item2).Point;
				point.X *= num;
				point.Y *= num2;
				((LineSegment)item2).Point = point;
			}
			else
			{
				if (!(item2 is ArcSegment))
				{
					throw new ArgumentException("Unknown segment type");
				}
				Point point2 = ((ArcSegment)item2).Point;
				point2.X *= num;
				point2.Y *= num2;
				((ArcSegment)item2).Point = point2;
			}
		}
	}
}
