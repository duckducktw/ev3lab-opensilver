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
internal class AlignmentLines
{
	private Collection<Line> _lines;

	private Panel _parentPanel;

	public AlignType AlignType { get; private set; }

	public Rect ElementRect
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public Rect Rect
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public Brush Brush { get; private set; }

	public AlignmentLines(Panel parentPanel, Rect elementRect, Rect rect, AlignType alignType)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected Obj, but got Unknown
		ElementRect = elementRect;
		Rect = rect;
		AlignType = alignType;
		_lines = new Collection<Line>();
		_parentPanel = parentPanel;
		Brush = (Brush)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)102, (byte)51, (byte)153));
		Brush.Opacity = 1.0;
	}

	public void Clear(Canvas drawingSurface)
	{
		foreach (Line line in _lines)
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)drawingSurface).Children).Remove((UIElement)(object)line);
		}
	}

	private Point TransformPoint(Point p, GeneralTransform transform)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		p = DesignerSurfaceProperties.TranslateToUIPosition(_parentPanel, p).GetPosition((UIElement)(object)_parentPanel);
		return transform.Transform(p);
	}

	private bool SameHeight()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		Rect elementRect = ElementRect;
		double num = elementRect.Height;
		Rect rect = Rect;
		return Math.Abs(num - rect.Height) < 0.01;
	}

	private bool SameWidth()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		Rect elementRect = ElementRect;
		double num = elementRect.Width;
		Rect rect = Rect;
		return Math.Abs(num - rect.Width) < 0.01;
	}

	private void CheckForDoubles()
	{
		if ((AlignType & AlignType.Top) != 0 && SameHeight())
		{
			AlignType |= AlignType.Bottom;
		}
		if ((AlignType & AlignType.Bottom) != 0 && SameHeight())
		{
			AlignType |= AlignType.Top;
		}
		if ((AlignType & AlignType.Left) != 0 && SameWidth())
		{
			AlignType |= AlignType.Right;
		}
		if ((AlignType & AlignType.Right) != 0 && SameWidth())
		{
			AlignType |= AlignType.Left;
		}
	}

	private void DrawLine(Canvas drawingSurface, GeneralTransform transform, Brush stroke, Point start, Point stop)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected Obj, but got Unknown
		start = TransformPoint(start, transform);
		stop = TransformPoint(stop, transform);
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

	private void DrawTopLine(Canvas drawingSurface, GeneralTransform transform)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		if ((AlignType & AlignType.Top) != 0)
		{
			Rect elementRect = ElementRect;
			Rect rect = Rect;
			Point val = default;
			Point val2 = default;
			if (elementRect.IntersectsWith(rect))
			{
				val = ((elementRect.Left < rect.Left) ? elementRect.TopLeft() : rect.TopLeft());
				val2 = ((elementRect.Right > rect.Right) ? elementRect.TopRight() : rect.TopRight());
			}
			else if (elementRect.Right < rect.Left)
			{
				val = elementRect.TopRight();
				val2 = rect.TopLeft();
			}
			else
			{
				val = rect.TopRight();
				val2 = elementRect.TopLeft();
			}
			DrawLine(drawingSurface, transform, Brush, val, val2);
		}
	}

	private void DrawBottomLine(Canvas drawingSurface, GeneralTransform transform)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		if ((AlignType & AlignType.Bottom) != 0)
		{
			Rect elementRect = ElementRect;
			Rect rect = Rect;
			Point val = default;
			Point val2 = default;
			if (elementRect.IntersectsWith(rect))
			{
				val = ((elementRect.Left < rect.Left) ? elementRect.BottomLeft() : rect.BottomLeft());
				val2 = ((elementRect.Right > rect.Right) ? elementRect.BottomRight() : rect.BottomRight());
			}
			else if (elementRect.Right < rect.Left)
			{
				val = elementRect.BottomRight();
				val2 = rect.BottomLeft();
			}
			else
			{
				val = rect.BottomRight();
				val2 = elementRect.BottomLeft();
			}
			DrawLine(drawingSurface, transform, Brush, val, val2);
		}
	}

	private void DrawLeftLine(Canvas drawingSurface, GeneralTransform transform)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		if ((AlignType & AlignType.Left) != 0)
		{
			Rect elementRect = ElementRect;
			Rect rect = Rect;
			Point val = default;
			Point val2 = default;
			if (elementRect.IntersectsWith(rect))
			{
				val = ((elementRect.Top < rect.Top) ? elementRect.TopLeft() : rect.TopLeft());
				val2 = ((elementRect.Right > rect.Right) ? elementRect.BottomLeft() : rect.BottomLeft());
			}
			else if (elementRect.Bottom < rect.Top)
			{
				val = elementRect.BottomLeft();
				val2 = rect.TopLeft();
			}
			else
			{
				val = rect.BottomLeft();
				val2 = elementRect.TopLeft();
			}
			DrawLine(drawingSurface, transform, Brush, val, val2);
		}
	}

	private void DrawRightLine(Canvas drawingSurface, GeneralTransform transform)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		if ((AlignType & AlignType.Right) != 0)
		{
			Rect elementRect = ElementRect;
			Rect rect = Rect;
			Point val = default;
			Point val2 = default;
			if (elementRect.IntersectsWith(rect))
			{
				val = ((elementRect.Top < rect.Top) ? elementRect.TopRight() : rect.TopRight());
				val2 = ((elementRect.Right > rect.Right) ? elementRect.BottomRight() : rect.BottomRight());
			}
			else if (elementRect.Bottom < rect.Top)
			{
				val = elementRect.BottomRight();
				val2 = rect.TopRight();
			}
			else
			{
				val = rect.BottomRight();
				val2 = elementRect.TopRight();
			}
			DrawLine(drawingSurface, transform, Brush, val, val2);
		}
	}

	public void AddLines(Canvas drawingSurface, GeneralTransform transform)
	{
		CheckForDoubles();
		DrawTopLine(drawingSurface, transform);
		DrawBottomLine(drawingSurface, transform);
		DrawLeftLine(drawingSurface, transform);
		DrawRightLine(drawingSurface, transform);
	}
}
