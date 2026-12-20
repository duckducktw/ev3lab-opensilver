using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.SourceModel.Designer;

namespace NationalInstruments.Controls.LabVIEW.Design.ShapeBuilders;

public class PathPointAdder : Canvas
{
	private EventHandler<PointAddedEventArgs> _pointAdded;

	private Path[][] _clickablePaths;

	private Path _path;

	private Adorner _inAdorner;

	private static Color _highlightColor = Colors.Yellow;

	private static Color _normalColor = Colors.Transparent;

	public event EventHandler<PointAddedEventArgs> PointAdded
	{
		add
		{
			_pointAdded = (EventHandler<PointAddedEventArgs>)Delegate.Combine(_pointAdded, value);
		}
		remove
		{
			_pointAdded = (EventHandler<PointAddedEventArgs>)Delegate.Remove(_pointAdded, value);
		}
	}

	public PathPointAdder(Path path, Adorner adorner)
	{
		((Panel)this).Background = null;
		_path = path;
		_inAdorner = adorner;
		InitPaths();
	}

	private void InitPaths()
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected Obj, but got Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected Obj, but got Unknown
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected Obj, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected Obj, but got Unknown
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected Obj, but got Unknown
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Expected Obj, but got Unknown
		Geometry data = _path.Data;
		PathGeometry val = (PathGeometry)(object)((data is PathGeometry) ? data : null);
		_clickablePaths = new Path[((PresentationFrameworkCollection<PathFigure>)(object)val.Figures).Count][];
		for (int i = 0; i < ((PresentationFrameworkCollection<PathFigure>)(object)val.Figures).Count; i++)
		{
			PathFigure val2 = ((PresentationFrameworkCollection<PathFigure>)(object)val.Figures)[i];
			_clickablePaths[i] = new Path[((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).Count];
			for (int j = 0; j < ((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).Count; j++)
			{
				_clickablePaths[i][j] = new Path();
				((Shape)_clickablePaths[i][j]).Stroke = (Brush)new SolidColorBrush(_normalColor);
				((Shape)_clickablePaths[i][j]).StrokeThickness = 5.0;
				((UIElement)_clickablePaths[i][j]).MouseLeftButtonDown += CurrentPath_MouseLeftButtonDown;
				((UIElement)_clickablePaths[i][j]).MouseLeftButtonUp += CurrentPath_MouseLeftButtonUp;
				((UIElement)_clickablePaths[i][j]).MouseMove += PathEditorAdorner_MouseMove;
				((UIElement)_clickablePaths[i][j]).MouseLeave += PathEditorAdorner_MouseLeave;
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Add((UIElement)(object)_clickablePaths[i][j]);
			}
		}
	}

	private void PathEditorAdorner_MouseLeave(object sender, MouseEventArgs e)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected Obj, but got Unknown
		((Shape)((sender is Path) ? sender : null)).Stroke = (Brush)new SolidColorBrush(_normalColor);
	}

	private void PathEditorAdorner_MouseMove(object sender, MouseEventArgs e)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected Obj, but got Unknown
		if (KeyboardHelpers.IsShiftKeyDown() && KeyboardHelpers.IsOptionKeyDown())
		{
			((Shape)((sender is Path) ? sender : null)).Stroke = (Brush)new SolidColorBrush(_highlightColor);
			return;
		}
		((Shape)((sender is Path) ? sender : null)).Stroke = (Brush)new SolidColorBrush(_normalColor);
		if (PlatformSupport.UserStartedDrag(e))
		{
			SelectionTool selectionTool = SelectionTool.GetSelectionTool((DependencyObject)(object)_path);
			((UIElement)((sender is Path) ? sender : null)).ReleaseMouseCapture();
			selectionTool.InitiateDrag();
		}
	}

	public void UpdatePaths()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected Obj, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected Obj, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected Obj, but got Unknown
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		((UIElement)this).RenderTransform = (Transform)DesignerNodeHelpers.GetAdornerTransform(_inAdorner, _inAdorner.AdornedElement);
		Geometry data = _path.Data;
		PathGeometry val = (PathGeometry)(object)((data is PathGeometry) ? data : null);
		for (int i = 0; i < ((PresentationFrameworkCollection<PathFigure>)(object)val.Figures).Count; i++)
		{
			if (((PresentationFrameworkCollection<PathSegment>)(object)((PresentationFrameworkCollection<PathFigure>)(object)val.Figures)[i].Segments).Count != _clickablePaths[i].Length)
			{
				return;
			}
		}
		for (int j = 0; j < ((PresentationFrameworkCollection<PathFigure>)(object)val.Figures).Count; j++)
		{
			PathFigure val2 = ((PresentationFrameworkCollection<PathFigure>)(object)val.Figures)[j];
			for (int k = 0; k < ((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments).Count; k++)
			{
				Path val3 = _clickablePaths[j][k];
				PathGeometry val4 = (PathGeometry)(object)(val3.Data = (Geometry)new PathGeometry());
				PathFigureCollection val6 = new PathFigureCollection();
				PathFigure val7 = new PathFigure();
				if (k == 0)
				{
					val7.StartPoint = val2.StartPoint;
				}
				else
				{
					val7.StartPoint = PathHelpers.GetEndOfSegment(((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments)[k - 1]);
				}
				((PresentationFrameworkCollection<PathFigure>)(object)val6).Add(val7);
				val4.Figures = val6;
				PathSegment val8 = PathHelpers.ClonePathSegment(((PresentationFrameworkCollection<PathSegment>)(object)val2.Segments)[k]);
				((PresentationFrameworkCollection<PathSegment>)(object)val7.Segments).Add(val8);
			}
		}
	}

	private void CurrentPath_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected Obj, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected Obj, but got Unknown
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected Obj, but got Unknown
		if (KeyboardHelpers.IsShiftKeyDown() && KeyboardHelpers.IsOptionKeyDown())
		{
			Point position = ((MouseEventArgs)e).GetPosition((UIElement)(object)this);
			Path obj = (Path)((sender is Path) ? sender : null);
			int num = -1;
			int segmentIndex = -1;
			for (int i = 0; i < _clickablePaths.Length; i++)
			{
				for (int j = 0; j < _clickablePaths[i].Length; j++)
				{
					if (((object)_clickablePaths[i][j]).Equals((object?)obj))
					{
						num = i;
						segmentIndex = j;
						break;
					}
				}
			}
			if (num != -1)
			{
				PathGeometry oldPathGeometry = (PathGeometry)_path.Data;
				PathGeometry data = ShapeBuilderBase.CopyPathGeometry((PathGeometry)_path.Data);
				_path.Data = (Geometry)(object)data;
				PathHelpers.AddPointToPath(_path, position, num, segmentIndex);
				FirePointAdded(oldPathGeometry, (PathGeometry)_path.Data);
			}
		}
		else
		{
			((UIElement)((sender is Path) ? sender : null)).CaptureMouse();
		}
	}

	private void CurrentPath_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		((UIElement)((sender is Path) ? sender : null)).ReleaseMouseCapture();
	}

	private void FirePointAdded(PathGeometry oldPathGeometry, PathGeometry newPathGeometry)
	{
		EventHandler<PointAddedEventArgs> pointAdded = _pointAdded;
		if (pointAdded != null)
		{
			PointAddedEventArgs e = new PointAddedEventArgs(oldPathGeometry, newPathGeometry);
			pointAdded(this, e);
		}
	}

	static PathPointAdder()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}
}
