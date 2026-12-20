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

public class PolyLineAdorner : Adorner, IDesignerToolAdorner, IWeakEventListener
{
	private static double _adornerWidth = 10.0;

	private static double _adornerHeight = 10.0;

	private AdornerManager _adornerManager;

	private PathPointAdder _pathPointAdder;

	private PathPointDeleter _pathPointDeleter;

	private List<Point> _points;

	private VisualCollection _lines;

	private Point _thumbOffset;

	private static Color _fillColor = Color.FromArgb(byte.MaxValue, (byte)171, (byte)171, (byte)0);

	private static Color _strokeColor = Color.FromArgb(byte.MaxValue, (byte)124, (byte)124, (byte)124);

	private PathModelElement _modelElement;

	private Path _adornedPath;

	private Point _initPoint;

	[PropertyUsage(ModelUsage.ModelAndVisual, XamlUsage.DesignOnly)]
	public static readonly DependencyProperty NoPointEditProperty = DependencyProperty.RegisterAttached("NoPointEdit", typeof(bool), typeof(PolyLineAdorner), new PropertyMetadata((object)false));

	internal VisualCollection Thumbs { get; set; }

	private IActiveTransaction ActiveTransaction { get; set; }

	protected override int VisualChildrenCount
	{
		get
		{
			int num = 0;
			if (Thumbs != null)
			{
				num += Thumbs.Count + 1;
			}
			if (_lines != null)
			{
				num += _lines.Count;
			}
			return num;
		}
	}

