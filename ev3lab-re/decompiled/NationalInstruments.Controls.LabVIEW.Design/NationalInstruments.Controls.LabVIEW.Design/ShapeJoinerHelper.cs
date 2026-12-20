using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.Controls.LabVIEW.Design.ShapeBuilders;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design;

public sealed class ShapeJoinerHelper
{
	private const double IconProximity = 0.5;

	private const double PanelProximity = 6.0;

	private static readonly PropertyIdentifier _strokeIdentifier = new PropertyIdentifier("Stroke", null);

	private static readonly PropertyIdentifier _strokeThicknessIdentifier = new PropertyIdentifier("StrokeThickness", null);

	private static readonly PropertyIdentifier _fillIdentifier = new PropertyIdentifier("Fill", null);

	private static readonly PropertyIdentifier _dataIdentifier = new PropertyIdentifier("Data", null);

	private ShapeJoinerHelper()
	{
	}

	private static double Distance(Point p1, Point p2)
	{
		return Math.Sqrt((p1.X - p2.X) * (p1.X - p2.X) + (p1.Y - p2.Y) * (p1.Y - p2.Y));
	}

	private static FrameworkElement SkipGrid(FrameworkElement element)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		FrameworkElement result = element;
		if (element is Grid)
		{
			Grid val = (Grid)(object)((element is Grid) ? element : null);
			if (((PresentationFrameworkCollection<UIElement>)(object)((Panel)val).Children).Count == 1)
			{
				result = (FrameworkElement)((PresentationFrameworkCollection<UIElement>)(object)((Panel)val).Children)[0];
			}
		}
		return result;
	}

	private static Point GetShapeEndPoint(FrameworkElement f, Panel parent)
	{
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		Path val = (Path)(object)((f is Path) ? f : null);
		if (val != null)
		{
			Geometry data = val.Data;
			PathGeometry val2 = (PathGeometry)(object)((data is PathGeometry) ? data : null);
			Point val3 = new Point(0.0, 0.0);
			PathSegment val4 = null;
			PathFigureCollection figures = val2.Figures;
			if (((PresentationFrameworkCollection<PathFigure>)(object)figures).Count > 0)
			{
				PathFigure val5 = ((PresentationFrameworkCollection<PathFigure>)(object)figures)[((PresentationFrameworkCollection<PathFigure>)(object)figures).Count - 1];
				if (((PresentationFrameworkCollection<PathSegment>)(object)val5.Segments).Count > 0)
				{
					val4 = ((PresentationFrameworkCollection<PathSegment>)(object)val5.Segments)[((PresentationFrameworkCollection<PathSegment>)(object)val5.Segments).Count - 1];
				}
			}
			if (val4 != null)
			{
				if (val4 is LineSegment)
				{
					val3 = ((LineSegment)val4).Point;
				}
				else if (val4 is BezierSegment)
				{
					val3 = ((BezierSegment)val4).Point3;
				}
				else if (val4 is QuadraticBezierSegment)
				{
					val3 = ((QuadraticBezierSegment)val4).Point2;
				}
				else if (val4 is ArcSegment)
				{
					val3 = ((ArcSegment)val4).Point;
				}
				val3 = ((GeneralTransform)((Shape)val).GeometryTransform).Transform(val3);
				val3 = ((UIElement)(object)f).TransformToAncestor((UIElement)(object)parent).Transform(val3);
			}
			return val3;
		}
		LVArc lVArc = f as LVArc;
		return ((UIElement)(object)lVArc).TransformToAncestor((UIElement)(object)parent).Transform(lVArc.EndPoint);
	}

	private static Point GetShapeStartPoint(FrameworkElement f, Panel parent)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		Path val = (Path)(object)((f is Path) ? f : null);
		if (val != null)
		{
			Geometry data = val.Data;
			PathGeometry val2 = (PathGeometry)(object)((data is PathGeometry) ? data : null);
			PathFigureCollection figures = val2.Figures;
			Point startPoint = ((PresentationFrameworkCollection<PathFigure>)(object)figures)[0].StartPoint;
			startPoint = ((GeneralTransform)((Shape)val).GeometryTransform).Transform(startPoint);
			return ((UIElement)(object)f).TransformToAncestor((UIElement)(object)parent).Transform(startPoint);
		}
		LVArc lVArc = f as LVArc;
		return ((UIElement)(object)lVArc).TransformToAncestor((UIElement)(object)parent).Transform(lVArc.StartPoint);
	}

	private static bool FindOtherShape(Panel parent, Point p, FrameworkElement exclude, out UIElementModel found, out bool foundAtEnd)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected Obj, but got Unknown
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected Obj, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected Obj, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected Obj, but got Unknown
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		found = null;
		foundAtEnd = false;
		foreach (FrameworkElement item in (PresentationFrameworkCollection<UIElement>)(object)parent.Children)
		{
			FrameworkElement val = item;
			FrameworkElement val2 = val;
			if (((object)val2).Equals((object?)exclude))
			{
				continue;
			}
			val2 = SkipGrid(val);
			if (!CanBeJoined(val2) || (!(val2 is Path) && !(val2 is LVArc)))
			{
				continue;
			}
			PathGeometry val4;
			if (val2 is Path)
			{
				Path val3 = (Path)val2;
				val4 = (PathGeometry)val3.Data;
			}
			else
			{
				LVArc lVArc = (LVArc)(object)val2;
				val4 = (PathGeometry)lVArc.Data;
			}
			if (val4 == null)
			{
				continue;
			}
			PathFigureCollection figures = val4.Figures;
			if (((PresentationFrameworkCollection<PathFigure>)(object)figures).Count > 0)
			{
				PathFigure val5 = ((PresentationFrameworkCollection<PathFigure>)(object)figures)[((PresentationFrameworkCollection<PathFigure>)(object)figures).Count - 1];
				if (val5.IsClosed)
				{
					continue;
				}
				Point shapeStartPoint = GetShapeStartPoint(val2, parent);
				if (Distance(p, shapeStartPoint) < GetProximity(parent))
				{
					found = (UIElementModel)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)val2);
					foundAtEnd = false;
					return true;
				}
			}
			Point shapeEndPoint = GetShapeEndPoint(val2, parent);
			if (Distance(p, shapeEndPoint) < GetProximity(parent))
			{
				found = (UIElementModel)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)val2);
				foundAtEnd = true;
				return true;
			}
		}
		return false;
	}

	private static void ReverseDirection(XamlElement dp)
	{
		using IActiveTransaction activeTransaction = dp.TransactionManager.BeginTransaction("Extend shape", TransactionPurpose.NonUser);
		if ((object)dp.ReflectedType == typeof(Path))
		{
			ReversePathDirection(dp);
		}
		else
		{
			ReverseArcDirection(dp);
		}
		activeTransaction.Commit();
	}

	private static void ReverseArcDirection(XamlElement dp)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected Obj, but got Unknown
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		PathGeometry pg = (PathGeometry)dp.GetValueProperty(_dataIdentifier);
		PathGeometry val = ShapeBuilderBase.CopyPathGeometry(pg);
		PathFigureCollection figures = val.Figures;
		ArcSegment val2 = (ArcSegment)((PresentationFrameworkCollection<PathSegment>)(object)((PresentationFrameworkCollection<PathFigure>)(object)figures)[0].Segments)[0];
		Point startPoint = ((PresentationFrameworkCollection<PathFigure>)(object)figures)[0].StartPoint;
		((PresentationFrameworkCollection<PathFigure>)(object)figures)[0].StartPoint = val2.Point;
		val2.Point = startPoint;
		if ((int)val2.SweepDirection == 0)
		{
			val2.SweepDirection = (SweepDirection)1;
		}
		else
		{
			val2.SweepDirection = (SweepDirection)0;
		}
		if (((PresentationFrameworkCollection<PathSegment>)(object)((PresentationFrameworkCollection<PathFigure>)(object)figures)[0].Segments).Count > 2)
		{
			LineSegment val3 = (LineSegment)((PresentationFrameworkCollection<PathSegment>)(object)((PresentationFrameworkCollection<PathFigure>)(object)figures)[0].Segments)[2];
			val3.Point = startPoint;
		}
		dp.SetValueProperty(_dataIdentifier, val);
	}

	private static void ReversePathDirection(XamlElement dp)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected Obj, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Expected Obj, but got Unknown
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		PathGeometry pg = (PathGeometry)dp.GetValueProperty(_dataIdentifier);
		PathGeometry val = ShapeBuilderBase.CopyPathGeometry(pg);
		PathFigureCollection figures = val.Figures;
		foreach (PathFigure item in (PresentationFrameworkCollection<PathFigure>)(object)figures)
		{
			Point val2 = item.StartPoint;
			foreach (PathSegment item2 in (PresentationFrameworkCollection<PathSegment>)(object)item.Segments)
			{
				Point val3 = val2;
				if (item2 is LineSegment)
				{
					val2 = ((LineSegment)item2).Point;
					((LineSegment)item2).Point = val3;
				}
				else if (item2 is BezierSegment)
				{
					BezierSegment val4 = (BezierSegment)item2;
					val2 = val4.Point3;
					Point point = val4.Point1;
					val4.Point1 = val4.Point2;
					val4.Point2 = point;
					((BezierSegment)item2).Point3 = val3;
				}
				else if (item2 is QuadraticBezierSegment)
				{
					val2 = ((QuadraticBezierSegment)item2).Point2;
					((QuadraticBezierSegment)item2).Point2 = val3;
				}
				else if (item2 is ArcSegment)
				{
					val2 = ((ArcSegment)item2).Point;
					ArcSegment val5 = (ArcSegment)item2;
					val5.Point = val3;
					if ((int)val5.SweepDirection == 0)
					{
						val5.SweepDirection = (SweepDirection)1;
					}
					else
					{
						val5.SweepDirection = (SweepDirection)0;
					}
				}
			}
			item.StartPoint = val2;
		}
		int count = ((PresentationFrameworkCollection<PathFigure>)(object)figures).Count;
		for (int i = 0; i < count; i++)
		{
			int count2 = ((PresentationFrameworkCollection<PathSegment>)(object)((PresentationFrameworkCollection<PathFigure>)(object)figures)[i].Segments).Count;
			List<PathSegment> list = new List<PathSegment>();
			for (int num = count2 - 1; num >= 0; num--)
			{
				list.Insert(0, ((PresentationFrameworkCollection<PathSegment>)(object)((PresentationFrameworkCollection<PathFigure>)(object)figures)[i].Segments)[num]);
				((PresentationFrameworkCollection<PathSegment>)(object)((PresentationFrameworkCollection<PathFigure>)(object)figures)[i].Segments).RemoveAt(num);
			}
			for (int j = 0; j < count2 / 2; j++)
			{
				PathSegment value = list[j];
				list[j] = list[count2 - j - 1];
				list[count2 - j - 1] = value;
			}
			for (int k = 0; k < count2; k++)
			{
				((PresentationFrameworkCollection<PathSegment>)(object)((PresentationFrameworkCollection<PathFigure>)(object)figures)[i].Segments).Add(list[k]);
			}
		}
		for (int l = 0; l < count / 2; l++)
		{
			PathFigure val6 = ((PresentationFrameworkCollection<PathFigure>)(object)figures)[l];
			((PresentationFrameworkCollection<PathFigure>)(object)figures)[l] = ((PresentationFrameworkCollection<PathFigure>)(object)figures)[count - l - 1];
			((PresentationFrameworkCollection<PathFigure>)(object)figures)[count - l - 1] = val6;
		}
		dp.SetValueProperty(_dataIdentifier, val);
	}

	public static double GetProximity(Panel parent)
	{
		return 6.0;
	}

	private static UIElementModel ConvertArcToPath(UIElementModel shape1)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected Obj, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected Obj, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected Obj, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected Obj, but got Unknown
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected Obj, but got Unknown
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Expected Obj, but got Unknown
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Expected Obj, but got Unknown
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		PathGeometry val = (PathGeometry)shape1.GetValueProperty(_dataIdentifier);
		XamlElementFactory exportedValue = shape1.Host.CompositionContainer.GetExportedValue<XamlElementFactory>();
		PathModelElement pathModelElement = (PathModelElement)exportedValue.FromType(typeof(Path), new object[0]);
		PathGeometry val2 = new PathGeometry();
		PathFigureCollection val3 = new PathFigureCollection();
		foreach (PathFigure item in (PresentationFrameworkCollection<PathFigure>)(object)val.Figures)
		{
			PathFigure val4 = new PathFigure();
			val4.StartPoint = item.StartPoint;
			val4.IsClosed = item.IsClosed;
			foreach (PathSegment item2 in (PresentationFrameworkCollection<PathSegment>)(object)item.Segments)
			{
				if (item2 is LineSegment)
				{
					LineSegment val5 = new LineSegment();
					val5.Point = ((LineSegment)item2).Point;
					((PresentationFrameworkCollection<PathSegment>)(object)val4.Segments).Add((PathSegment)(object)val5);
				}
				else if (item2 is QuadraticBezierSegment)
				{
					QuadraticBezierSegment val6 = new QuadraticBezierSegment();
					val6.Point1 = ((QuadraticBezierSegment)item2).Point1;
					val6.Point2 = ((QuadraticBezierSegment)item2).Point2;
					((PresentationFrameworkCollection<PathSegment>)(object)val4.Segments).Add((PathSegment)(object)val6);
				}
				else if (item2 is BezierSegment)
				{
					BezierSegment val7 = new BezierSegment();
					val7.Point1 = ((BezierSegment)item2).Point1;
					val7.Point2 = ((BezierSegment)item2).Point2;
					val7.Point3 = ((BezierSegment)item2).Point3;
					((PresentationFrameworkCollection<PathSegment>)(object)val4.Segments).Add((PathSegment)(object)val7);
				}
				else if (item2 is ArcSegment)
				{
					ArcSegment val8 = new ArcSegment();
					val8.Point = ((ArcSegment)item2).Point;
					val8.SweepDirection = ((ArcSegment)item2).SweepDirection;
					val8.Size = ((ArcSegment)item2).Size;
					val8.IsLargeArc = ((ArcSegment)item2).IsLargeArc;
					val8.RotationAngle = ((ArcSegment)item2).RotationAngle;
					((PresentationFrameworkCollection<PathSegment>)(object)val4.Segments).Add((PathSegment)(object)val8);
				}
			}
			((PresentationFrameworkCollection<PathFigure>)(object)val3).Add(val4);
		}
		val2.Figures = val3;
		pathModelElement.SetValueProperty(_dataIdentifier, val2);
		pathModelElement.SetValueProperty(_strokeIdentifier, shape1.GetValueProperty(_strokeIdentifier));
		pathModelElement.SetValueProperty(_strokeThicknessIdentifier, shape1.GetValueProperty(_strokeThicknessIdentifier));
		pathModelElement.SetValueProperty(_fillIdentifier, shape1.GetValueProperty(_fillIdentifier));
		pathModelElement.SetValueProperty(PropertyIdentifier.DataContext, shape1.GetValueProperty(PropertyIdentifier.DataContext), useTransactions: false);
		XamlElement xamlElement = (XamlElement)shape1.Parent;
		Point childPosition = (xamlElement as IChildPositioner).GetChildPosition(shape1);
		(xamlElement as IChildPositioner).SetChildLeftPosition(pathModelElement, childPosition.X);
		(xamlElement as IChildPositioner).SetChildTopPosition(pathModelElement, childPosition.Y);
		PathGeometry val9 = PathEditingUtilities.CopyPathGeometry(val2);
		Rect bounds = ((Geometry)val9).Bounds;
		bounds.X = shape1.Left;
		bounds.Y = shape1.Top;
		PathEditingUtilities.UpdatePathBounds(pathModelElement, bounds);
		return pathModelElement;
	}

	private static void TransformForExtending(FrameworkElement srcShape, PathGeometry geometry, FrameworkElement destShape, Panel parent)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Obj, but got Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected Obj, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected Obj, but got Unknown
		GeneralTransform geometryTransform;
		GeneralTransform transform;
		if ((object)((object)srcShape).GetType() == typeof(LVArc))
		{
			LVArc lVArc = (LVArc)(object)srcShape;
			Path val = (Path)((ContentControl)lVArc).Content;
			geometryTransform = (GeneralTransform)(object)((Shape)val).GeometryTransform;
			transform = ((UIElement)(object)lVArc).TransformToAncestor((UIElement)(object)parent);
		}
		else
		{
			Path val2 = (Path)srcShape;
			transform = ((UIElement)(object)val2).TransformToAncestor((UIElement)(object)parent);
			geometryTransform = (GeneralTransform)(object)((Shape)val2).GeometryTransform;
		}
		GeneralTransform transform2;
		GeneralTransform transform3;
		if ((object)((object)destShape).GetType() == typeof(LVArc))
		{
			LVArc lVArc2 = (LVArc)(object)destShape;
			Path val3 = (Path)((ContentControl)lVArc2).Content;
			transform2 = (GeneralTransform)(object)((Shape)val3).GeometryTransform;
			transform3 = ((UIElement)(object)lVArc2).TransformToAncestor((UIElement)(object)parent);
		}
		else
		{
			Path val4 = (Path)destShape;
			transform3 = ((UIElement)(object)parent).TransformToDescendant((UIElement)(object)val4);
			transform2 = ((GeneralTransform)((Shape)val4).GeometryTransform).Inverse;
		}
		PathEditingUtilities.TransformGeometry(geometry, geometryTransform);
		PathEditingUtilities.TransformGeometry(geometry, transform);
		PathEditingUtilities.TransformGeometry(geometry, transform3);
		PathEditingUtilities.TransformGeometry(geometry, transform2);
	}

	private static UIElementModel ExtendShape(UIElementModel shape1, UIElementModel shape2, Panel parent)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Expected Obj, but got Unknown
		//IL_0119: Expected Obj, but got Unknown
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected Obj, but got Unknown
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Expected Obj, but got Unknown
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Expected Obj, but got Unknown
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Expected Obj, but got Unknown
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Expected Obj, but got Unknown
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Expected Obj, but got Unknown
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Expected Obj, but got Unknown
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		UIElementModel result = shape1;
		PathGeometry pg = (PathGeometry)shape1.GetValueProperty(_dataIdentifier);
		PathGeometry val = ShapeBuilderBase.CopyPathGeometry(pg);
		PathGeometry pg2 = (PathGeometry)shape2.GetValueProperty(_dataIdentifier);
		pg2 = ShapeBuilderBase.CopyPathGeometry(pg2);
		PathFigureCollection figures = val.Figures;
		if (((PresentationFrameworkCollection<PathFigure>)(object)figures).Count == 0)
		{
			return result;
		}
		PathFigure val2 = ((PresentationFrameworkCollection<PathFigure>)(object)figures)[((PresentationFrameworkCollection<PathFigure>)(object)figures).Count - 1];
		if ((object)shape1.ReflectedType == typeof(LVArc) && ((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).Count > 2)
		{
			((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).RemoveAt(2);
			((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).RemoveAt(1);
		}
		bool flag = false;
		if ((object)shape1.ReflectedType == typeof(LVArc))
		{
			shape1 = ConvertArcToPath(shape1);
			pg = (PathGeometry)shape1.GetValueProperty(_dataIdentifier);
			val = ShapeBuilderBase.CopyPathGeometry(pg);
			figures = val.Figures;
			val2 = ((PresentationFrameworkCollection<PathFigure>)(object)figures)[((PresentationFrameworkCollection<PathFigure>)(object)figures).Count - 1];
			((PresentationFrameworkCollection<UIElement>)(object)parent.Children).Add((UIElement)(FrameworkElement)shape1.ProxiedObject);
			flag = true;
			result = shape1;
		}
		TransformForExtending((FrameworkElement)shape2.ProxiedObject, pg2, (FrameworkElement)shape1.ProxiedObject, parent);
		if (flag)
		{
			((PresentationFrameworkCollection<UIElement>)(object)parent.Children).Remove((UIElement)(FrameworkElement)shape1.ProxiedObject);
		}
		PathFigureCollection figures2 = pg2.Figures;
		foreach (PathFigure item in (PresentationFrameworkCollection<PathFigure>)(object)figures2)
		{
			foreach (PathSegment item2 in (PresentationFrameworkCollection<PathSegment>)(object)item.Segments)
			{
				PathSegment val3 = null;
				if (item2 is LineSegment)
				{
					Point point = ((LineSegment)item2).Point;
					LineSegment val4 = new LineSegment();
					val4.Point = point;
					val3 = (PathSegment)(object)val4;
				}
				else if (item2 is BezierSegment)
				{
					Point point2 = ((BezierSegment)item2).Point3;
					BezierSegment val5 = new BezierSegment();
					val5.Point3 = point2;
					point2 = ((BezierSegment)item2).Point2;
					val5.Point2 = point2;
					point2 = ((BezierSegment)item2).Point1;
					val5.Point1 = point2;
					val3 = (PathSegment)(object)val5;
				}
				else if (item2 is QuadraticBezierSegment)
				{
					Point point3 = ((QuadraticBezierSegment)item2).Point2;
					QuadraticBezierSegment val6 = new QuadraticBezierSegment();
					val6.Point2 = point3;
					point3 = ((QuadraticBezierSegment)item2).Point1;
					val6.Point1 = point3;
					val3 = (PathSegment)(object)val6;
				}
				else if (item2 is ArcSegment)
				{
					Point point4 = ((ArcSegment)item2).Point;
					ArcSegment val7 = new ArcSegment();
					val7.Point = point4;
					val7.SweepDirection = ((ArcSegment)item2).SweepDirection;
					val7.Size = ((ArcSegment)item2).Size;
					val7.IsLargeArc = ((ArcSegment)item2).IsLargeArc;
					val7.RotationAngle = ((ArcSegment)item2).RotationAngle;
					val3 = (PathSegment)(object)val7;
				}
				if (val3 != null)
				{
					((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).Add(val3);
				}
			}
		}
		shape1.SetValueProperty(_dataIdentifier, val);
		return result;
	}

	public static void PossiblyCloseShape(Panel parent, XamlElement shape)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		PathGeometry pg = (PathGeometry)shape.GetValueProperty(_dataIdentifier);
		PathGeometry val = ShapeBuilderBase.CopyPathGeometry(pg);
		PathFigureCollection figures = val.Figures;
		Point startPoint = ((PresentationFrameworkCollection<PathFigure>)(object)figures)[0].StartPoint;
		Point p = default;
		if (((PresentationFrameworkCollection<PathFigure>)(object)figures).Count == 0)
		{
			return;
		}
		PathFigure val2 = ((PresentationFrameworkCollection<PathFigure>)(object)figures)[((PresentationFrameworkCollection<PathFigure>)(object)figures).Count - 1];
		if (((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).Count == 0)
		{
			return;
		}
		PathSegment val3 = ((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments)[((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).Count - 1];
		if (val3 is LineSegment)
		{
			p = ((LineSegment)val3).Point;
		}
		else if (val3 is BezierSegment)
		{
			p = ((BezierSegment)val3).Point3;
		}
		else if (val3 is QuadraticBezierSegment)
		{
			p = ((QuadraticBezierSegment)val3).Point2;
		}
		else if (val3 is ArcSegment)
		{
			p = ((ArcSegment)val3).Point;
		}
		if (!(Distance(startPoint, p) < GetProximity(parent)))
		{
			return;
		}
		using IActiveTransaction activeTransaction = shape.TransactionManager.BeginTransaction("Extend shape", TransactionPurpose.NonUser);
		val2.IsClosed = true;
		shape.SetValueProperty(_dataIdentifier, val);
		activeTransaction.Commit();
	}

	private static UIElementModel ReorganizeShapes(UIElementModel first, UIElementModel second, Panel parent)
	{
		Element element = null;
		UIElementModel uIElementModel;
		using (IActiveTransaction activeTransaction = first.TransactionManager.BeginTransaction("Extend shape", TransactionPurpose.NonUser))
		{
			uIElementModel = ExtendShape(first, second, parent);
			activeTransaction.Commit();
		}
		using (IActiveTransaction activeTransaction2 = first.TransactionManager.BeginTransaction("Remove old shape", TransactionPurpose.NonUser))
		{
			RemoveShape(second, parent);
			if (!uIElementModel.Equals(first))
			{
				element = first.Parent;
				RemoveShape(first, parent);
			}
			activeTransaction2.Commit();
		}
		if (element != null)
		{
			using IActiveTransaction activeTransaction3 = element.TransactionManager.BeginTransaction("Reparent shape", TransactionPurpose.NonUser);
			element.Children.Add(uIElementModel);
			activeTransaction3.Commit();
		}
		using IActiveTransaction activeTransaction4 = ((element != null) ? element : first).TransactionManager.BeginTransaction("Close shape", TransactionPurpose.NonUser);
		PossiblyCloseShape(parent, uIElementModel);
		activeTransaction4.Commit();
		return uIElementModel;
	}

	private static void RemoveShape(XamlElement shape, Panel parent)
	{
		shape.Parent.Children.Remove(shape);
		shape.UnregisterName((FrameworkElement)(object)parent);
		UIElement val = (UIElement)(object)DesignerEditControl.GetDesigner((DependencyObject)(object)parent).TryGetVisualForModel(shape);
		if (((PresentationFrameworkCollection<UIElement>)(object)parent.Children).Contains(val))
		{
			((PresentationFrameworkCollection<UIElement>)(object)parent.Children).Remove(val);
		}
	}

	private static bool CanBeJoined(FrameworkElement f)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected Obj, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		f = SkipGrid(f);
		if (f is Path || f is LVArc)
		{
			PathGeometry val2;
			if (f is Path)
			{
				Path val = (Path)f;
				val2 = (PathGeometry)val.Data;
			}
			else
			{
				LVArc lVArc = (LVArc)(object)f;
				val2 = (PathGeometry)lVArc.Data;
			}
			if (val2 != null)
			{
				if (((PresentationFrameworkCollection<PathFigure>)(object)val2.Figures).Count > 1)
				{
					return false;
				}
				PathFigure val3 = null;
				if (((PresentationFrameworkCollection<PathFigure>)(object)val2.Figures).Count > 0)
				{
					val3 = ((PresentationFrameworkCollection<PathFigure>)(object)val2.Figures)[0];
				}
				if (val3 != null)
				{
					if (val3.IsClosed)
					{
						goto IL_00c2;
					}
					if (((PresentationFrameworkCollection<PathSegment>)(object)val3.Segments).Count > 0)
					{
						Point startPoint = val3.StartPoint;
						if (startPoint.Equals(PathHelpers.GetEndOfSegment(((PresentationFrameworkCollection<PathSegment>)(object)val3.Segments)[((PresentationFrameworkCollection<PathSegment>)(object)val3.Segments).Count - 1])))
						{
							goto IL_00c2;
						}
					}
				}
			}
			return true;
		}
		return false;
		IL_00c2:
		return false;
	}

	public static XamlElement PossiblyJoinShapes(UIElementModel currentShapeElement, Panel parent, Point startPoint, Point endPoint)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Expected Obj, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected Obj, but got Unknown
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Expected Obj, but got Unknown
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected Obj, but got Unknown
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Expected Obj, but got Unknown
		FrameworkElement f = DesignerEditControl.GetDesigner((DependencyObject)(object)parent).TryGetVisualForModel(currentShapeElement);
		if (!CanBeJoined(f))
		{
			return currentShapeElement;
		}
		((UIElement)parent).UpdateLayout();
		using IActiveTransaction activeTransaction = currentShapeElement.TransactionManager.BeginTransaction("Extend shape", TransactionPurpose.NonUser);
		FrameworkElement val = DesignerEditControl.GetDesigner((DependencyObject)(object)parent).TryGetVisualForModel(currentShapeElement);
		bool flag = false;
		if (FindOtherShape(parent, startPoint, val, out var found, out var foundAtEnd) && !found.Equals(currentShapeElement))
		{
			flag = true;
			val = SkipGrid(val);
			if (val is Path)
			{
				PathEditingUtilities.ConvertPathToNoStretch((Path)val);
			}
			if (foundAtEnd)
			{
				FrameworkElement element = DesignerEditControl.GetDesigner((DependencyObject)(object)parent).TryGetVisualForModel(found);
				element = SkipGrid(element);
				if (element is Path)
				{
					PathEditingUtilities.ConvertPathToNoStretch((Path)element);
				}
				using IActiveTransaction activeTransaction2 = currentShapeElement.TransactionManager.BeginTransaction("reversing", TransactionPurpose.NonUser);
				currentShapeElement = ReorganizeShapes(found, currentShapeElement, parent);
				activeTransaction2.Commit();
			}
			else
			{
				using IActiveTransaction activeTransaction3 = currentShapeElement.TransactionManager.BeginTransaction("reversing", TransactionPurpose.NonUser);
				ReverseDirection(currentShapeElement);
				currentShapeElement = ReorganizeShapes(currentShapeElement, found, parent);
				activeTransaction3.Commit();
			}
		}
		val = DesignerEditControl.GetDesigner((DependencyObject)(object)parent).TryGetVisualForModel(currentShapeElement);
		if (FindOtherShape(parent, endPoint, val, out found, out foundAtEnd) && !found.Equals(currentShapeElement))
		{
			flag = true;
			val = SkipGrid(val);
			if (val is Path)
			{
				PathEditingUtilities.ConvertPathToNoStretch((Path)val);
			}
			if (foundAtEnd)
			{
				FrameworkElement element2 = DesignerEditControl.GetDesigner((DependencyObject)(object)parent).TryGetVisualForModel(found);
				element2 = SkipGrid(element2);
				if (element2 is Path)
				{
					PathEditingUtilities.ConvertPathToNoStretch((Path)element2);
				}
				using IActiveTransaction activeTransaction4 = currentShapeElement.TransactionManager.BeginTransaction("reversing", TransactionPurpose.NonUser);
				ReverseDirection(currentShapeElement);
				currentShapeElement = ReorganizeShapes(found, currentShapeElement, parent);
				activeTransaction4.Commit();
			}
			else
			{
				using IActiveTransaction activeTransaction5 = currentShapeElement.TransactionManager.BeginTransaction("reversing", TransactionPurpose.NonUser);
				currentShapeElement = ReorganizeShapes(currentShapeElement, found, parent);
				activeTransaction5.Commit();
			}
		}
		if (flag)
		{
			val = DesignerEditControl.GetDesigner((DependencyObject)(object)parent).TryGetVisualForModel(currentShapeElement);
			val = SkipGrid(val);
			PathEditingUtilities.ConvertPathToStretch((Path)currentShapeElement.ProxiedObject, (Stretch)1);
		}
		activeTransaction.Commit();
		return currentShapeElement;
	}

	public static bool CompareShapes(XamlElement shape1, XamlElement shape2)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Expected Obj, but got Unknown
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Expected Obj, but got Unknown
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Expected Obj, but got Unknown
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Expected Obj, but got Unknown
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Expected Obj, but got Unknown
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Expected Obj, but got Unknown
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Expected Obj, but got Unknown
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Expected Obj, but got Unknown
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_035b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e8: Expected Obj, but got Unknown
		//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f1: Expected Obj, but got Unknown
		//IL_03f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0403: Unknown result type (might be due to invalid IL or missing references)
		//IL_0408: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0415: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0425: Unknown result type (might be due to invalid IL or missing references)
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0391: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_0440: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03be: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_044b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0450: Unknown result type (might be due to invalid IL or missing references)
		//IL_045b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0460: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_046d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_047d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0482: Unknown result type (might be due to invalid IL or missing references)
		PathGeometry val = (PathGeometry)shape1.GetValueProperty(_dataIdentifier);
		PathGeometry val2 = (PathGeometry)shape2.GetValueProperty(_dataIdentifier);
		if (val == null || val2 == null)
		{
			return false;
		}
		if (((PresentationFrameworkCollection<PathFigure>)(object)val.Figures).Count != ((PresentationFrameworkCollection<PathFigure>)(object)val2.Figures).Count)
		{
			return false;
		}
		int num = 0;
		while (num < ((PresentationFrameworkCollection<PathFigure>)(object)val.Figures).Count)
		{
			PathFigure val3 = ((PresentationFrameworkCollection<PathFigure>)(object)val.Figures)[num];
			PathFigure val4 = ((PresentationFrameworkCollection<PathFigure>)(object)val2.Figures)[num];
			Point startPoint = val3.StartPoint;
			double x = startPoint.X;
			Point startPoint2 = val4.StartPoint;
			if (x == startPoint2.X)
			{
				Point startPoint3 = val3.StartPoint;
				double y = startPoint3.Y;
				Point startPoint4 = val4.StartPoint;
				if (y == startPoint4.Y && ((PresentationFrameworkCollection<PathSegment>)(object)val3.Segments).Count == ((PresentationFrameworkCollection<PathSegment>)(object)val4.Segments).Count)
				{
					for (int i = 0; i < ((PresentationFrameworkCollection<PathSegment>)(object)val3.Segments).Count; i++)
					{
						if ((object)((object)((PresentationFrameworkCollection<PathSegment>)(object)val3.Segments)[i]).GetType() != ((object)((PresentationFrameworkCollection<PathSegment>)(object)val4.Segments)[i]).GetType())
						{
							return false;
						}
						PathSegment val5 = ((PresentationFrameworkCollection<PathSegment>)(object)val3.Segments)[i];
						PathSegment val6 = ((PresentationFrameworkCollection<PathSegment>)(object)val4.Segments)[i];
						if (val5 is LineSegment)
						{
							LineSegment val7 = (LineSegment)val5;
							LineSegment val8 = (LineSegment)val6;
							Point point = val7.Point;
							double x2 = point.X;
							Point point2 = val8.Point;
							if (x2 == point2.X)
							{
								Point point3 = val7.Point;
								double y2 = point3.Y;
								Point point4 = val8.Point;
								if (y2 == point4.Y)
								{
									continue;
								}
							}
							return false;
						}
						if (val5 is PolyLineSegment)
						{
							PolyLineSegment val9 = (PolyLineSegment)val5;
							PolyLineSegment val10 = (PolyLineSegment)val6;
							if (((PresentationFrameworkCollection<Point>)(object)val9.Points).Count != ((PresentationFrameworkCollection<Point>)(object)val10.Points).Count)
							{
								return false;
							}
							int num2 = 0;
							while (num2 < ((PresentationFrameworkCollection<Point>)(object)val9.Points).Count)
							{
								Point val11 = ((PresentationFrameworkCollection<Point>)(object)val9.Points)[num2];
								double x3 = val11.X;
								Point val12 = ((PresentationFrameworkCollection<Point>)(object)val10.Points)[num2];
								if (x3 == val12.X)
								{
									Point val13 = ((PresentationFrameworkCollection<Point>)(object)val9.Points)[num2];
									double y3 = val13.Y;
									Point val14 = ((PresentationFrameworkCollection<Point>)(object)val10.Points)[num2];
									if (y3 == val14.Y)
									{
										num2++;
										continue;
									}
								}
								return false;
							}
							continue;
						}
						if (val5 is BezierSegment)
						{
							BezierSegment val15 = (BezierSegment)val5;
							BezierSegment val16 = (BezierSegment)val6;
							Point point5 = val15.Point1;
							double x4 = point5.X;
							Point point6 = val16.Point1;
							if (x4 == point6.X)
							{
								Point point7 = val15.Point1;
								double y4 = point7.Y;
								Point point8 = val16.Point1;
								if (y4 == point8.Y)
								{
									Point point9 = val15.Point2;
									double x5 = point9.X;
									Point point10 = val16.Point2;
									if (x5 == point10.X)
									{
										Point point11 = val15.Point2;
										double y5 = point11.Y;
										Point point12 = val16.Point2;
										if (y5 == point12.Y)
										{
											Point point13 = val15.Point3;
											double x6 = point13.X;
											Point point14 = val16.Point3;
											if (x6 == point14.X)
											{
												Point point15 = val15.Point3;
												double y6 = point15.Y;
												Point point16 = val16.Point3;
												if (y6 == point16.Y)
												{
													continue;
												}
											}
											return false;
										}
									}
									return false;
								}
							}
							return false;
						}
						if (val5 is QuadraticBezierSegment)
						{
							QuadraticBezierSegment val17 = (QuadraticBezierSegment)val5;
							QuadraticBezierSegment val18 = (QuadraticBezierSegment)val6;
							Point point17 = val17.Point1;
							double x7 = point17.X;
							Point point18 = val18.Point1;
							if (x7 == point18.X)
							{
								Point point19 = val17.Point1;
								double y7 = point19.Y;
								Point point20 = val18.Point1;
								if (y7 == point20.Y)
								{
									Point point21 = val17.Point2;
									double x8 = point21.X;
									Point point22 = val18.Point2;
									if (x8 == point22.X)
									{
										Point point23 = val17.Point2;
										double y8 = point23.Y;
										Point point24 = val18.Point2;
										if (y8 == point24.Y)
										{
											continue;
										}
									}
									return false;
								}
							}
							return false;
						}
						if (!(val5 is ArcSegment))
						{
							continue;
						}
						ArcSegment val19 = (ArcSegment)val5;
						ArcSegment val20 = (ArcSegment)val6;
						Point point25 = val19.Point;
						double x9 = point25.X;
						Point point26 = val20.Point;
						if (x9 == point26.X)
						{
							Point point27 = val19.Point;
							double y9 = point27.Y;
							Point point28 = val20.Point;
							if (y9 == point28.Y)
							{
								if (val19.SweepDirection != val20.SweepDirection)
								{
									return false;
								}
								Size size = val19.Size;
								double width = size.Width;
								Size size2 = val20.Size;
								if (width == size2.Width)
								{
									Size size3 = val19.Size;
									double height = size3.Height;
									Size size4 = val20.Size;
									if (height == size4.Height)
									{
										if (val19.IsLargeArc != val20.IsLargeArc)
										{
											return false;
										}
										if (val19.RotationAngle != val20.RotationAngle)
										{
											return false;
										}
										continue;
									}
								}
								return false;
							}
						}
						return false;
					}
					num++;
					continue;
				}
			}
			return false;
		}
		return true;
	}
}
