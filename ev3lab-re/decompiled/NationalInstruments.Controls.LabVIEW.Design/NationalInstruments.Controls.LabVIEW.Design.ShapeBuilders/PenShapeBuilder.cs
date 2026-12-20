using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.ShapeBuilders;

public class PenShapeBuilder : ShapeBuilderBase
{
	private Point _lastPoint;

	private Point _lastGeometryOrigin;

	public PenShapeBuilder(XamlElement el)
		: base(el)
	{
		ShapeType = typeof(Path);
		ShapeName = "Pen";
	}

	public override void BeginShape(Point position)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected Obj, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected Obj, but got Unknown
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		Host.CompositionContainer.GetExportedValue<XamlElementFactory>();
		BeginNewShape(typeof(Path));
		InitialPoint = position;
		_lastGeometryOrigin = position;
		PathGeometry val = new PathGeometry();
		PathFigureCollection val2 = new PathFigureCollection();
		PathFigure val3 = new PathFigure();
		val3.StartPoint = new Point(0.0, 0.0);
		LineSegment val4 = new LineSegment();
		val4.Point = new Point(0.0, 0.0);
		((PresentationFrameworkCollection<PathSegment>)(object)val3.Segments).Add((PathSegment)(object)val4);
		((PresentationFrameworkCollection<PathFigure>)(object)val2).Add(val3);
		val.Figures = val2;
		using (IActiveTransaction activeTransaction = CurrentShapeElement.TransactionManager.BeginTransaction("Setup shape", TransactionPurpose.NonUser))
		{
			CurrentShapeElement.SetValueProperty(ShapeBuilderBase.DataIdentifier, val);
			InitializeCommonProperties();
			CurrentShapeElement.SetValueProperty(new PropertyIdentifier("UseAdornerThumbs", typeof(DesignerNodeProperties)), false);
			activeTransaction.Commit();
		}
		_lastPoint = position;
	}

	public override bool EndShape()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		PathEditingUtilities.CommonEndPathBuilding((PathModelElement)CurrentShapeElement, (UIElement)(object)Panel, _lastGeometryOrigin);
		return base.EndShape();
	}

	public override void OnMouseMove(Point position)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected Obj, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		if (!Drawing)
		{
			return;
		}
		position.X -= _lastGeometryOrigin.X;
		position.Y -= _lastGeometryOrigin.Y;
		PathGeometry pg = (PathGeometry)CurrentShapeElement.GetValueProperty(ShapeBuilderBase.DataIdentifier);
		PathGeometry val = ShapeBuilderBase.CopyPathGeometry(pg);
		PathFigureCollection figures = val.Figures;
		PathFigure val2 = ((PresentationFrameworkCollection<PathFigure>)(object)figures)[0];
		LineSegment val3 = new LineSegment();
		val3.Point = position;
		((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).Add((PathSegment)(object)val3);
		using IActiveTransaction activeTransaction = CurrentShapeElement.TransactionManager.BeginTransaction("Update pen shape", TransactionPurpose.NonUser);
		using (IActiveTransaction activeTransaction2 = CurrentShapeElement.TransactionManager.BeginTransaction("Update pen shape", TransactionPurpose.NonUser))
		{
			CurrentShapeElement.SetValueProperty(ShapeBuilderBase.DataIdentifier, val);
			activeTransaction2.Commit();
		}
		activeTransaction.Commit();
	}
}