	public PolyLineAdorner(Path adornedElement)
		: base((UIElement)(object)adornedElement)
	{
		adornedElement.VerifyArgumentIsNotNull<Path>("adornedElement");
		_adornedPath = adornedElement;
		_modelElement = (PathModelElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)adornedElement);
		PropertyChangedEventManager.AddListener(_modelElement, this, "Data");
		_points = new List<Point>();
		if ((bool)((DependencyObject)adornedElement).GetValue(DesignerNodeProperties.UseAdornerThumbsProperty))
		{
			Thumbs = new VisualCollection((UIElement)(object)this);
			_lines = new VisualCollection((UIElement)(object)this);
			RefreshPoints(createThumbs: true);
		}
		UIElement adornedElement2 = AdornedElement;
		_pathPointAdder = new PathPointAdder((Path)(object)((adornedElement2 is Path) ? adornedElement2 : null), this);
		_pathPointAdder.PointAdded += PointAdded;
		VisualCollection visualCollection = new VisualCollection((UIElement)(object)this) { (UIElement)(object)_pathPointAdder };
		if (Thumbs != null)
		{
			_pathPointDeleter = new PathPointDeleter(adornedElement, this, Thumbs);
		}
	}

	private bool NeedsRefresh(PathGeometry pg)
	{
		int expectedPoints = ((_points != null) ? _points.Count : 0);
		int expectedLines = ((_lines != null) ? _lines.Count : 0);
		if (pg == null || pg.Figures == null || ((PresentationFrameworkCollection<PathFigure>)(object)pg.Figures).Count < 1)
		{
			return true;
		}
		PointLineChecker pointLineChecker = new PointLineChecker();
		return pointLineChecker.CheckPoints(pg, expectedPoints, expectedLines);
	}

	private void ModelElementPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		if (!(e.PropertyName == "Data"))
		{
			return;
		}
		PathGeometry val = (PathGeometry)(sender as XamlElement).GetValueProperty(new PropertyIdentifier("Data"));
		if (NeedsRefresh(val))
		{
			RefreshPoints(createThumbs: false);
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

	private void RefreshPoints(bool createThumbs)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		_points.Clear();
		UIElement adornedElement = AdornedElement;
		PathGeometry pathGeometry = PathHelpers.GetPathGeometry((Path)(object)((adornedElement is Path) ? adornedElement : null));
		if (pathGeometry == null)
		{
			return;
		}
		foreach (PathFigure item in (PresentationFrameworkCollection<PathFigure>)(object)pathGeometry.Figures)
		{
			_points.Add(item.StartPoint);
			if (createThumbs)
			{
				CreateThumb(useDefaultColor: true);
			}
			foreach (PathSegment item2 in (PresentationFrameworkCollection<PathSegment>)(object)item.Segments)
			{
				if (item2 is PolyLineSegment)
				{
					PolyLineSegment val = (PolyLineSegment)(object)((item2 is PolyLineSegment) ? item2 : null);
					foreach (Point item3 in (PresentationFrameworkCollection<Point>)(object)val.Points)
					{
						_points.Add(item3);
						if (createThumbs)
						{
							CreateThumb(useDefaultColor: true);
						}
					}
				}
				else if (item2 is QuadraticBezierSegment)
				{
					Point point = ((QuadraticBezierSegment)item2).Point1;
					_points.Add(point);
					if (createThumbs)
					{
						CreateThumb(useDefaultColor: true);
					}
					point = ((QuadraticBezierSegment)item2).Point2;
					_points.Add(point);
					if (createThumbs)
					{
						CreateThumb(useDefaultColor: true);
						CreateLine();
						CreateLine();
					}
				}
				else if (item2 is BezierSegment)
				{
					Point point2 = ((BezierSegment)item2).Point1;
					_points.Add(point2);
					if (createThumbs)
					{
						CreateThumb(useDefaultColor: true);
					}
					point2 = ((BezierSegment)item2).Point2;
					_points.Add(point2);
					if (createThumbs)
					{
						CreateThumb(useDefaultColor: true);
					}
					point2 = ((BezierSegment)item2).Point3;
					_points.Add(point2);
					if (createThumbs)
					{
						CreateThumb(useDefaultColor: true);
						CreateLine();
						CreateLine();
					}
				}
				else if (item2 is LineSegment)
				{
					Point point3 = ((LineSegment)item2).Point;
					_points.Add(point3);
					if (createThumbs)
					{
						CreateThumb(useDefaultColor: true);
					}
				}
				else
				{
					if (!(item2 is ArcSegment))
					{
						throw new ArgumentException("Unknown segment type");
					}
					Point point4 = ((ArcSegment)item2).Point;
					_points.Add(point4);
					if (createThumbs)
					{
						CreateThumb(useDefaultColor: true);
					}
				}
			}
		}
	}

	private void CreateThumb(bool useDefaultColor)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		MoveThumb moveThumb = BuildAdornerCorner(Cursors.Hand, useDefaultColor);
		Thumbs.Add((UIElement)(object)moveThumb);
		moveThumb.DragDelta += DragDelta;
		moveThumb.DragStarted += DragStarted;
		moveThumb.DragCompleted += DragCompleted;
		((UIElement)moveThumb).LostMouseCapture += DragCancelled;
	}

	private void DragCancelled(object sender, MouseEventArgs e)
	{
		if (ActiveTransaction != null)
		{
			ActiveTransaction.Cancel();
			ActiveTransaction = null;
		}
	}

	private void CreateLine()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		Canvas val = new Canvas();
		((UIElement)val).IsHitTestVisible = false;
		Line val2 = MakeLine();
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)val).Children).Add((UIElement)(object)val2);
		_lines.Add((UIElement)(object)val);
	}

	private PathGeometry GetPathGeometry()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected Obj, but got Unknown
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
		return ShapeBuilderBase.CopyPathGeometry(pg);
	}

	private static MoveThumb BuildAdornerCorner(System.Windows.Input.Cursor customizedCursor, bool useDefaultColor)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		customizedCursor.VerifyArgumentIsNotNull<System.Windows.Input.Cursor>("customizedCursor");
		MoveThumb moveThumb;
		if (useDefaultColor)
		{
			moveThumb = new MoveThumb();
			moveThumb.HardSelected = true;
		}
		else
		{
			moveThumb = new MoveThumb(_fillColor, _strokeColor);
		}
		((FrameworkElement)moveThumb).Cursor = customizedCursor;
		MoveThumb moveThumb2 = moveThumb;
		double height = (((FrameworkElement)moveThumb).Width = 10.0);
		((FrameworkElement)moveThumb2).Height = height;
		((UIElement)moveThumb).Opacity = 0.6;
		return moveThumb;
	}

	private void UpdateThumbs()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < _points.Count; i++)
		{
			UIElement val = Thumbs[i];
			Point val2 = _points[i];
			Canvas.SetLeft(val, val2.X - _adornerWidth / 2.0);
			UIElement val3 = Thumbs[i];
			Point val4 = _points[i];
			Canvas.SetTop(val3, val4.Y - _adornerHeight / 2.0);
		}
	}

	private void DragStarted(object sender, DragStartedEventArgs e)
	{
		HandleDragStarted(sender as MoveThumb);
	}

	internal void HandleDragStarted(MoveThumb thumb)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected Obj, but got Unknown
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		ActiveTransaction = _modelElement.TransactionManager.BeginTransaction("Polyline move point", TransactionPurpose.User);
		_adornerManager.HideAllAdorners(this, this);
		((FrameworkElement)(object)this).InvalidateVisual();
		((UIElement)thumb).CaptureMouse();
		Panel parentPanel = DesignerNodeHelpers.GetParentPanel((DependencyObject)(object)AdornedElement);
		UIPosition position = new UIPosition((FrameworkElement)(object)parentPanel);
		position.GetAsModelPosition((FrameworkElement)(object)this);
		_thumbOffset = position.GetAsModelPosition((FrameworkElement)(object)thumb);
		Rect bounds = ((Geometry)GetPathGeometry()).Bounds;
		bounds = ((GeneralTransform)((Shape)_adornedPath).GeometryTransform).TransformBounds(bounds);
		bounds = ((UIElement)_adornedPath).TransformToVisual((UIElement)(Panel)((FrameworkElement)_adornedPath).Parent).TransformBounds(bounds);
		_initPoint = bounds.TopLeft();
		PathEditingUtilities.ConvertPathToNoStretch(_adornedPath);
	}

	private void DragCompleted(object sender, DragCompletedEventArgs e)
	{
		HandleDragCompleted(sender as MoveThumb);
	}

	internal void HandleDragCompleted(MoveThumb thumb)
	{
		_adornerManager.RestoreHiddenAdorners(this);
		((FrameworkElement)(object)this).InvalidateVisual();
		((UIElement)thumb).ReleaseMouseCapture();
		PathEditingUtilities.ConvertPathToStretch(_adornedPath, (Stretch)1);
		if (ActiveTransaction != null)
		{
			ActiveTransaction.Commit();
			ActiveTransaction = null;
		}
		PossiblyJoinShapes();
	}

	private void PossiblyJoinShapes()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Expected Obj, but got Unknown
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Expected Obj, but got Unknown
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Expected Obj, but got Unknown
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Expected Obj, but got Unknown
		AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer(AdornedElement);
		Point val = new Point(0.0, 0.0);
		PathGeometry pathGeometry = GetPathGeometry();
		if (pathGeometry == null)
		{
			throw new ArgumentException("Empty polyline cannot be adorned");
		}
		PathFigureCollection figures = pathGeometry.Figures;
		if (((PresentationFrameworkCollection<PathFigure>)(object)figures).Count == 0)
		{
			throw new ArgumentException("Empty polyline cannot be adorned");
		}
		foreach (PathFigure item in (PresentationFrameworkCollection<PathFigure>)(object)pathGeometry.Figures)
		{
			if (item.IsClosed)
			{
				break;
			}
			Point startPoint = item.StartPoint;
			if (((PresentationFrameworkCollection<PathFigure>)(object)figures).Count == 0)
			{
				break;
			}
			PathFigure val2 = ((PresentationFrameworkCollection<PathFigure>)(object)figures)[((PresentationFrameworkCollection<PathFigure>)(object)figures).Count - 1];
			if (((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).Count == 0)
			{
				break;
			}
			PathSegment val3 = ((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments)[((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).Count - 1];
			if (val3 is LineSegment)
			{
				val = ((LineSegment)val3).Point;
			}
			else if (val3 is BezierSegment)
			{
				val = ((BezierSegment)val3).Point1;
			}
			else if (val3 is QuadraticBezierSegment)
			{
				val = ((QuadraticBezierSegment)val3).Point1;
			}
			else if (val3 is ArcSegment)
			{
				val = ((ArcSegment)val3).Point;
			}
			Element parent = _modelElement.Parent;
			Panel val4 = (Panel)DesignerEditControl.GetDesigner((DependencyObject)(object)AdornedElement).TryGetVisualForModel(parent);
			UIElementModel uIElementModel = (UIElementModel)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(FrameworkElement)AdornedElement);
			SelectionTool selectionTool = SelectionTool.GetSelectionTool((DependencyObject)(FrameworkElement)AdornedElement);
			startPoint = ((GeneralTransform)((Shape)_adornedPath).GeometryTransform).Transform(startPoint);
			startPoint = ((UIElement)(object)_adornedPath).TransformToAncestor((UIElement)(object)val4).Transform(startPoint);
			val = ((GeneralTransform)((Shape)_adornedPath).GeometryTransform).Transform(val);
			val = ((UIElement)(object)_adornedPath).TransformToAncestor((UIElement)(object)val4).Transform(val);
			_modelElement = (PathModelElement)ShapeJoinerHelper.PossiblyJoinShapes(uIElementModel, val4, startPoint, val);
			using (IActiveTransaction activeTransaction = _modelElement.TransactionManager.BeginTransaction("closing shape", TransactionPurpose.User))
			{
				ShapeJoinerHelper.PossiblyCloseShape(val4, _modelElement);
				activeTransaction.Commit();
			}
			if (!ShapeJoinerHelper.CompareShapes(uIElementModel, _modelElement))
			{
				adornerLayer.Remove(this);
				selectionTool.DeselectAll();
				selectionTool.SelectItem((FrameworkElement)_modelElement.ProxiedObject, deselectOthers: true);
			}
		}
	}

	private void DragDelta(object sender, DragDeltaEventArgs args)
	{
		HandleDragDelta(sender as MoveThumb);
	}

	internal void HandleDragDelta(MoveThumb thumb)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0501: Unknown result type (might be due to invalid IL or missing references)
		//IL_0506: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0465: Unknown result type (might be due to invalid IL or missing references)
		//IL_0482: Unknown result type (might be due to invalid IL or missing references)
		//IL_0497: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_040c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0411: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0433: Unknown result type (might be due to invalid IL or missing references)
		Panel parentPanel = DesignerNodeHelpers.GetParentPanel((DependencyObject)(object)AdornedElement);
		UIPosition position = new UIPosition((FrameworkElement)(object)parentPanel);
		Point asModelPosition = position.GetAsModelPosition((FrameworkElement)(object)this);
		asModelPosition.X += _adornerWidth / 2.0 - _thumbOffset.X;
		asModelPosition.Y += _adornerHeight / 2.0 - _thumbOffset.Y;
		if (!(AdornedElement is FrameworkElement) || thumb == null)
		{
			return;
		}
		PathGeometry pathGeometry = GetPathGeometry();
		if (pathGeometry == null)
		{
			throw new ArgumentException("Empty polyline cannot be adorned");
		}
		for (int i = 0; i < Thumbs.Count; i++)
		{
			if (!((object)thumb).Equals((object?)Thumbs[i]) || ((PresentationFrameworkCollection<PathFigure>)(object)pathGeometry.Figures).Count <= 0)
			{
				continue;
			}
			bool flag = false;
			foreach (PathFigure item in (PresentationFrameworkCollection<PathFigure>)(object)pathGeometry.Figures)
			{
				if (flag)
				{
					break;
				}
				ShapeBuilderBase.TopLeft(pathGeometry);
				int num = 0;
				int num2 = -1;
				Point val = _points[i];
				GeneralTransform adornerTransform = DesignerNodeHelpers.GetAdornerTransform((Adorner)this, AdornedElement);
				Point val2 = adornerTransform.Inverse.Transform(asModelPosition);
				Point startPoint = item.StartPoint;
				if (startPoint.Equals(val))
				{
					num2 = 0;
					item.StartPoint = val2;
					_points[0] = item.StartPoint;
					flag = true;
					continue;
				}
				((IEnumerable<PathSegment>)item.Segments).ToArray();
				for (num = 0; num < ((PresentationFrameworkCollection<PathSegment>)(object)item.Segments).Count; num++)
				{
					num2 = PathHelpers.PathSegmentContainsPoint(((PresentationFrameworkCollection<PathSegment>)(object)item.Segments)[num], val);
					if (num2 > 0)
					{
						break;
					}
				}
				if (num >= ((PresentationFrameworkCollection<PathSegment>)(object)item.Segments).Count)
				{
					continue;
				}
				flag = true;
				if (((PresentationFrameworkCollection<PathSegment>)(object)item.Segments)[num] is QuadraticBezierSegment)
				{
					switch (num2)
					{
					case 1:
						((QuadraticBezierSegment)((PresentationFrameworkCollection<PathSegment>)(object)item.Segments)[num]).Point1 = val2;
						_points[i] = ((QuadraticBezierSegment)((PresentationFrameworkCollection<PathSegment>)(object)item.Segments)[num]).Point1;
						break;
					case 2:
						((QuadraticBezierSegment)((PresentationFrameworkCollection<PathSegment>)(object)item.Segments)[num]).Point2 = val2;
						_points[i] = ((QuadraticBezierSegment)((PresentationFrameworkCollection<PathSegment>)(object)item.Segments)[num]).Point2;
						break;
					}
				}
				else if (((PresentationFrameworkCollection<PathSegment>)(object)item.Segments)[num] is BezierSegment)
				{
					switch (num2)
					{
					case 1:
						((BezierSegment)((PresentationFrameworkCollection<PathSegment>)(object)item.Segments)[num]).Point1 = val2;
						_points[i] = ((BezierSegment)((PresentationFrameworkCollection<PathSegment>)(object)item.Segments)[num]).Point1;
						break;
					case 2:
						((BezierSegment)((PresentationFrameworkCollection<PathSegment>)(object)item.Segments)[num]).Point2 = val2;
						_points[i] = ((BezierSegment)((PresentationFrameworkCollection<PathSegment>)(object)item.Segments)[num]).Point2;
						break;
					case 3:
						((BezierSegment)((PresentationFrameworkCollection<PathSegment>)(object)item.Segments)[num]).Point3 = val2;
						_points[i] = ((BezierSegment)((PresentationFrameworkCollection<PathSegment>)(object)item.Segments)[num]).Point3;
						break;
					}
				}
				else if (((PresentationFrameworkCollection<PathSegment>)(object)item.Segments)[num] is LineSegment)
				{
					int num3 = num2;
					if (num3 == 1)
					{
						((LineSegment)((PresentationFrameworkCollection<PathSegment>)(object)item.Segments)[num]).Point = val2;
						_points[i] = ((LineSegment)((PresentationFrameworkCollection<PathSegment>)(object)item.Segments)[num]).Point;
					}
				}
				else if (((PresentationFrameworkCollection<PathSegment>)(object)item.Segments)[num] is ArcSegment)
				{
					int num4 = num2;
					if (num4 == 1)
					{
						((ArcSegment)((PresentationFrameworkCollection<PathSegment>)(object)item.Segments)[num]).Point = val2;
						_points[i] = ((ArcSegment)((PresentationFrameworkCollection<PathSegment>)(object)item.Segments)[num]).Point;
					}
				}
				else if (((PresentationFrameworkCollection<PathSegment>)(object)item.Segments)[num] is PolyLineSegment)
				{
					PointCollection points = ((PolyLineSegment)((PresentationFrameworkCollection<PathSegment>)(object)item.Segments)[num]).Points;
					((PresentationFrameworkCollection<Point>)(object)points).RemoveAt(num2 - 1);
					((PresentationFrameworkCollection<Point>)(object)points).Insert(num2 - 1, val2);
					((PolyLineSegment)((PresentationFrameworkCollection<PathSegment>)(object)item.Segments)[num]).Points = points;
					points = ((PolyLineSegment)((PresentationFrameworkCollection<PathSegment>)(object)item.Segments)[num]).Points;
					_points[i] = ((PresentationFrameworkCollection<Point>)(object)points)[num2 - 1];
				}
			}
			_initPoint = PathEditingUtilities.CommonPathDragBoundsUpdate(_modelElement, pathGeometry, (UIElement)(object)parentPanel, _initPoint);
			using (IActiveTransaction activeTransaction = _modelElement.TransactionManager.BeginTransaction("update polyline geometry", TransactionPurpose.User))
			{
				_modelElement.SetValueProperty(new PropertyIdentifier("Data"), pathGeometry);
				activeTransaction.Commit();
			}
			((UIElement)this).InvalidateArrange();
			break;
		}
	}

	public void DeletePoint(MoveThumb thumb)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		int num = Thumbs.IndexOf((UIElement)(object)thumb);
		if (num < 0)
		{
			return;
		}
		Point val = _points[num];
		PathGeometry pathGeometry = GetPathGeometry();
		if (pathGeometry == null)
		{
			throw new ArgumentException("Empty polyline cannot be adorned");
		}
		PathFigureCollection figures = pathGeometry.Figures;
		if (((PresentationFrameworkCollection<PathFigure>)(object)figures).Count == 0)
		{
			throw new ArgumentException("Empty polyline cannot be adorned");
		}
		foreach (PathFigure item in (PresentationFrameworkCollection<PathFigure>)(object)figures)
		{
			if (((PresentationFrameworkCollection<PathSegment>)(object)item.Segments).Count <= 1)
			{
				continue;
			}
			PathSegment val2 = null;
			ShapeBuilderBase.TopLeft(pathGeometry);
			if (val.Equals(item.StartPoint))
			{
				item.StartPoint = PathHelpers.GetEndOfSegment(((PresentationFrameworkCollection<PathSegment>)(object)item.Segments)[0]);
				val2 = ((PresentationFrameworkCollection<PathSegment>)(object)item.Segments)[0];
			}
			else
			{
				foreach (PathSegment item2 in (PresentationFrameworkCollection<PathSegment>)(object)item.Segments)
				{
					if (val.Equals(PathHelpers.GetEndOfSegment(item2)))
					{
						val2 = item2;
						break;
					}
				}
			}
			if (val2 != null)
			{
				ActiveTransaction = _modelElement.TransactionManager.BeginTransaction("Polyline delete point", TransactionPurpose.User);
				((PresentationFrameworkCollection<PathSegment>)(object)item.Segments).Remove(val2);
				Panel parentPanel = DesignerNodeHelpers.GetParentPanel((DependencyObject)(object)AdornedElement);
				Rect geometryBounds = PathEditingUtilities.ComputePathBoundingBox((Shape)(object)_adornedPath, pathGeometry, (UIElement)(object)parentPanel);
				PathEditingUtilities.UpdatePathBounds(_modelElement, geometryBounds);
				_modelElement.SetValueProperty(new PropertyIdentifier("Data"), pathGeometry);
				if (ActiveTransaction != null)
				{
					ActiveTransaction.Commit();
					ActiveTransaction = null;
				}
			}
		}
	}

	protected override UIElement GetVisualChild(int index)
	{
		if (index == 0)
		{
			return (UIElement)(object)_pathPointAdder;
		}
		if (Thumbs != null && index < Thumbs.Count + 1)
		{
			return Thumbs[index - 1];
		}
		if (_lines != null)
		{
			int num = ((Thumbs == null) ? 1 : (Thumbs.Count + 1));
			return _lines[index - num];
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
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		if (DesignerEditControl.GetDesigner((DependencyObject)(object)AdornedElement) == null)
		{
			return finalSize;
		}
		RefreshPoints(createThumbs: false);
		if (Thumbs == null || Thumbs.Count != _points.Count)
		{
			return finalSize;
		}
		UIHelpers.GetVisualRect(AdornedElement, (FrameworkElement)(object)this);
		DesignerNodeHelpers.GetAdornerTransform((Adorner)this, AdornedElement);
		for (int i = 0; i < _points.Count; i++)
		{
			Point val = ConvertGeometryPoint(_points[i]);
			Rect val2 = new Rect(val.X - _adornerWidth / 2.0, val.Y - _adornerHeight / 2.0, _adornerWidth, _adornerHeight);
			if (Thumbs.Count > 0 && Thumbs[i] is MoveThumb)
			{
				((UIElement)(Thumbs[i] as MoveThumb)).Arrange(val2);
			}
		}
		ConnectThumbsToEndPoints();
		_pathPointAdder.UpdatePaths();
		return finalSize;
	}

	private Line MakeLine()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
		Line val = new Line();
		((Shape)val).Stroke = (Brush)new SolidColorBrush(Colors.Black);
		((Shape)val).StrokeThickness = 0.5;
		return val;
	}

	private void UpdateLine(Line _line, Point p1, Point p2)
	{
		if (p1.X < p2.X)
		{
			_line.X1 = 0.0;
			_line.X2 = p2.X - p1.X;
		}
		else
		{
			_line.X1 = p1.X - p2.X;
			_line.X2 = 0.0;
		}
		if (p1.Y < p2.Y)
		{
			_line.Y1 = 0.0;
			_line.Y2 = p2.Y - p1.Y;
		}
		else
		{
			_line.Y1 = p1.Y - p2.Y;
			_line.Y2 = 0.0;
		}
	}

	private void ConnectThumbsToEndPoints()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected Obj, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected Obj, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected Obj, but got Unknown
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Expected Obj, but got Unknown
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Expected Obj, but got Unknown
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Expected Obj, but got Unknown
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Expected Obj, but got Unknown
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Expected Obj, but got Unknown
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		foreach (PathFigure item in (PresentationFrameworkCollection<PathFigure>)(object)GetPathGeometry().Figures)
		{
			int num = 1;
			int num2 = 0;
			foreach (PathSegment item2 in (PresentationFrameworkCollection<PathSegment>)(object)item.Segments)
			{
				if (item2 is LineSegment || item2 is ArcSegment)
				{
					num++;
				}
				else if (item2 is QuadraticBezierSegment)
				{
					Point geometryPoint = _points[num - 1];
					geometryPoint = ConvertGeometryPoint(geometryPoint);
					Canvas val = (Canvas)_lines[num2++];
					Line line = (Line)((PresentationFrameworkCollection<UIElement>)(object)((Panel)val).Children)[0];
					Point geometryPoint2 = _points[num];
					geometryPoint2 = ConvertGeometryPoint(geometryPoint2);
					UpdateLine(line, geometryPoint, geometryPoint2);
					((UIElement)val).Arrange(new Rect(geometryPoint, geometryPoint2));
					val = (Canvas)_lines[num2++];
					line = (Line)((PresentationFrameworkCollection<UIElement>)(object)((Panel)val).Children)[0];
					geometryPoint = geometryPoint2;
					geometryPoint2 = _points[num + 1];
					geometryPoint2 = ConvertGeometryPoint(geometryPoint2);
					UpdateLine(line, geometryPoint, geometryPoint2);
					num += 2;
					((UIElement)val).Arrange(new Rect(geometryPoint, geometryPoint2));
				}
				else if (item2 is BezierSegment)
				{
					Point geometryPoint3 = _points[num - 1];
					Canvas val2 = (Canvas)_lines[num2++];
					Line line2 = (Line)((PresentationFrameworkCollection<UIElement>)(object)((Panel)val2).Children)[0];
					geometryPoint3 = ConvertGeometryPoint(geometryPoint3);
					Point geometryPoint4 = _points[num];
					geometryPoint4 = ConvertGeometryPoint(geometryPoint4);
					UpdateLine(line2, geometryPoint3, geometryPoint4);
					((UIElement)val2).Arrange(new Rect(geometryPoint3, geometryPoint4));
					val2 = (Canvas)_lines[num2++];
					line2 = (Line)((PresentationFrameworkCollection<UIElement>)(object)((Panel)val2).Children)[0];
					geometryPoint3 = _points[num + 1];
					geometryPoint3 = ConvertGeometryPoint(geometryPoint3);
					geometryPoint4 = _points[num + 2];
					geometryPoint4 = ConvertGeometryPoint(geometryPoint4);
					UpdateLine(line2, geometryPoint3, geometryPoint4);
					num += 3;
					((UIElement)val2).Arrange(new Rect(geometryPoint3, geometryPoint4));
				}
			}
		}
	}

	private Point ConvertGeometryPoint(Point geometryPoint)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		GeneralTransform adornerTransform = DesignerNodeHelpers.GetAdornerTransform((Adorner)this, AdornedElement);
		Point val = ((GeneralTransform)((Shape)_adornedPath).GeometryTransform).Transform(geometryPoint);
		return adornerTransform.Transform(val);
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
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		UIElement adornedElement = AdornedElement;
		Path val = (Path)(object)((adornedElement is Path) ? adornedElement : null);
		val.Data = (Geometry)(object)args.OldPathGeometry;
		using IActiveTransaction activeTransaction = _modelElement.TransactionManager.BeginTransaction("Add polyline vertex", TransactionPurpose.User);
		Panel parentPanel = DesignerNodeHelpers.GetParentPanel((DependencyObject)(object)AdornedElement);
		Rect geometryBounds = PathEditingUtilities.ComputePathBoundingBox((Shape)(object)_adornedPath, args.NewPathGeometry, (UIElement)(object)parentPanel);
		PathEditingUtilities.UpdatePathBounds(_modelElement, geometryBounds);
		_modelElement.SetValueProperty(new PropertyIdentifier("Data"), args.NewPathGeometry);
		activeTransaction.Commit();
	}

	private void RefreshAdorner()
	{
		UIElement adornedElement = AdornedElement;
		SelectionTool selectionTool = SelectionTool.GetSelectionTool((DependencyObject)(object)((adornedElement is FrameworkElement) ? adornedElement : null));
		if (selectionTool != null)
		{
			selectionTool.DeselectAll();
			UIElement adornedElement2 = AdornedElement;
			selectionTool.SelectItem((FrameworkElement)(object)((adornedElement2 is FrameworkElement) ? adornedElement2 : null), deselectOthers: false);
		}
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

	public static bool GetNoPointEdit(DependencyObject obj)
	{
		return (bool)obj.GetValue(NoPointEditProperty);
	}

	public static void SetNoPointEdit(DependencyObject obj, bool value)
	{
		obj.SetValue(NoPointEditProperty, (object)value);
	}

	static PolyLineAdorner()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected Obj, but got Unknown
	}
}
