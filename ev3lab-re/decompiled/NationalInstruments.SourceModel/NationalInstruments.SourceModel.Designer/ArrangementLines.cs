using System;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Core.Platform.Restricted;

namespace NationalInstruments.SourceModel.Designer;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class ArrangementLines
{
	private ArrangeType _arrangeType;

	private Rect _rect1;

	private Rect _rect2;

	private Brush _brush;

	private Collection<Line> _lines;

	private Panel _parentPanel;

	private Rect ElementRect
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	public ArrangeType ArrangeType
	{
		get
		{
			return _arrangeType;
		}
		private set
		{
			_arrangeType = value;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	public Rect Rect1
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _rect1;
		}
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			_rect1 = value;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	public Rect Rect2
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _rect2;
		}
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			_rect2 = value;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	public Brush Brush
	{
		get
		{
			return _brush;
		}
		private set
		{
			_brush = value;
		}
	}

	public ArrangementLines(Rect elementRect, Panel parentPanel, Rect r1, Rect r2, ArrangeType type)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected Obj, but got Unknown
		ElementRect = elementRect;
		_rect1 = r1;
		_rect2 = r2;
		_arrangeType = type;
		_parentPanel = parentPanel;
		_brush = (Brush)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)153, (byte)0, (byte)0));
		_brush.Opacity = 1.0;
		_lines = new Collection<Line>();
	}

	public void AddLines(Canvas drawingSurface, GeneralTransform transform)
	{
		if (_arrangeType == ArrangeType.Vertical)
		{
			DrawVerticalLines(drawingSurface, transform);
		}
		if (_arrangeType == ArrangeType.Horizontal)
		{
			DrawHorizontalLines(drawingSurface, transform);
		}
		if (_arrangeType == ArrangeType.VerticalCentered)
		{
			DrawVerticalCenteredLines(drawingSurface, transform);
		}
		if (_arrangeType == ArrangeType.HorizontalCentered)
		{
			DrawHorizontalCenteredLines(drawingSurface, transform);
		}
	}

	public void Clear(Canvas drawingSurface)
	{
		foreach (Line line in _lines)
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)drawingSurface).Children).Remove((UIElement)(object)line);
		}
	}

	private Rect TransformBounds(GeneralTransform transform, Rect rect)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		Point position = DesignerSurfaceProperties.TranslateToUIPosition(_parentPanel, rect.TopLeft()).GetPosition((UIElement)(object)_parentPanel);
		rect.X = position.X;
		rect.Y = position.Y;
		return transform.TransformBounds(rect);
	}

	private void DrawLine(Canvas drawingSurface, Brush stroke, Point start, Point stop)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected Obj, but got Unknown
		Line val = new Line();
		Canvas.SetLeft((UIElement)(object)val, 0.0);
		Canvas.SetTop((UIElement)(object)val, 0.0);
		val.X1 = start.X;
		val.X2 = stop.X;
		val.Y1 = start.Y;
		val.Y2 = stop.Y;
		((Shape)val).Stroke = (Brush)(object)Brushes.White;
		((Shape)val).StrokeThickness = 2.5;
		_lines.Add(val);
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)drawingSurface).Children).Add((UIElement)(object)val);
		Line val2 = new Line();
		Canvas.SetLeft((UIElement)(object)val2, 0.0);
		Canvas.SetTop((UIElement)(object)val2, 0.0);
		val2.X1 = start.X;
		val2.X2 = stop.X;
		val2.Y1 = start.Y;
		val2.Y2 = stop.Y;
		((Shape)val2).Stroke = stroke;
		((Shape)val2).StrokeThickness = 1.0;
		_lines.Add(val2);
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)drawingSurface).Children).Add((UIElement)(object)val2);
	}

	private void DrawHorizontalGap(Canvas drawingSurface, Rect r1, Rect r2)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Min(r1.Top, r2.Top);
		double num2 = Math.Max(r1.Bottom, r2.Bottom);
		double num3 = r2.Left - r1.Right;
		double num4 = num2 - num;
		if (!(num3 <= 0.0) && !(num4 <= 0.0))
		{
			Rect rect = new Rect(r1.Right, num, num3, num4);
			rect = rect.Inflated(-2.0, Math.Abs(rect.Height / 4.0));
			Point start = new Point(rect.Left, rect.Top + (rect.Bottom - rect.Top) / 2.0);
			Point stop = new Point(rect.Right, start.Y);
			double num5 = rect.Height / 4.0;
			DrawLine(start: new Point(rect.Left, rect.Top + num5), stop: new Point(rect.Left, rect.Bottom - num5), drawingSurface: drawingSurface, stroke: Brush);
			DrawLine(start: new Point(rect.Right, rect.Top + num5), stop: new Point(rect.Right, rect.Bottom - num5), drawingSurface: drawingSurface, stroke: Brush);
			DrawLine(drawingSurface, Brush, start, stop);
		}
	}

	private void DrawHorizontalLines(Canvas drawingSurface, GeneralTransform transform)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		Rect elementRect = ElementRect;
		Rect val = default;
		Rect rect = _rect1;
		Rect val2 = default;
		if (_rect1.Right < _rect2.Left)
		{
			val = elementRect;
			val2 = _rect2;
		}
		else
		{
			if (!(_rect2.Right < _rect1.Left))
			{
				return;
			}
			val = _rect2;
			val2 = elementRect;
		}
		val = TransformBounds(transform, val);
		rect = TransformBounds(transform, rect);
		val2 = TransformBounds(transform, val2);
		DrawHorizontalGap(drawingSurface, val, rect);
		DrawHorizontalGap(drawingSurface, rect, val2);
	}

	private void DrawHorizontalCenteredLines(Canvas drawingSurface, GeneralTransform transform)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		Rect elementRect = ElementRect;
		Rect val = default;
		Rect rect = elementRect;
		Rect val2 = default;
		if (_rect1.Right < _rect2.Left)
		{
			val = _rect1;
			val2 = _rect2;
		}
		else
		{
			if (!(_rect2.Right < _rect1.Left))
			{
				return;
			}
			val = _rect2;
			val2 = _rect1;
		}
		val = TransformBounds(transform, val);
		rect = TransformBounds(transform, rect);
		val2 = TransformBounds(transform, val2);
		DrawHorizontalGap(drawingSurface, val, rect);
		DrawHorizontalGap(drawingSurface, rect, val2);
	}

	private void DrawVerticalGap(Canvas drawingSurface, Rect r1, Rect r2)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Min(r1.Left, r2.Left);
		double num2 = Math.Max(r1.Right, r2.Right);
		double num3 = num2 - num;
		double num4 = r2.Top - r1.Bottom;
		if (!(num3 <= 0.0) && !(num4 <= 0.0))
		{
			Rect rect = new Rect(num, r1.Bottom, num3, num4);
			if (rect.Width > 10.0 && rect.Height > 10.0)
			{
				rect = rect.Inflated((0.0 - rect.Width) / 4.0, -3.0);
				Point start = new Point((rect.Right + rect.Left) / 2.0, rect.Top);
				Point stop = new Point(start.X, rect.Bottom);
				double num5 = rect.Width / 4.0;
				DrawLine(start: new Point(rect.Left + num5, rect.Top), stop: new Point(rect.Right - num5, rect.Top), drawingSurface: drawingSurface, stroke: Brush);
				DrawLine(start: new Point(rect.Left + num5, rect.Bottom), stop: new Point(rect.Right - num5, rect.Bottom), drawingSurface: drawingSurface, stroke: Brush);
				DrawLine(drawingSurface, Brush, start, stop);
			}
		}
	}

	private void DrawVerticalLines(Canvas drawingSurface, GeneralTransform transform)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		Rect elementRect = ElementRect;
		Rect val = default;
		Rect rect = _rect1;
		Rect val2 = default;
		if (_rect1.Bottom < _rect2.Top)
		{
			val = elementRect;
			val2 = _rect2;
		}
		else
		{
			if (!(_rect2.Bottom < _rect1.Top))
			{
				return;
			}
			val = _rect2;
			val2 = elementRect;
		}
		val = TransformBounds(transform, val);
		rect = TransformBounds(transform, rect);
		val2 = TransformBounds(transform, val2);
		DrawVerticalGap(drawingSurface, val, rect);
		DrawVerticalGap(drawingSurface, rect, val2);
	}

	private void DrawVerticalCenteredLines(Canvas drawingSurface, GeneralTransform transform)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		Rect elementRect = ElementRect;
		Rect val = default;
		Rect rect = elementRect;
		Rect val2 = default;
		if (_rect1.Bottom < _rect2.Top)
		{
			val = _rect1;
			val2 = _rect2;
		}
		else
		{
			if (!(_rect2.Bottom < _rect1.Top))
			{
				return;
			}
			val = _rect2;
			val2 = _rect1;
		}
		val = TransformBounds(transform, val);
		rect = TransformBounds(transform, rect);
		val2 = TransformBounds(transform, val2);
		DrawVerticalGap(drawingSurface, val, rect);
		DrawVerticalGap(drawingSurface, rect, val2);
	}
}
