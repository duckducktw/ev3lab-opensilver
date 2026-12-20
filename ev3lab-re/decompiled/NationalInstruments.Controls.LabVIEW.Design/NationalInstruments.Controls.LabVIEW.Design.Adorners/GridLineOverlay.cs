using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

public class GridLineOverlay : Panel
{
	private const double GridLineThickness = 2.0;

	private static Brush _gridLineBrush = (Brush)new SolidColorBrush(Color.FromArgb((byte)127, (byte)99, (byte)149, (byte)237));

	private readonly Grid _adornedGrid;

	private readonly List<FrameworkElement> _rows = new List<FrameworkElement>();

	private readonly List<FrameworkElement> _columns = new List<FrameworkElement>();

	private double _lastXScale;

	private double _lastYScale;

	private int NeededRowLines
	{
		get
		{
			if (_adornedGrid != null)
			{
				return Math.Max(0, ((PresentationFrameworkCollection<RowDefinition>)(object)_adornedGrid.RowDefinitions).Count - 1);
			}
			return 0;
		}
	}

	private int NeededColumnLines
	{
		get
		{
			if (_adornedGrid != null)
			{
				return Math.Max(0, ((PresentationFrameworkCollection<ColumnDefinition>)(object)_adornedGrid.ColumnDefinitions).Count - 1);
			}
			return 0;
		}
	}

	public GridLineOverlay(Grid grid)
	{
		_adornedGrid = grid;
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		double num;
		if (double.IsPositiveInfinity(availableSize.Width))
		{
			_lastXScale = 1.0;
			num = ((FrameworkElement)_adornedGrid).ActualWidth;
		}
		else
		{
			num = availableSize.Width;
			_lastXScale = ((((FrameworkElement)_adornedGrid).ActualWidth == 0.0) ? 0.0 : (num / ((FrameworkElement)_adornedGrid).ActualWidth));
		}
		double num2;
		if (double.IsPositiveInfinity(availableSize.Height))
		{
			_lastYScale = 1.0;
			num2 = ((FrameworkElement)_adornedGrid).ActualHeight;
		}
		else
		{
			num2 = availableSize.Height;
			_lastYScale = ((((FrameworkElement)_adornedGrid).ActualHeight == 0.0) ? 0.0 : (num2 / ((FrameworkElement)_adornedGrid).ActualHeight));
		}
		EnsureVisuals();
		Size val = new Size(num, double.PositiveInfinity);
		Size val2 = new Size(double.PositiveInfinity, num2);
		foreach (FrameworkElement row in _rows)
		{
			((UIElement)row).Measure(val);
		}
		foreach (FrameworkElement column in _columns)
		{
			((UIElement)column).Measure(val2);
		}
		return new Size(num, num2);
	}

	private void ArrangeRows()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.0;
		double num2 = ((FrameworkElement)_adornedGrid).ActualWidth * _lastXScale;
		for (int i = 0; i < _rows.Count; i++)
		{
			FrameworkElement val = _rows[i];
			RowDefinition val2 = ((PresentationFrameworkCollection<RowDefinition>)(object)_adornedGrid.RowDefinitions)[i];
			double num3 = val2.ActualHeight * _lastYScale;
			double num4 = num + num3;
			Size desiredSize = ((UIElement)val).DesiredSize;
			double num5 = num4 - desiredSize.Height / 2.0;
			Size desiredSize2 = ((UIElement)val).DesiredSize;
			((UIElement)val).Arrange(new Rect(0.0, num5, num2, desiredSize2.Height));
			num += num3;
		}
	}

	private void ArrangeColumns()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.0;
		double num2 = ((FrameworkElement)_adornedGrid).ActualHeight * _lastYScale;
		for (int i = 0; i < _columns.Count; i++)
		{
			FrameworkElement val = _columns[i];
			ColumnDefinition val2 = ((PresentationFrameworkCollection<ColumnDefinition>)(object)_adornedGrid.ColumnDefinitions)[i];
			double num3 = val2.ActualWidth * _lastXScale;
			double num4 = num + num3;
			Size desiredSize = ((UIElement)val).DesiredSize;
			double num5 = num4 - desiredSize.Width / 2.0;
			Size desiredSize2 = ((UIElement)val).DesiredSize;
			((UIElement)val).Arrange(new Rect(num5, 0.0, desiredSize2.Width, num2));
			num += num3;
		}
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		ArrangeRows();
		ArrangeColumns();
		return finalSize;
	}

	private FrameworkElement CreateGridLine(Orientation orientation)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected Obj, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Invalid comparison between Unknown and I4
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		Path val = new Path();
		((UIElement)val).IsHitTestVisible = false;
		((Shape)val).StrokeThickness = 2.0;
		((Shape)val).Stroke = _gridLineBrush;
		((Shape)val).Stretch = (Stretch)1;
		((Shape)val).StrokeEndLineCap = (PenLineCap)1;
		((Shape)val).StrokeStartLineCap = (PenLineCap)1;
		PathGeometry val2 = new PathGeometry();
		PathFigure val3 = new PathFigure();
		LineSegment val4 = new LineSegment();
		if ((int)orientation == 1)
		{
			val4.Point = new Point(100.0, 0.0);
		}
		else
		{
			val4.Point = new Point(0.0, 100.0);
		}
		val3.StartPoint = default;
		((PresentationFrameworkCollection<PathSegment>)(object)val3.Segments).Add((PathSegment)(object)val4);
		((PresentationFrameworkCollection<PathFigure>)(object)val2.Figures).Add(val3);
		val.Data = (Geometry)(object)val2;
		return (FrameworkElement)(object)val;
	}

	private void EnsureVisuals()
	{
		EnsureRows();
		EnsureColumns();
	}

	private void EnsureColumns()
	{
		int neededColumnLines = NeededColumnLines;
		if (neededColumnLines == 0)
		{
			_columns.ForEach((FrameworkElement element) =>
			{
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Remove((UIElement)(object)element);
			});
			_columns.Clear();
			return;
		}
		while (_columns.Count > neededColumnLines)
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Remove((UIElement)(object)_columns[0]);
			_columns.RemoveAt(0);
		}
		while (neededColumnLines > _columns.Count)
		{
			FrameworkElement val = CreateGridLine((Orientation)0);
			_columns.Add(val);
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Insert(0, (UIElement)(object)val);
		}
	}

	private void EnsureRows()
	{
		int neededRowLines = NeededRowLines;
		if (neededRowLines == 0)
		{
			_rows.ForEach((FrameworkElement element) =>
			{
				((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Remove((UIElement)(object)element);
			});
			_rows.Clear();
			return;
		}
		while (_rows.Count > neededRowLines)
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Remove((UIElement)(object)_rows[0]);
			_rows.RemoveAt(0);
		}
		while (neededRowLines > _rows.Count)
		{
			FrameworkElement val = CreateGridLine((Orientation)1);
			_rows.Add(val);
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Add((UIElement)(object)val);
		}
	}

	static GridLineOverlay()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
	}
}
