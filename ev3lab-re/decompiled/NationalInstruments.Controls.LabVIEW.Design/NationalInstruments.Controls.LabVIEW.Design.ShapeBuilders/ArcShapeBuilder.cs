using System;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.ShapeBuilders;

public class ArcShapeBuilder : ShapeBuilderBase
{
	private bool _arcing;

	private bool _moved;

	public ArcShapeBuilder(XamlElement el)
		: base(el)
	{
		ShapeType = typeof(ArcSweep);
		ShapeName = "Arc";
	}

	public override string GetHelperText()
	{
		return string.Empty;
	}

	public override void BeginShape(Point position)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected Obj, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		Host.CompositionContainer.GetExportedValue<XamlElementFactory>();
		if (!Drawing)
		{
			Drawing = true;
			BeginNewShape(ShapeType);
			InitialPoint = position;
			PathGeometry val = new PathGeometry();
			PathFigureCollection val2 = new PathFigureCollection();
			PathFigure val3 = new PathFigure();
			val3.StartPoint = default;
			((PresentationFrameworkCollection<PathFigure>)(object)val2).Add(val3);
			val.Figures = val2;
			using IActiveTransaction activeTransaction = CurrentShapeElement.TransactionManager.BeginTransaction("Setup shape", TransactionPurpose.NonUser);
			CurrentShapeElement.SetValueProperty(ShapeBuilderBase.DataIdentifier, val);
			InitializeCommonProperties();
			CurrentShapeElement.SetValueProperty(PropertyIdentifier.Width, 1.0);
			CurrentShapeElement.SetValueProperty(PropertyIdentifier.Height, 1.0);
			activeTransaction.Commit();
		}
	}

	public override bool OnMouseUp(Point position)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (!_arcing)
		{
			UpdateArc(position);
			_arcing = true;
			return false;
		}
		object valueProperty = CurrentShapeElement.GetValueProperty(ShapeBuilderBase.DataIdentifier);
		PathGeometry val = (PathGeometry)((valueProperty is PathGeometry) ? valueProperty : null);
		PathFigureCollection figures = val.Figures;
		PathFigure val2 = ((PresentationFrameworkCollection<PathFigure>)(object)figures)[0];
		if (((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).Count == 0)
		{
			goto IL_007a;
		}
		double x = position.X;
		Point initialPoint = InitialPoint;
		if (x == initialPoint.X)
		{
			double y = position.Y;
			Point initialPoint2 = InitialPoint;
			if (y == initialPoint2.Y)
			{
				goto IL_007a;
			}
		}
		goto IL_00aa;
		IL_007a:
		Point position2 = new Point(position.X + 1.0, position.Y + 1.0);
		UpdateArc(position2);
		goto IL_00aa;
		IL_00aa:
		FinishArc();
		return true;
	}

	public override bool EndShape()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		Drawing = false;
		if (!_moved)
		{
			Point initialPoint = InitialPoint;
			double num = initialPoint.X + 1.0;
			Point initialPoint2 = InitialPoint;
			Point position = new Point(num, initialPoint2.Y + 1.0);
			UpdateArc(position);
		}
		FinishArc();
		return true;
	}

	private Point GetEndPoint()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		double num = (double)CurrentShapeElement.GetValueProperty(PropertyIdentifier.CanvasLeft);
		double num2 = (double)CurrentShapeElement.GetValueProperty(PropertyIdentifier.CanvasTop);
		PathGeometry val = (PathGeometry)CurrentShapeElement.GetValueProperty(ShapeBuilderBase.DataIdentifier);
		PathFigureCollection figures = val.Figures;
		PathFigure val2 = ((PresentationFrameworkCollection<PathFigure>)(object)figures)[0];
		Point point = ((ArcSegment)((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments)[0]).Point;
		point.X += num;
		point.Y += num2;
		return point;
	}

	public override void ShapeFinished()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		CurrentShapeElement = (UIElementModel)ShapeJoinerHelper.PossiblyJoinShapes(CurrentShapeElement, Panel, InitialPoint, GetEndPoint());
		base.ShapeFinished();
	}

	private void FinishArc()
	{
		ActiveTransaction.Commit();
		ActiveTransaction = null;
	}

	public override void OnMouseMove(Point position)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (Drawing)
		{
			_moved = true;
			UpdateArc(position);
		}
	}

	private void UpdateArc(Point position)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected Obj, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected Obj, but got Unknown
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_042c: Unknown result type (might be due to invalid IL or missing references)
		//IL_043f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0459: Unknown result type (might be due to invalid IL or missing references)
		//IL_0475: Unknown result type (might be due to invalid IL or missing references)
		//IL_0482: Unknown result type (might be due to invalid IL or missing references)
		//IL_048b: Unknown result type (might be due to invalid IL or missing references)
		double x = position.X;
		Point initialPoint = InitialPoint;
		position.X = x - initialPoint.X;
		double y = position.Y;
		Point initialPoint2 = InitialPoint;
		position.Y = y - initialPoint2.Y;
		PathGeometry pg = (PathGeometry)CurrentShapeElement.GetValueProperty(ShapeBuilderBase.DataIdentifier);
		PathGeometry val = ShapeBuilderBase.CopyPathGeometry(pg);
		PathFigureCollection figures = val.Figures;
		PathFigure val2 = ((PresentationFrameworkCollection<PathFigure>)(object)figures)[0];
		ArcSegment val3 = new ArcSegment();
		val3.SweepDirection = ((!(position.X < 0.0)) ? SweepDirection.Clockwise : SweepDirection.Counterclockwise);
		if (KeyboardHelpers.IsShiftKeyDown())
		{
			double num = Math.Max(Math.Abs(position.X), Math.Abs(position.Y));
			position.X = ((position.X < 0.0) ? (0.0 - num) : num);
			position.Y = ((position.Y < 0.0) ? (0.0 - num) : num);
		}
		double num2 = Math.Abs(position.X);
		if (num2 == 0.0)
		{
			num2 = 1.0;
		}
		double num3 = Math.Abs(position.Y);
		if (num3 == 0.0)
		{
			num3 = 1.0;
		}
		val3.Size = new Size(num2, num3);
		using IActiveTransaction activeTransaction = CurrentShapeElement.TransactionManager.BeginTransaction("Setup shape", TransactionPurpose.NonUser);
		double num4 = Math.Abs(position.X) * 2.0 + DefaultStrokeThickness;
		double num5 = Math.Abs(position.Y) * 2.0 + DefaultStrokeThickness;
		Point val4;
		Point val5;
		double num6;
		double num7;
		if (position.X > 0.0 && position.Y > 0.0)
		{
			Point initialPoint3 = InitialPoint;
			num6 = initialPoint3.X - position.X;
			Point initialPoint4 = InitialPoint;
			num7 = initialPoint4.Y;
			val4 = new Point(position.X * 2.0, position.Y);
			val5 = new Point(Math.Abs(position.X), 0.0);
		}
		else if (position.X > 0.0)
		{
			Point initialPoint5 = InitialPoint;
			num6 = initialPoint5.X;
			Point initialPoint6 = InitialPoint;
			num7 = initialPoint6.Y + position.Y;
			val4 = new Point(position.X, 0.0);
			val5 = new Point(0.0, Math.Abs(position.Y));
		}
		else if (position.Y > 0.0)
		{
			Point initialPoint7 = InitialPoint;
			num6 = initialPoint7.X + position.X;
			Point initialPoint8 = InitialPoint;
			num7 = initialPoint8.Y;
			val4 = new Point(0.0, position.Y);
			val5 = new Point(Math.Abs(position.X), 0.0);
		}
		else
		{
			Point initialPoint9 = InitialPoint;
			num6 = initialPoint9.X + 2.0 * position.X;
			Point initialPoint10 = InitialPoint;
			num7 = initialPoint10.Y + position.Y;
			val4 = new Point(Math.Abs(position.X), 0.0);
			val5 = new Point(2.0 * Math.Abs(position.X), Math.Abs(position.Y));
		}
		num6 -= DefaultStrokeThickness / 2.0;
		num7 -= DefaultStrokeThickness / 2.0;
		val5 = new Point(val5.X + DefaultStrokeThickness / 2.0, val5.Y + DefaultStrokeThickness / 2.0);
		val4 = new Point(val4.X + DefaultStrokeThickness / 2.0, val4.Y + DefaultStrokeThickness / 2.0);
		CurrentShapeElement.Bounds = new Rect(num6, num7, num4, num5);
		CurrentShapeElement.SetValueProperty(new PropertyIdentifier("StartPoint"), val5);
		CurrentShapeElement.SetValueProperty(new PropertyIdentifier("EndPoint"), val4);
		val2.StartPoint = val5;
		val3.Point = val4;
		if (((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).Count > 0)
		{
			((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).RemoveAt(0);
		}
		((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).Add((PathSegment)(object)val3);
		CurrentShapeElement.SetValueProperty(new PropertyIdentifier("Data"), val);
		activeTransaction.Commit();
	}
}
