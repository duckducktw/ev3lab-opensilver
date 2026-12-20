using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.Controls.LabVIEW.Design.ShapeBuilders;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

public class PolyBezierAdorner : Adorner, IDesignerToolAdorner, IWeakEventListener
{
	internal class BezierControlGroup
	{
		private int? _bezier1Index;

		private int? _bezier2Index;

		private int _figureIndex;

		private MoveThumb _control1Thumb;

		private MoveThumb _pivotThumb;

		private MoveThumb _control2Thumb;

		private PolyBezierAdorner _fromAdorner;

		private Canvas _connecterCanvas1;

		private Line _controlConnecterLine1;

		private Canvas _connecterCanvas2;

		private Line _controlConnecterLine2;

		private Point _initPoint;

		public BezierControlGroup(int? b1, int? b2, PolyBezierAdorner adorner, int figureIndex)
		{
			_bezier1Index = b1;
			_bezier2Index = b2;
			_figureIndex = figureIndex;
			_fromAdorner = adorner;
			InitPivot();
			if (b1.HasValue)
			{
				InitControl1();
			}
			if (b2.HasValue)
			{
				InitControl2();
			}
		}

		private void InitControl1()
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected Obj, but got Unknown
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Expected Obj, but got Unknown
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Expected Obj, but got Unknown
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Expected Obj, but got Unknown
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Expected Obj, but got Unknown
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Expected Obj, but got Unknown
			_control1Thumb = BuildControlAdorner();
			_fromAdorner.Thumbs.Add((UIElement)(object)_control1Thumb);
			_control1Thumb.DragDelta += Control1DragDelta;
			_control1Thumb.DragStarted += DragStarted;
			_control1Thumb.DragCompleted += DragCompleted;
			_connecterCanvas1 = new Canvas();
			((UIElement)_connecterCanvas1).IsHitTestVisible = false;
			_controlConnecterLine1 = new Line();
			((Shape)_controlConnecterLine1).Stroke = (Brush)new SolidColorBrush(Colors.Black);
			((Shape)_controlConnecterLine1).StrokeThickness = 0.5;
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_connecterCanvas1).Children).Add((UIElement)(object)_controlConnecterLine1);
			_fromAdorner.Thumbs.Insert(0, (UIElement)(object)_connecterCanvas1);
		}

		private void InitControl2()
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected Obj, but got Unknown
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Expected Obj, but got Unknown
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Expected Obj, but got Unknown
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Expected Obj, but got Unknown
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Expected Obj, but got Unknown
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Expected Obj, but got Unknown
			_control2Thumb = BuildControlAdorner();
			_fromAdorner.Thumbs.Add((UIElement)(object)_control2Thumb);
			_control2Thumb.DragDelta += Control2DragDelta;
			_control2Thumb.DragStarted += DragStarted;
			_control2Thumb.DragCompleted += DragCompleted;
			_connecterCanvas2 = new Canvas();
			((UIElement)_connecterCanvas2).IsHitTestVisible = false;
			_controlConnecterLine2 = new Line();
			((Shape)_controlConnecterLine2).Stroke = (Brush)new SolidColorBrush(Colors.Black);
			((Shape)_controlConnecterLine2).StrokeThickness = 0.5;
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_connecterCanvas2).Children).Add((UIElement)(object)_controlConnecterLine2);
			_fromAdorner.Thumbs.Insert(0, (UIElement)(object)_connecterCanvas2);
		}

		private void InitPivot()
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected Obj, but got Unknown
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Expected Obj, but got Unknown
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Expected Obj, but got Unknown
			_pivotThumb = BuildPivotAdorner();
			_fromAdorner.Thumbs.Add((UIElement)(object)_pivotThumb);
			_pivotThumb.DragDelta += PivotDragDelta;
			_pivotThumb.DragStarted += DragStarted;
			_pivotThumb.DragCompleted += DragCompleted;
		}

		public BezierSegment GetBezier1(PathGeometry geometry)
		{
			if (_bezier1Index.HasValue)
			{
				PathSegment val = ((PresentationFrameworkCollection<PathSegment>)(object)((PresentationFrameworkCollection<PathFigure>)(object)geometry.Figures)[_figureIndex].Segments)[_bezier1Index.Value];
				return (BezierSegment)(object)((val is BezierSegment) ? val : null);
			}
			return null;
		}

		public BezierSegment GetBezier2(PathGeometry geometry)
		{
			if (_bezier2Index.HasValue)
			{
				PathSegment val = ((PresentationFrameworkCollection<PathSegment>)(object)((PresentationFrameworkCollection<PathFigure>)(object)geometry.Figures)[_figureIndex].Segments)[_bezier2Index.Value];
				return (BezierSegment)(object)((val is BezierSegment) ? val : null);
			}
			return null;
		}

		public MoveThumb GetControl1Thumb()
		{
			return _control1Thumb;
		}

		public MoveThumb GetControl2Thumb()
		{
			return _control2Thumb;
		}

		public MoveThumb GetPivotThumb()
		{
			return _pivotThumb;
		}

		private static MoveThumb BuildControlAdorner()
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			System.Windows.Input.Cursor hand = Cursors.Hand;
			hand.VerifyArgumentIsNotNull<System.Windows.Input.Cursor>("customizedCursor");
			MoveThumb moveThumb = new MoveThumb(_controlThumbFillColor, _controlThumbStrokeColor);
			moveThumb.HardSelected = true;
			((FrameworkElement)moveThumb).Cursor = hand;
			double height = (((FrameworkElement)moveThumb).Width = _thumbWidth);
			((FrameworkElement)moveThumb).Height = height;
			((UIElement)moveThumb).Opacity = _thumbOpacity;
			return moveThumb;
		}

		private static MoveThumb BuildPivotAdorner()
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			System.Windows.Input.Cursor hand = Cursors.Hand;
			hand.VerifyArgumentIsNotNull<System.Windows.Input.Cursor>("customizedCursor");
			MoveThumb moveThumb = new MoveThumb(_controlThumbFillColor, _controlThumbStrokeColor);
			moveThumb.HardSelected = true;
			((FrameworkElement)moveThumb).Cursor = hand;
			double height = (((FrameworkElement)moveThumb).Width = 10.0);
			((FrameworkElement)moveThumb).Height = height;
			return moveThumb;
		}

		private void DragStarted(object sender, DragStartedEventArgs e)
		{
			HandleDragStarted(sender as MoveThumb);
		}

		internal void HandleDragStarted(MoveThumb thumb)
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Expected Obj, but got Unknown
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Expected Obj, but got Unknown
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Expected Obj, but got Unknown
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Expected Obj, but got Unknown
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			_fromAdorner.ActiveTransaction = _fromAdorner._modelElement.TransactionManager.BeginTransaction("Polybezier move point", TransactionPurpose.User);
			_fromAdorner._adornerManager.HideAllAdorners(_fromAdorner, _fromAdorner);
			((FrameworkElement)(object)_fromAdorner).InvalidateVisual();
			((UIElement)thumb).CaptureMouse();
			Point thumbPos;
			if (thumb == _control1Thumb)
			{
				thumbPos = GetBezier1((PathGeometry)_fromAdorner._adornedPath.Data).Point2;
			}
			else
			{
				thumbPos = ((thumb != _control2Thumb) ? GetPivot((PathGeometry)_fromAdorner._adornedPath.Data) : GetBezier2((PathGeometry)_fromAdorner._adornedPath.Data).Point1);
			}
			_fromAdorner.SetThumbOffset((FrameworkElement)(object)thumb, thumbPos);
			PathEditingUtilities.ConvertPathToNoStretch(_fromAdorner._adornedPath);
			Rect bounds = ((Geometry)_fromAdorner.GetPathGeometry()).Bounds;
			bounds = ((GeneralTransform)((Shape)_fromAdorner._adornedPath).GeometryTransform).TransformBounds(bounds);
			bounds = ((UIElement)_fromAdorner._adornedPath).TransformToVisual((UIElement)(Panel)((FrameworkElement)_fromAdorner._adornedPath).Parent).TransformBounds(bounds);
			_initPoint = bounds.TopLeft();
		}

		private void DragCompleted(object sender, DragCompletedEventArgs e)
		{
			HandleDragCompleted(sender as MoveThumb);
		}

		internal void HandleDragCompleted(MoveThumb thumb)
		{
			_fromAdorner._adornerManager.RestoreHiddenAdorners(_fromAdorner);
			((FrameworkElement)(object)_fromAdorner).InvalidateVisual();
			((UIElement)thumb).ReleaseMouseCapture();
			PathEditingUtilities.ConvertPathToStretch(_fromAdorner._adornedPath, (Stretch)1);
			if (_fromAdorner.ActiveTransaction != null)
			{
				_fromAdorner.ActiveTransaction.Commit();
				_fromAdorner.ActiveTransaction = null;
			}
			PossiblyJoinShapes();
		}

		private void PossiblyJoinShapes()
		{
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Expected Obj, but got Unknown
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Expected Obj, but got Unknown
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Expected Obj, but got Unknown
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01eb: Expected Obj, but got Unknown
			AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer(_fromAdorner.AdornedElement);
			Point val = new Point(0.0, 0.0);
			PathGeometry pathGeometry = _fromAdorner.GetPathGeometry();
			PathFigureCollection figures = pathGeometry.Figures;
			PathFigure val2 = ((PresentationFrameworkCollection<PathFigure>)(object)figures)[0];
			Point startPoint = val2.StartPoint;
			if (((PresentationFrameworkCollection<PathFigure>)(object)figures).Count == 0)
			{
				return;
			}
			PathFigure val3 = ((PresentationFrameworkCollection<PathFigure>)(object)figures)[((PresentationFrameworkCollection<PathFigure>)(object)figures).Count - 1];
			if (((PresentationFrameworkCollection<PathSegment>)(object)val3.Segments).Count == 0 || val3.IsClosed)
			{
				return;
			}
			PathSegment val4 = ((PresentationFrameworkCollection<PathSegment>)(object)val3.Segments)[((PresentationFrameworkCollection<PathSegment>)(object)val3.Segments).Count - 1];
			if (val4 is BezierSegment)
			{
				val = ((BezierSegment)val4).Point1;
			}
			UIElementModel uIElementModel = (UIElementModel)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(FrameworkElement)_fromAdorner.AdornedElement);
			Element parent = uIElementModel.Parent;
			Panel val5 = (Panel)DesignerEditControl.GetDesigner((DependencyObject)(object)_fromAdorner.AdornedElement).TryGetVisualForModel(parent);
			SelectionTool selectionTool = SelectionTool.GetSelectionTool((DependencyObject)(FrameworkElement)_fromAdorner.AdornedElement);
			startPoint = ((GeneralTransform)((Shape)_fromAdorner._adornedPath).GeometryTransform).Transform(startPoint);
			startPoint = ((UIElement)(object)_fromAdorner._adornedPath).TransformToAncestor((UIElement)(object)val5).Transform(startPoint);
			val = ((GeneralTransform)((Shape)_fromAdorner._adornedPath).GeometryTransform).Transform(val);
			val = ((UIElement)(object)_fromAdorner._adornedPath).TransformToAncestor((UIElement)(object)val5).Transform(val);
			XamlElement xamlElement = ShapeJoinerHelper.PossiblyJoinShapes(uIElementModel, val5, startPoint, val);
			if (ShapeJoinerHelper.CompareShapes(uIElementModel, xamlElement))
			{
				using (IActiveTransaction activeTransaction = _fromAdorner._modelElement.TransactionManager.BeginTransaction("closing shape", TransactionPurpose.User))
				{
					ShapeJoinerHelper.PossiblyCloseShape(val5, xamlElement);
					activeTransaction.Commit();
				}
				adornerLayer.Remove(_fromAdorner);
				selectionTool.DeselectAll();
				selectionTool.SelectItem((FrameworkElement)xamlElement.ProxiedObject, deselectOthers: true);
			}
			else
			{
				PolyCurveShapeBuilder.PossiblyCloseShape(val5, _fromAdorner.GetPathGeometry(), smoothClose: false);
			}
		}

		private void Control1DragDelta(object sender, DragDeltaEventArgs args)
		{
			HandleControl1DragDelta();
		}

		internal void HandleControl1DragDelta()
		{
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Expected Obj, but got Unknown
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_017a: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			Geometry data = _fromAdorner._adornedPath.Data;
			PathGeometry geometry = (PathGeometry)(object)((data is PathGeometry) ? data : null);
			geometry = PathEditingUtilities.CopyPathGeometry(geometry);
			BezierSegment bezier = GetBezier1(geometry);
			BezierSegment bezier2 = GetBezier2(geometry);
			Point pivot = GetPivot(geometry);
			Point point = bezier.Point2;
			bezier.Point2 = _fromAdorner.GetCurrentPosition();
			if (KeyboardHelpers.IsOptionKeyDown() && GetBezier2(geometry) != null)
			{
				Point val = PathHelpers.CartesianToPolar(bezier.Point2, pivot);
				Point val2 = PathHelpers.CartesianToPolar(point, pivot);
				Point val3 = PathHelpers.CartesianToPolar(bezier2.Point1, pivot);
				double x = val2.X;
				double y = val2.Y;
				double x2 = val.X;
				double y2 = val.Y;
				double x3 = val3.X;
				double y3 = val3.Y;
				bezier2.Point1 = PathHelpers.PolarToCartesian(x3 + (x2 - x), y3 + (y2 - y), pivot);
			}
			_initPoint = PathEditingUtilities.CommonPathDragBoundsUpdate((PathModelElement)_fromAdorner._modelElement, geometry, (UIElement)(Panel)((FrameworkElement)_fromAdorner._adornedPath).Parent, _initPoint);
			using (IActiveTransaction activeTransaction = _fromAdorner._modelElement.TransactionManager.BeginTransaction("update data", TransactionPurpose.User))
			{
				_fromAdorner._modelElement.SetValueProperty(new PropertyIdentifier("Data"), geometry);
				activeTransaction.Commit();
			}
			// base.ArrangeOverride removed (call on other element)
		}

		private void Control2DragDelta(object sender, DragDeltaEventArgs args)
		{
			HandleControl2DragDelta();
		}

		internal void HandleControl2DragDelta()
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Expected Obj, but got Unknown
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			Geometry data = _fromAdorner._adornedPath.Data;
			PathGeometry geometry = (PathGeometry)(object)((data is PathGeometry) ? data : null);
			geometry = PathEditingUtilities.CopyPathGeometry(geometry);
			BezierSegment bezier = GetBezier1(geometry);
			BezierSegment bezier2 = GetBezier2(geometry);
			Point point = bezier2.Point1;
			bezier2.Point1 = _fromAdorner.GetCurrentPosition();
			Point pivot = GetPivot(geometry);
			if (KeyboardHelpers.IsOptionKeyDown() && bezier != null)
			{
				Point val = PathHelpers.CartesianToPolar(bezier2.Point1, pivot);
				Point val2 = PathHelpers.CartesianToPolar(point, pivot);
				Point val3 = PathHelpers.CartesianToPolar(bezier.Point2, pivot);
				double x = val2.X;
				double y = val2.Y;
				double x2 = val.X;
				double y2 = val.Y;
				double x3 = val3.X;
				double y3 = val3.Y;
				bezier.Point2 = PathHelpers.PolarToCartesian(x3 + (x2 - x), y3 + (y2 - y), pivot);
			}
			_initPoint = PathEditingUtilities.CommonPathDragBoundsUpdate((PathModelElement)_fromAdorner._modelElement, geometry, (UIElement)(Panel)((FrameworkElement)_fromAdorner._adornedPath).Parent, _initPoint);
			using (IActiveTransaction activeTransaction = _fromAdorner._modelElement.TransactionManager.BeginTransaction("update data", TransactionPurpose.User))
			{
				_fromAdorner._modelElement.SetValueProperty(new PropertyIdentifier("Data"), geometry);
				activeTransaction.Commit();
			}
			// base.ArrangeOverride removed (call on other element)
		}

		private void PivotDragDelta(object sender, DragDeltaEventArgs args)
		{
			HandlePivotDragDelta();
		}

		internal void HandlePivotDragDelta()
		{
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Expected Obj, but got Unknown
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			Geometry data = _fromAdorner._adornedPath.Data;
			PathGeometry geometry = (PathGeometry)(object)((data is PathGeometry) ? data : null);
			geometry = PathEditingUtilities.CopyPathGeometry(geometry);
			BezierSegment bezier = GetBezier1(geometry);
			BezierSegment bezier2 = GetBezier2(geometry);
			Point currentPosition = _fromAdorner.GetCurrentPosition();
			Point pivot = GetPivot(geometry);
			SetPivot(currentPosition, geometry);
			if (KeyboardHelpers.IsOptionKeyDown())
			{
				double num = currentPosition.X - pivot.X;
				double num2 = currentPosition.Y - pivot.Y;
				Point val;
				if (bezier != null)
				{
					Point point = bezier.Point2;
					double num3 = num + point.X;
					Point point2 = bezier.Point2;
					val = new Point(num3, num2 + point2.Y);
					bezier.Point2 = val;
				}
				if (bezier2 != null)
				{
					Point point3 = bezier2.Point1;
					double num4 = num + point3.X;
					Point point4 = bezier2.Point1;
					val = new Point(num4, num2 + point4.Y);
					bezier2.Point1 = val;
				}
			}
			_initPoint = PathEditingUtilities.CommonPathDragBoundsUpdate((PathModelElement)_fromAdorner._modelElement, geometry, (UIElement)(Panel)((FrameworkElement)_fromAdorner._adornedPath).Parent, _initPoint);
			using (IActiveTransaction activeTransaction = _fromAdorner._modelElement.TransactionManager.BeginTransaction("update data", TransactionPurpose.User))
			{
				_fromAdorner._modelElement.SetValueProperty(new PropertyIdentifier("Data"), geometry);
				activeTransaction.Commit();
			}
			((UIElement)_fromAdorner).InvalidateArrange();
		}

		internal void Arrange(GeneralTransform adornerTransform)
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected Obj, but got Unknown
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			PathGeometry geometry = (PathGeometry)_fromAdorner._adornedPath.Data;
			Point val = GetPivot(geometry);
			val = ((GeneralTransform)((Shape)_fromAdorner._adornedPath).GeometryTransform).Transform(val);
			Point val2 = adornerTransform.Transform(val);
			((UIElement)_pivotThumb).Arrange(new Rect(val2.X - _thumbWidth / 2.0, val2.Y - _thumbWidth / 2.0, _thumbWidth, _thumbWidth));
			BezierSegment bezier = GetBezier1(geometry);
			BezierSegment bezier2 = GetBezier2(geometry);
			if (bezier != null && bezier2 != null)
			{
				TransformGroup val3 = (TransformGroup)(object)((adornerTransform is TransformGroup) ? adornerTransform : null);
				if (val3 != null)
				{
					_ = ((PresentationFrameworkCollection<Transform>)(object)val3.Children)[0];
				}
			}
			if (_control1Thumb != null)
			{
				val = ((GeneralTransform)((Shape)_fromAdorner._adornedPath).GeometryTransform).Transform(bezier.Point2);
				val = adornerTransform.Transform(val);
				((UIElement)_control1Thumb).Arrange(new Rect(val.X - _thumbWidth / 2.0, val.Y - _thumbWidth / 2.0, _thumbWidth, _thumbWidth));
				((UIElement)_connecterCanvas1).Arrange(new Rect(val2, val));
				UpdateConnecter1(val2, val);
			}
			if (_control2Thumb != null)
			{
				val = ((GeneralTransform)((Shape)_fromAdorner._adornedPath).GeometryTransform).Transform(bezier2.Point1);
				val = adornerTransform.Transform(val);
				((UIElement)_control2Thumb).Arrange(new Rect(val.X - _thumbWidth / 2.0, val.Y - _thumbWidth / 2.0, _thumbWidth, _thumbWidth));
				((UIElement)_connecterCanvas2).Arrange(new Rect(val2, val));
				UpdateConnecter2(val2, val);
			}
		}

		private void UpdateConnecter1(Point p1, Point p2)
		{
			if (p1.X < p2.X)
			{
				_controlConnecterLine1.X1 = 0.0;
				_controlConnecterLine1.X2 = p2.X - p1.X;
			}
			else
			{
				_controlConnecterLine1.X1 = p1.X - p2.X;
				_controlConnecterLine1.X2 = 0.0;
			}
			if (p1.Y < p2.Y)
			{
				_controlConnecterLine1.Y1 = 0.0;
				_controlConnecterLine1.Y2 = p2.Y - p1.Y;
			}
			else
			{
				_controlConnecterLine1.Y1 = p1.Y - p2.Y;
				_controlConnecterLine1.Y2 = 0.0;
			}
		}

		private void UpdateConnecter2(Point p1, Point p2)
		{
			if (p1.X < p2.X)
			{
				_controlConnecterLine2.X1 = 0.0;
				_controlConnecterLine2.X2 = p2.X - p1.X;
			}
			else
			{
				_controlConnecterLine2.X1 = p1.X - p2.X;
				_controlConnecterLine2.X2 = 0.0;
			}
			if (p1.Y < p2.Y)
			{
				_controlConnecterLine2.Y1 = 0.0;
				_controlConnecterLine2.Y2 = p2.Y - p1.Y;
			}
			else
			{
				_controlConnecterLine2.Y1 = p1.Y - p2.Y;
				_controlConnecterLine2.Y2 = 0.0;
			}
		}

		public Point GetPivot(PathGeometry geometry)
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			if (GetBezier1(geometry) == null)
			{
				PathFigureCollection figures = geometry.Figures;
				PathFigure val = ((PresentationFrameworkCollection<PathFigure>)(object)figures)[_figureIndex];
				return val.StartPoint;
			}
			return GetBezier1(geometry).Point3;
		}

		private void SetPivot(Point p, PathGeometry geometry)
		{
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			if (GetBezier1(geometry) == null)
			{
				PathFigureCollection figures = geometry.Figures;
				PathFigure val = ((PresentationFrameworkCollection<PathFigure>)(object)figures)[_figureIndex];
				val.StartPoint = p;
			}
			else
			{
				GetBezier1(geometry).Point3 = p;
			}
		}
	}

	private static Color _controlThumbFillColor = Color.FromArgb(byte.MaxValue, (byte)171, (byte)171, (byte)0);

	private static Color _controlThumbStrokeColor = Color.FromArgb(byte.MaxValue, (byte)124, (byte)124, (byte)124);

	private static double _thumbWidth = 10.0;

	private static double _thumbOpacity = 0.6;

	private XamlElement _modelElement;

	private PathGeometry _cachedGeometry;

	private Point _thumbOffset;

	private AdornerManager _adornerManager;

	private PathPointAdder _pathPointAdder;

	private PathPointDeleter _pathPointDeleter;

	private SelectionTool _selectionTool;

	private Path _adornedPath;

	private IActiveTransaction ActiveTransaction { get; set; }

	internal VisualCollection Thumbs { get; set; }

	internal List<BezierControlGroup> BezierControls { get; set; }

	protected override int VisualChildrenCount => Thumbs.Count + 1;

	public PolyBezierAdorner(Path adornedElement)
		: base((UIElement)(object)adornedElement)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected Obj, but got Unknown
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		Thumbs = new VisualCollection((UIElement)(object)this);
		adornedElement.VerifyArgumentIsNotNull<Path>("adornedElement");
		_adornedPath = adornedElement;
		_modelElement = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)adornedElement);
		PropertyChangedEventManager.AddListener(_modelElement, this, "Data");
		UIElement adornedElement2 = AdornedElement;
		_selectionTool = SelectionTool.GetSelectionTool((DependencyObject)(object)((adornedElement2 is FrameworkElement) ? adornedElement2 : null));
		Geometry data = ((Path)AdornedElement).Data;
		if (!PolyBezierAdornerFactory.IsPathPolyBezier((PathGeometry)(object)((data is PathGeometry) ? data : null)))
		{
			throw new ArgumentException("Unknown segment type");
		}
		BezierControls = new List<BezierControlGroup>();
		if (!(bool)((DependencyObject)adornedElement).GetValue(DesignerNodeProperties.UseAdornerThumbsProperty))
		{
			return;
		}
		DesignerNodeHelpers.GetElementRect((UIElement)(FrameworkElement)AdornedElement);
		PathGeometry pathGeometry = GetPathGeometry();
		PathFigureCollection figures = pathGeometry.Figures;
		if (((PresentationFrameworkCollection<PathFigure>)(object)figures).Count == 0)
		{
			throw new ArgumentException("Empty polybezier cannot be adorned");
		}
		for (int i = 0; i < ((PresentationFrameworkCollection<PathFigure>)(object)pathGeometry.Figures).Count; i++)
		{
			PathFigure val = ((PresentationFrameworkCollection<PathFigure>)(object)figures)[i];
			if (((PresentationFrameworkCollection<PathSegment>)(object)val.Segments).Count > 0)
			{
				BezierControls.Add(new BezierControlGroup(null, 0, this, i));
			}
			for (int j = 0; j < ((PresentationFrameworkCollection<PathSegment>)(object)val.Segments).Count; j++)
			{
				if (j < ((PresentationFrameworkCollection<PathSegment>)(object)val.Segments).Count - 1)
				{
					BezierControls.Add(new BezierControlGroup(j, j + 1, this, i));
				}
				else
				{
					BezierControls.Add(new BezierControlGroup(j, null, this, i));
				}
			}
		}
		UIElement adornedElement3 = AdornedElement;
		_pathPointAdder = new PathPointAdder((Path)(object)((adornedElement3 is Path) ? adornedElement3 : null), this);
		_pathPointAdder.PointAdded += PointAdded;
		VisualCollection visualCollection = new VisualCollection((UIElement)(object)this) { (UIElement)(object)_pathPointAdder };
		_pathPointDeleter = new PathPointDeleter(adornedElement, this, Thumbs);
	}

	private void RefreshPoints(PathGeometry pg)
	{
		BezierControls.Clear();
		Thumbs.Clear();
		PathFigureCollection figures = pg.Figures;
		if (((PresentationFrameworkCollection<PathFigure>)(object)figures).Count == 0)
		{
			throw new ArgumentException("Empty polybezier cannot be adorned");
		}
		for (int i = 0; i < ((PresentationFrameworkCollection<PathFigure>)(object)pg.Figures).Count; i++)
		{
			PathFigure val = ((PresentationFrameworkCollection<PathFigure>)(object)figures)[i];
			if (((PresentationFrameworkCollection<PathSegment>)(object)val.Segments).Count > 0)
			{
				BezierControls.Add(new BezierControlGroup(null, 0, this, i));
			}
			for (int j = 0; j < ((PresentationFrameworkCollection<PathSegment>)(object)val.Segments).Count; j++)
			{
				if (j < ((PresentationFrameworkCollection<PathSegment>)(object)val.Segments).Count - 1)
				{
					BezierControls.Add(new BezierControlGroup(j, j + 1, this, i));
				}
				else
				{
					BezierControls.Add(new BezierControlGroup(j, null, this, i));
				}
			}
		}
		((UIElement)this).InvalidateArrange();
	}

	private void ModelElementPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		if (!(e.PropertyName == "Data"))
		{
			return;
		}
		PathGeometry val = (PathGeometry)(sender as XamlElement).GetValueProperty(new PropertyIdentifier("Data"));
		int num = 0;
		bool flag = val != null && val.Figures != null && ((PresentationFrameworkCollection<PathFigure>)(object)val.Figures).Count > 0;
		if (val != null)
		{
			for (int i = 0; i < ((PresentationFrameworkCollection<PathFigure>)(object)val.Figures).Count; i++)
			{
				num += ((PresentationFrameworkCollection<PathSegment>)(object)((PresentationFrameworkCollection<PathFigure>)(object)val.Figures)[i].Segments).Count;
			}
		}
		if (flag && num != BezierControls.Count - ((PresentationFrameworkCollection<PathFigure>)(object)val.Figures).Count)
		{
			RefreshPoints(val);
			PropertyChangedEventManager.RemoveListener(_modelElement, this, "Data");
			((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
			{
				RefreshAdorner();
			}));
		}
		else if (val != null)
		{
			((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
			{
				((UIElement)this).InvalidateArrange();
			}));
		}
	}

	private void StartModifyPathGeometry()
	{
		ActiveTransaction = _modelElement.TransactionManager.BeginTransaction("Polybezier move point", TransactionPurpose.User);
	}

	private void FinishModifyPathGeometry(PathGeometry pg)
	{
		using (IActiveTransaction activeTransaction = _modelElement.TransactionManager.BeginTransaction("update path", TransactionPurpose.User))
		{
			_modelElement.SetValueProperty(new PropertyIdentifier("Data"), pg);
			activeTransaction.Commit();
		}
		if (ActiveTransaction != null)
		{
			ActiveTransaction.Commit();
			ActiveTransaction = null;
		}
	}

	private PathGeometry GetPathGeometry()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected Obj, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected Obj, but got Unknown
		if (_cachedGeometry == null)
		{
			PathGeometry pg = null;
			Geometry val = (Geometry)_modelElement.GetValueProperty(new PropertyIdentifier("Data"));
			if (val is PathGeometry)
			{
				pg = (PathGeometry)val;
			}
			else if (val is GeometryGroup)
			{
				GeometryGroup val2 = (GeometryGroup)val;
				return (PathGeometry)((IEnumerable<Geometry>)val2.Children).FirstOrDefault((Geometry o) => o is PathGeometry);
			}
			_cachedGeometry = ShapeBuilderBase.CopyPathGeometry(pg);
		}
		return _cachedGeometry;
	}

	public Point GetCurrentPosition()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		Panel parentPanel = DesignerNodeHelpers.GetParentPanel((DependencyObject)(object)AdornedElement);
		UIPosition position = new UIPosition((FrameworkElement)(object)parentPanel);
		Point asModelPosition = position.GetAsModelPosition((FrameworkElement)(object)this);
		asModelPosition.X += 5.0 - _thumbOffset.X;
		asModelPosition.Y += 5.0 - _thumbOffset.Y;
		GeneralTransform adornerTransform = DesignerNodeHelpers.GetAdornerTransform((Adorner)this, AdornedElement);
		return adornerTransform.Inverse.Transform(asModelPosition);
	}

	public void SetThumbOffset(FrameworkElement thumb, Point thumbPos)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Panel parentPanel = DesignerNodeHelpers.GetParentPanel((DependencyObject)(object)AdornedElement);
		UIPosition position = new UIPosition((FrameworkElement)(object)parentPanel);
		_thumbOffset = position.GetAsModelPosition(thumb);
	}

	public void DeletePoint(MoveThumb thumb)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		PathGeometry pathGeometry = GetPathGeometry();
		Point val = ConvertThumbToPoint(thumb, pathGeometry);
		PathFigureCollection figures = pathGeometry.Figures;
		if (((PresentationFrameworkCollection<PathFigure>)(object)figures).Count == 0)
		{
			throw new ArgumentException("Empty polyline cannot be adorned");
		}
		for (int i = 0; i < ((PresentationFrameworkCollection<PathFigure>)(object)pathGeometry.Figures).Count; i++)
		{
			PathFigure val2 = ((PresentationFrameworkCollection<PathFigure>)(object)figures)[i];
			if (((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).Count <= 1)
			{
				continue;
			}
			PathSegment val3 = null;
			if (val.Equals(val2.StartPoint))
			{
				val2.StartPoint = PathHelpers.GetEndOfSegment(((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments)[0]);
				val3 = ((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments)[0];
			}
			else
			{
				foreach (PathSegment item in (PresentationFrameworkCollection<PathSegment>)(object)val2.Segments)
				{
					if (val.Equals(PathHelpers.GetEndOfSegment(item)))
					{
						val3 = item;
						break;
					}
				}
			}
			if (val3 != null)
			{
				StartModifyPathGeometry();
				((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).Remove(val3);
				Point startPoint = val2.StartPoint;
				double num = startPoint.X + 1.0;
				Point startPoint2 = val2.StartPoint;
				val2.StartPoint = new Point(num, startPoint2.Y);
				Point startPoint3 = val2.StartPoint;
				double num2 = startPoint3.X - 1.0;
				Point startPoint4 = val2.StartPoint;
				val2.StartPoint = new Point(num2, startPoint4.Y);
				Panel parentPanel = DesignerNodeHelpers.GetParentPanel((DependencyObject)(object)AdornedElement);
				Rect geometryBounds = PathEditingUtilities.ComputePathBoundingBox((Shape)(object)_adornedPath, pathGeometry, (UIElement)(object)parentPanel);
				using (IActiveTransaction activeTransaction = _modelElement.TransactionManager.BeginTransaction("update path", TransactionPurpose.User))
				{
					PathEditingUtilities.UpdatePathBounds((PathModelElement)_modelElement, geometryBounds);
					activeTransaction.Commit();
				}
				FinishModifyPathGeometry(pathGeometry);
			}
		}
	}

	private Point ConvertThumbToPoint(MoveThumb thumb, PathGeometry geometry)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		foreach (BezierControlGroup bezierControl in BezierControls)
		{
			if (((object)thumb).Equals((object?)bezierControl.GetControl1Thumb()))
			{
				return bezierControl.GetBezier1(geometry).Point2;
			}
			if (((object)thumb).Equals((object?)bezierControl.GetControl2Thumb()))
			{
				return bezierControl.GetBezier2(geometry).Point1;
			}
			if (((object)thumb).Equals((object?)bezierControl.GetPivotThumb()))
			{
				return bezierControl.GetPivot(geometry);
			}
		}
		return new Point(double.MaxValue, double.MinValue);
	}

	protected override UIElement GetVisualChild(int index)
	{
		if (index >= 1 && index < VisualChildrenCount)
		{
			return Thumbs[index - 1];
		}
		if (index == 0)
		{
			return (UIElement)(object)_pathPointAdder;
		}
		return null;
	}

	public void Initialize(IDesignerTool tool)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		tool.VerifyArgumentIsNotNull("tool");
		_adornerManager = DesignerEditControl.GetDesigner((DependencyObject)tool).AdornerManager;
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		if (DesignerEditControl.GetDesigner((DependencyObject)(object)AdornedElement) == null)
		{
			return finalSize;
		}
		UIHelpers.GetVisualRect(AdornedElement, (FrameworkElement)(object)this);
		GeneralTransform adornerTransform = DesignerNodeHelpers.GetAdornerTransform((Adorner)this, AdornedElement);
		foreach (BezierControlGroup bezierControl in BezierControls)
		{
			bezierControl.Arrange(adornerTransform);
		}
		_pathPointAdder.UpdatePaths();
		return finalSize;
	}

	public override GeneralTransform GetDesiredTransform(GeneralTransform transform)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		return (GeneralTransform)new TranslateTransform();
	}

	private void PointAdded(object adder, PointAddedEventArgs args)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		UIElement adornedElement = AdornedElement;
		Path val = (Path)(object)((adornedElement is Path) ? adornedElement : null);
		val.Data = (Geometry)(object)args.OldPathGeometry;
		using IActiveTransaction activeTransaction = _modelElement.TransactionManager.BeginTransaction("Add polyline vertex", TransactionPurpose.User);
		Panel parentPanel = DesignerNodeHelpers.GetParentPanel((DependencyObject)(object)AdornedElement);
		Rect geometryBounds = PathEditingUtilities.ComputePathBoundingBox((Shape)(object)_adornedPath, args.NewPathGeometry, (UIElement)(object)parentPanel);
		PathEditingUtilities.UpdatePathBounds((PathModelElement)_modelElement, geometryBounds);
		_modelElement.SetValueProperty(new PropertyIdentifier("Data"), args.NewPathGeometry);
		activeTransaction.Commit();
	}

	private void RefreshAdorner()
	{
		_selectionTool.DeselectAll();
		SelectionTool selectionTool = _selectionTool;
		UIElement adornedElement = AdornedElement;
		selectionTool.SelectItem((FrameworkElement)(object)((adornedElement is FrameworkElement) ? adornedElement : null), deselectOthers: false);
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			ModelElementPropertyChanged(sender, (PropertyChangedEventArgs)e);
			return true;
		}
		return false;
	}

	static PolyBezierAdorner()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
	}
}
