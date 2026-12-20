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

public static class PathEditingUtilities
{
	private static readonly PropertyIdentifier _strokeThicknessIdentifer = new PropertyIdentifier("StrokeThickness");

	private static readonly PropertyIdentifier _stretchIdentifier = new PropertyIdentifier("Stretch");

	private static readonly PropertyIdentifier _geometryTransformIdentifier = new PropertyIdentifier("GeometryTransform");

	private static readonly PropertyIdentifier _dataIdentifier = new PropertyIdentifier("Data");

	public static void UpdatePathBounds(PathModelElement element, Rect geometryBounds)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		double num = (double)element.GetValueProperty(_strokeThicknessIdentifer);
		geometryBounds.X -= num / 2.0;
		geometryBounds.Y -= num / 2.0;
		geometryBounds.Width += num;
		geometryBounds.Height += num;
		element.Bounds = geometryBounds;
	}

	public static Rect ComputePathBoundingBox(Shape path, PathGeometry geometry, UIElement forWho)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		PathGeometry val = CopyPathGeometry(geometry);
		Rect bounds = ((Geometry)val).Bounds;
		bounds = ((GeneralTransform)path.GeometryTransform).TransformBounds(bounds);
		GeneralTransform val2 = ((UIElement)(object)path).TransformToAncestor(forWho);
		return val2.TransformBounds(bounds);
	}

	public static PathGeometry CopyPathGeometry(PathGeometry geometry)
	{
		PathGeometryCloner pathGeometryCloner = new PathGeometryCloner();
		return pathGeometryCloner.Clone(geometry);
	}

	public static void ChangeShapeOrigin(PathGeometry geometry, Point newOrigin, Point oldOrigin)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		TranslateTransform val = new TranslateTransform();
		val.X = oldOrigin.X - newOrigin.X;
		val.Y = oldOrigin.Y - newOrigin.Y;
		TransformGeometry(geometry, (GeneralTransform)(object)val);
	}

	public static void TransformGeometry(PathGeometry geometry, GeneralTransform transform)
	{
		PathGeometryTransformer pathGeometryTransformer = new PathGeometryTransformer();
		pathGeometryTransformer.Transform(geometry, transform);
	}

	public static void ConvertPathToStretch(Path path, Stretch stretch)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		PathModelElement pathModelElement = (PathModelElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)path);
		Geometry data = path.Data;
		PathGeometry val = (PathGeometry)(object)((data is PathGeometry) ? data : null);
		if (val == null)
		{
			return;
		}
		using IActiveTransaction activeTransaction = pathModelElement.TransactionManager.BeginTransaction("stretch", TransactionPurpose.NonUser);
		val = CopyPathGeometry(val);
		Rect bounds = ((Geometry)val).Bounds;
		bounds = ((GeneralTransform)((Shape)path).GeometryTransform).TransformBounds(bounds);
		Panel parentPanel = DesignerNodeHelpers.GetParentPanel((DependencyObject)(object)path);
		if (parentPanel != null)
		{
			bounds = ((UIElement)path).TransformToVisual((UIElement)(object)parentPanel).TransformBounds(bounds);
		}
		pathModelElement.SetValueProperty(_stretchIdentifier, stretch);
		UpdatePathBounds(pathModelElement, bounds);
		activeTransaction.Commit();
	}

	public static void ConvertPathToNoStretch(Path path)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		PathModelElement pathModelElement = (PathModelElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)path);
		Geometry data = path.Data;
		PathGeometry val = (PathGeometry)(object)((data is PathGeometry) ? data : null);
		if (val == null)
		{
			return;
		}
		using IActiveTransaction activeTransaction = pathModelElement.TransactionManager.BeginTransaction("unstretch", TransactionPurpose.NonUser);
		Rect bounds = ((Geometry)val).Bounds;
		bounds = ((GeneralTransform)((Shape)path).GeometryTransform).TransformBounds(bounds);
		Panel parentPanel = DesignerNodeHelpers.GetParentPanel((DependencyObject)(object)path);
		if (parentPanel != null)
		{
			bounds = ((UIElement)path).TransformToVisual((UIElement)(object)parentPanel).TransformBounds(bounds);
		}
		val = CopyPathGeometry(val);
		TransformGeometry(val, (GeneralTransform)(object)((Shape)path).GeometryTransform);
		pathModelElement.SetValueProperty(_stretchIdentifier, (object)(Stretch)0);
		pathModelElement.SetValueProperty(_dataIdentifier, val);
		UpdatePathBounds(pathModelElement, bounds);
		activeTransaction.Commit();
	}

	private static void PathBuilderSetPathBounds(PathModelElement element, Rect geometryBounds)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		double num = (double)element.GetValueProperty(_strokeThicknessIdentifer);
		geometryBounds.Width += num;
		geometryBounds.Height += num;
		element.Bounds = geometryBounds;
	}

	public static Point UpdatePathOriginAndPosition(PathModelElement element, DependencyObject panel, PathGeometry geometry, Point lastOrigin)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		using IActiveTransaction activeTransaction = element.TransactionManager.BeginTransaction("update shape", TransactionPurpose.NonUser);
		_ = (Path)DesignerEditControl.GetDesigner(panel).TryGetVisualForModel(element);
		PathGeometry val = CopyPathGeometry(geometry);
		Rect bounds = ((Geometry)val).Bounds;
		TranslateTransform val2 = new TranslateTransform();
		val2.X = 0.0 - bounds.Left;
		val2.Y = 0.0 - bounds.Top;
		TransformGeometry(geometry, (GeneralTransform)(object)val2);
		Point result = ((GeneralTransform)val2).Inverse.Transform(lastOrigin);
		Rect geometryBounds = new Rect(result.X, result.Y, bounds.Width, bounds.Height);
		PathBuilderSetPathBounds(element, geometryBounds);
		activeTransaction.Commit();
		return result;
	}

	public static void CommonEndPathBuilding(PathModelElement element, UIElement panel, Point initialPoint)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		using IActiveTransaction activeTransaction = element.TransactionManager.BeginTransaction("update shape", TransactionPurpose.NonUser);
		Path path = (Path)DesignerEditControl.GetDesigner((DependencyObject)(object)panel).TryGetVisualForModel(element);
		PathGeometry pathGeometry = PathHelpers.GetPathGeometry(path);
		pathGeometry = CopyPathGeometry(pathGeometry);
		Rect val = ComputePathBoundingBox((Shape)(object)path, pathGeometry, panel);
		Point val2 = val.TopLeft();
		if (val2 != initialPoint)
		{
			ChangeShapeOrigin(pathGeometry, val2, initialPoint);
		}
		element.SetValueProperty(new PropertyIdentifier("Stretch"), (object)(Stretch)1);
		UpdatePathBounds(element, val);
		element.SetValueProperty(_dataIdentifier, pathGeometry);
		activeTransaction.Commit();
	}

	public static Point CommonPathDragBoundsUpdate(PathModelElement modelElement, PathGeometry pg, UIElement parent, Point originalOrigin)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		Path path = (Path)DesignerEditControl.GetDesigner((DependencyObject)(object)parent).TryGetVisualForModel(modelElement);
		using IActiveTransaction activeTransaction = modelElement.TransactionManager.BeginTransaction("Update path", TransactionPurpose.NonUser);
		Rect val = ComputePathBoundingBox((Shape)(object)path, pg, parent);
		Point val2 = val.TopLeft();
		if (val2 != originalOrigin)
		{
			ChangeShapeOrigin(pg, val2, originalOrigin);
		}
		UpdatePathBounds(modelElement, val);
		activeTransaction.Commit();
		return val2;
	}
}
