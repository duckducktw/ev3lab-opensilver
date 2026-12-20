using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using NationalInstruments.Core.Platform.Restricted;

namespace NationalInstruments.SourceModel.Modeling;

public class RectangleGuide : IBorderNodeGuide
{
	private Rect _rect;

	private RectangleSides _sides;

	private BorderNodeDocking _forcedDocking;

	private Thickness _border;

	private IEnumerable<Rect> _avoidRects;

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "r", Justification = "TODO")]
	public RectangleGuide(Rect r, RectangleSides sides, BorderNodeDocking forcedDocking, Thickness border, IEnumerable<Rect> avoidRects)
		: this(r, sides, forcedDocking, border)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		_avoidRects = avoidRects;
		if (_avoidRects == null)
		{
			_avoidRects = new List<Rect>();
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "r", Justification = "TODO")]
	public RectangleGuide(Rect r, RectangleSides sides, BorderNodeDocking forcedDocking, Thickness border)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		_rect = r;
		_sides = sides;
		_forcedDocking = forcedDocking;
		_border = border;
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public virtual BorderNodeGeometry ConstrainBounds(BorderNodeGeometry geom)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_040a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_038f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d3: Unknown result type (might be due to invalid IL or missing references)
		Rect bounds = geom.Bounds;
		BorderNodeDocking docking = geom.Docking;
		double num = double.PositiveInfinity;
		double num2 = double.PositiveInfinity;
		if ((_sides & RectangleSides.Left) == RectangleSides.Left)
		{
			num = bounds.Left - _rect.Left;
			num2 = Math.Abs(num);
		}
		double num3 = double.PositiveInfinity;
		double num4 = double.PositiveInfinity;
		if ((_sides & RectangleSides.Top) == RectangleSides.Top)
		{
			num3 = bounds.Top - _rect.Top;
			num4 = Math.Abs(num3);
		}
		double num5 = double.PositiveInfinity;
		double num6 = double.PositiveInfinity;
		if ((_sides & RectangleSides.Right) == RectangleSides.Right)
		{
			num5 = bounds.Right - _rect.Right;
			num6 = Math.Abs(num5);
		}
		double num7 = double.PositiveInfinity;
		double num8 = double.PositiveInfinity;
		if ((_sides & RectangleSides.Bottom) == RectangleSides.Bottom)
		{
			num7 = bounds.Bottom - _rect.Bottom;
			num8 = Math.Abs(num7);
		}
		if (Math.Min(num4, num8) < Math.Min(num6, num2))
		{
			DockToTopOrBottom(num4, num8, ref bounds, ref docking);
		}
		else if (Math.Min(num4, num8) > Math.Min(num6, num2))
		{
			DockToLeftOrRight(num2, num6, ref bounds, ref docking);
		}
		else
		{
			switch (geom.Docking)
			{
			case BorderNodeDocking.Left:
			case BorderNodeDocking.Right:
				if (num3 <= 0.0 || num7 >= 0.0)
				{
					DockToTopOrBottom(num4, num8, ref bounds, ref docking);
				}
				else
				{
					DockToLeftOrRight(num2, num6, ref bounds, ref docking);
				}
				break;
			case BorderNodeDocking.Top:
			case BorderNodeDocking.Bottom:
				if (num <= 0.0 || num5 >= 0.0)
				{
					DockToLeftOrRight(num2, num6, ref bounds, ref docking);
				}
				else
				{
					DockToTopOrBottom(num4, num8, ref bounds, ref docking);
				}
				break;
			}
		}
		if (_forcedDocking != BorderNodeDocking.None)
		{
			docking = _forcedDocking;
		}
		bounds = ConstrainBoundsToBorder(bounds, docking);
		if (_avoidRects.Any((Rect r) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			return r.Overlaps(bounds);
		}))
		{
			double num9 = 7.0;
			Rect try1 = bounds;
			Rect try2 = bounds;
			while (_rect.Contains(try1) || _rect.Contains(try2))
			{
				BorderNodeDockingAxis borderNodeDockingAxis = BorderNode.GetBorderNodeDockingAxis(docking);
				if (borderNodeDockingAxis == BorderNodeDockingAxis.Horizontal)
				{
					ref Rect reference = ref try1;
					reference.X -= num9;
					ref Rect reference2 = ref try2;
					reference2.X += num9;
				}
				else
				{
					ref Rect reference3 = ref try1;
					reference3.Y -= num9;
					ref Rect reference4 = ref try2;
					reference4.Y += num9;
				}
				if (_rect.Contains(try1) && ConstrainBoundsToBorder(try1, docking) == try1 && !_avoidRects.Any((Rect r) =>
				{
					//IL_0000: Unknown result type (might be due to invalid IL or missing references)
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					return r.Overlaps(try1);
				}))
				{
					bounds = try1;
					break;
				}
				if (_rect.Contains(try2) && ConstrainBoundsToBorder(try2, docking) == try2 && !_avoidRects.Any((Rect r) =>
				{
					//IL_0000: Unknown result type (might be due to invalid IL or missing references)
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					return r.Overlaps(try2);
				}))
				{
					bounds = try2;
					break;
				}
			}
		}
		return new BorderNodeGeometry(bounds, docking);
	}

	private void DockToLeftOrRight(double leftDistance, double rightDistance, ref Rect bounds, ref BorderNodeDocking docking)
	{
		if (leftDistance < rightDistance)
		{
			bounds.X = _rect.X;
			docking = BorderNodeDocking.Left;
		}
		else
		{
			bounds.X = _rect.Right - bounds.Width;
			docking = BorderNodeDocking.Right;
		}
		if (bounds.Y < _rect.Y)
		{
			bounds.Y = _rect.Y;
		}
		else if (bounds.Bottom >= _rect.Bottom)
		{
			bounds.Y = _rect.Bottom - bounds.Height;
		}
	}

	private void DockToTopOrBottom(double topDistance, double bottomDistance, ref Rect bounds, ref BorderNodeDocking docking)
	{
		if (topDistance < bottomDistance)
		{
			bounds.Y = _rect.Y;
			docking = BorderNodeDocking.Top;
		}
		else
		{
			bounds.Y = _rect.Bottom - bounds.Height;
			docking = BorderNodeDocking.Bottom;
		}
		if (bounds.X < _rect.X)
		{
			bounds.X = _rect.X;
		}
		else if (bounds.Right >= _rect.Right)
		{
			bounds.X = _rect.Right - bounds.Width;
		}
	}

	private Rect ConstrainBoundsToBorder(Rect bounds, BorderNodeDocking docking)
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		if (docking == BorderNodeDocking.Bottom || docking == BorderNodeDocking.Top)
		{
			bounds.X = Math.Max(_rect.X + _border.Left, bounds.X);
			bounds.X = Math.Min(_rect.Right - _border.Right - bounds.Width, bounds.X);
		}
		else
		{
			bounds.Y = Math.Max(_rect.Y + _border.Top, bounds.Y);
			bounds.Y = Math.Min(_rect.Bottom - _border.Bottom - bounds.Height, bounds.Y);
		}
		return bounds;
	}

	public virtual Rect EnforceDocking(BorderNodeGeometry geometry)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		double left = _border.Left;
		Rect bounds = geometry.Bounds;
		double num = Math.Max(left, bounds.X);
		double val = num;
		double num2 = _rect.Right - _border.Right;
		Rect bounds2 = geometry.Bounds;
		num = Math.Min(val, num2 - bounds2.Width);
		double top = _border.Top;
		Rect bounds3 = geometry.Bounds;
		double num3 = Math.Max(top, bounds3.Y);
		double val2 = num3;
		double num4 = _rect.Bottom - _border.Bottom;
		Rect bounds4 = geometry.Bounds;
		num3 = Math.Min(val2, num4 - bounds4.Height);
		switch (geometry.Docking)
		{
		case BorderNodeDocking.Left:
		{
			double num12 = num3;
			Rect bounds17 = geometry.Bounds;
			double width6 = bounds17.Width;
			Rect bounds18 = geometry.Bounds;
			return new Rect(0.0, num12, width6, bounds18.Height);
		}
		case BorderNodeDocking.Top:
		{
			double num11 = num;
			Rect bounds15 = geometry.Bounds;
			double width5 = bounds15.Width;
			Rect bounds16 = geometry.Bounds;
			return new Rect(num11, 0.0, width5, bounds16.Height);
		}
		case BorderNodeDocking.Right:
		{
			double right = _rect.Right;
			Rect bounds12 = geometry.Bounds;
			double num9 = right - bounds12.Width;
			double num10 = num3;
			Rect bounds13 = geometry.Bounds;
			double width4 = bounds13.Width;
			Rect bounds14 = geometry.Bounds;
			return new Rect(num9, num10, width4, bounds14.Height);
		}
		case BorderNodeDocking.Bottom:
		{
			double num7 = num;
			double bottom = _rect.Bottom;
			Rect bounds9 = geometry.Bounds;
			double num8 = bottom - bounds9.Height;
			Rect bounds10 = geometry.Bounds;
			double width3 = bounds10.Width;
			Rect bounds11 = geometry.Bounds;
			return new Rect(num7, num8, width3, bounds11.Height);
		}
		case BorderNodeDocking.VerticalSplitter:
		{
			double left2 = _rect.Left;
			double num6 = num3;
			Rect bounds7 = geometry.Bounds;
			double width2 = bounds7.Width;
			Rect bounds8 = geometry.Bounds;
			return new Rect(left2, num6, width2, bounds8.Height);
		}
		case BorderNodeDocking.HorizontalSplitter:
		{
			double num5 = num;
			double top2 = _rect.Top;
			Rect bounds5 = geometry.Bounds;
			double width = bounds5.Width;
			Rect bounds6 = geometry.Bounds;
			return new Rect(num5, top2, width, bounds6.Height);
		}
		default:
			return geometry.Bounds;
		}
	}
}
